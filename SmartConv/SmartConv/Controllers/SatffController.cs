using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using SmartConv.IServices;
using SmartConvModel;
using SmartConvModel.LocalModel;
using SmartConvModel.Model;
using SqlSugar;
using System.Security.Cryptography;

namespace SmartConv.Controllers
{
    [Route("Satff")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "v1")]
    [EnableCors("any")]
    public class SatffController : ControllerBase
    {
        public readonly ISqlSugarClient db;//链接数据库
        public readonly IEncryptHelper encryptHelper;
        RelusrMessage re = new RelusrMessage();
        public SatffController(ISqlSugarClient _db, IEncryptHelper _encryptHelper)
        {
            db = _db;
            encryptHelper = _encryptHelper;
        }
        /// <summary>
        ///  根据组织架构查询用户信息
        /// </summary>
        /// <param name="page">当前页码</param>
        /// <param name="limit">显示行数</param>
        /// <param name="OrgId">组织机构编码</param>
        /// <param name="UserName">姓名</param>
        /// <param name="Approved">审核状态</param>
        /// <returns></returns>

        [HttpGet]
        [Route("GetStaffByOrganizationstructure")]
        public async Task<object> GetStaffByOrganizationstructure(int page = 1, int limit = 10, int OrgId = 0, string UserName = "", int Approved = 0)
        {
            try
            {
                //   
                // 完整SQL：定义CTE后，必须有主查询（SELECT ... FROM RecursiveNodes）
                string sql = $@"
        WITH RECURSIVE RecursiveNodes AS (
            -- 锚点：直接子节点
            SELECT * FROM organizationstructure WHERE ParentId = @ParentId
            UNION ALL
            -- 递归：子节点的子节点
            SELECT n.* FROM organizationstructure n 
            INNER JOIN RecursiveNodes r ON n.ParentId = r.Id
        )
        -- 主查询（关键！必须添加，否则语法不完整）
        SELECT * FROM RecursiveNodes;  -- 从CTE中查询结果
        ";

                // 执行查询
                var childOrgs = db.Ado.SqlQuery<organizationstructure>(sql, new { ParentId = OrgId }).ToList();

                // 2. 提取子机构ID列表（用于筛选员工）
                var childOrgIds = childOrgs.Select(o => o.Id).ToList();

                // 3. 关联查询：子机构信息 + 对应的员工信息
                var result = db.Queryable<organizationstructure, staff, staff_organizationstructure>((org, s, so) =>
                        // 关联条件：员工的OrgId = 机构的Id
                        so.OrgId == org.Id
                        // 筛选条件：只包含子机构（机构Id在childOrgIds中）
                        && childOrgIds.Contains(org.Id) && so.SId == s.SId
                    ).Where((org, s) => ((UserName == "") || (s.UserName.Contains(UserName))) && ((Approved == 0) || (s.Approved == Approved)))
                    // 选择需要的字段（机构信息 + 员工信息）
                    .Select((org, s) => new
                    {
                        // 机构字段
                        //OrgId = o.Id,
                        OrgName = org.Name,
                        OrgParentId = org.ParentId,
                        // 员工字段
                        StaffId = s.SId,
                        UserName = s.UserName,
                        PhoneNum = s.PhoneNum,
                        Email = s.Email,
                        Sex = s.Sex,
                        Approved = s.Approved
                        // 其他需要的字段（如职位、入职日期等）
                    })
                    .ToList();


                re.code = 0;
                re.message = "success";
                re.data = result;
                re.error = null;
                return Ok(re);
            }
            catch (Exception ex)
            {

                re.code = 2;
                re.message = "服务器内部错误";
                re.data = null;
                re.error = ex.ToString();
                return Ok(re);

            }

        }
        /// <summary>
        /// 注册
        /// </summary>
        /// <param name="s">用户对象</param>
        /// <returns></returns>
        [HttpPost]
        [Route("Register")]

        public async Task<IActionResult> Register(staff s)
        {
            try { 
            int i = await db.Insertable(s).ExecuteCommandAsync(); //都是参数化实现

                re.code = 0;
                re.message = "success";
                re.data = i > 0;
                re.error = null;
                return Ok(re);

            }

            catch (Exception ex)
            {

                re.code = 15;
                re.message = "注册失败";
                re.data = null;
                re.error = ex.ToString();
                return Ok(re);

            }

        }
        /// <summary>
        /// 添加用户
        /// </summary>
        /// <param name="sa">用户对象，jie</param>
        /// <returns></returns>
        [HttpPost]
        [Route("AddStaff")]

        public async Task<IActionResult> AddStaff(AddStaff sa)
        {
            try { 
            string pwd = encryptHelper.Encode(sa.PassWord);
            staff s = new staff()
            {
                Sex = sa.Sex,
                UserName = sa.UserName,
                UserId = sa.UserId,
                PhoneNum = sa.PhoneNum,
                Email = sa.Email,
                Jid = sa.Jid,
                PassWord = pwd,
                AddTime = sa.AddTime,
                DelFlag = sa.DelFlag,
                DelTime = sa.DelTime,
                Cid = sa.Cid,  // Cid不可为null，必须赋值
                Approved = 1
            };

            int i = await db.Insertable(s).ExecuteCommandAsync(); //都是参数化实现
                                                                  //参数2：复杂用法


            foreach (int o in sa.OrgId)
            {
                staff_organizationstructure so = new staff_organizationstructure() { SId = s.SId, OrgId = o };
                i = await db.Insertable(s).ExecuteCommandAsync(); //都是参数化实现
            }
            foreach (int o in sa.RoleID)
            {
                staffrole so = new staffrole() { StaffId = s.SId, RoleId = o };
                i = await db.Insertable(s).ExecuteCommandAsync(); //都是参数化实现
            }


              re.code = 0;
                re.message = "success";
                re.data = i > 0;
                re.error = null;
                return Ok(re);
            }

            catch (Exception ex)
            {

                re.code = 9;
                re.message = "添加失败";
                re.data = null;
                re.error = ex.ToString();
                return Ok(re);

            }
        }
        [HttpPut]
        [Route("UpdateStaff")]

        public async Task<IActionResult> UpdateStaff(AddStaff sa)
        {
            try { 
            string pwd = encryptHelper.Encode(sa.PassWord);
            staff s = new staff()
            {
                Sex = sa.Sex,
                UserName = sa.UserName,
                UserId = sa.UserId,
                PhoneNum = sa.PhoneNum,
                Email = sa.Email,
                Jid = sa.Jid,
                PassWord = pwd,
                AddTime = sa.AddTime,
                DelFlag = sa.DelFlag,
                DelTime = sa.DelTime,
                Cid = sa.Cid,  // Cid不可为null，必须赋值
                Approved = 1
            };

            int i = await db.Updateable(s).ExecuteCommandAsync(); //都是参数化实现
                                                                  //参数2：复杂用法
            i = db.Deleteable<staff_organizationstructure>().Where(it => it.SId == sa.SId).ExecuteCommand();
            i = db.Deleteable<staffrole>().Where(it => it.StaffId == sa.SId).ExecuteCommand();
            foreach (int o in sa.OrgId)
            {
                staff_organizationstructure so = new staff_organizationstructure() { SId = s.SId, OrgId = o };
                i = await db.Insertable(s).ExecuteCommandAsync(); //都是参数化实现
            }
            foreach (int o in sa.RoleID)
            {
                staffrole so = new staffrole() { StaffId = s.SId, RoleId = o };
                i = await db.Insertable(s).ExecuteCommandAsync(); //都是参数化实现
            }


                re.code = 0;
                re.message = "success";
                re.data = i > 0;
                re.error = null;
                return Ok(re);

            }
            catch (Exception ex)
            {

                re.code = 10;
                re.message = "修改错误";
                re.data = null;
                re.error = ex.ToString();
                return Ok(re);

            }
        }
        /// <summary>
        /// 设置启用禁用
        /// </summary>
        /// <param name="sid"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SetDisable")]
        public async Task<IActionResult> SetDisable(int sid)
        {
            try
            {
                staff s = db.Queryable<staff>().InSingle(sid); //通过主键查询 SingleById
                int bo = s.DelFlag == 0 ? 1 : 0;
                int result = db.Updateable<staff>()
               .SetColumns(it => it.DelFlag == bo)//SetColumns是可以叠加的 写2个就2个字段赋值
               .Where(it => it.SId == s.SId)
              .ExecuteCommand();

                re.code = 0;
                re.message = "success";
                re.data = result > 0;
                re.error = null;
                return Ok(re);
            }
            catch (Exception ex)
            {


                re.code = 0;
                re.message = "启用失败";
                re.data = null;
                re.error = ex.ToString();
                return Ok(re);

            }

        }

        /// <summary>
        /// 修改密码
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdatePasssword")]
        public async Task<IActionResult> UpdatePasssword(staff s)
        {
            try
            {

                int result = db.Updateable<staff>()
               .SetColumns(it => it.PassWord == s.PassWord)//SetColumns是可以叠加的 写2个就2个字段赋值
               .Where(it => it.SId == s.SId)
              .ExecuteCommand();

             re.code = 0;
                re.message = "success";
                re.data = result > 0;
                re.error = null;
                return Ok(re);
            }
            catch (Exception ex)
            {


                re.code = 10;
                re.message = "修改失败";
                re.data = null;
                re.error = ex.ToString();
                return Ok(re);
            }

        }
        /// <summary>
        /// 给用户设置角色权限
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("setStaffRole")]
        public async Task<IActionResult> setStaffRole(setStaffRole s)
        {
            try
            {
                int i = 0;
                i = db.Deleteable<staffrole>().Where(it => it.RoleId == s.staffid).ExecuteCommand();
                foreach (int o in s.roleID)
                {
                    staffrole so = new staffrole() { StaffId = s.staffid, RoleId = o };
                    i = await db.Insertable(s).ExecuteCommandAsync(); //都是参数化实现
                }
                re.code = 0;
                re.message = "success";
                re.data = i > 0;
                re.error = null;
                return Ok(re);
            }
            catch (Exception ex)
            {


                re.code = 21;
                re.message = "设置失败";
                re.data = null;
                re.error = ex.ToString();
                return Ok(re);
            }
        }
    }
}
