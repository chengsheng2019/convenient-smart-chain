using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartConvModel;
using SmartConvModel.LocalModel;
using SmartConvModel.Model;
using SqlSugar;
using System.Collections.Generic;
using System.Runtime.Remoting;

namespace SmartConv.Controllers
{
    [ApiExplorerSettings(GroupName = "v1")]
    [EnableCors("any")]
    [Route("RoleController")]
    [ApiController]

    public class RoleController : ControllerBase
    {
        public readonly ISqlSugarClient db;//链接数据库
        RelusrMessage re = new RelusrMessage();
        public RoleController(ISqlSugarClient _db)
        {
            db = _db;
        }
        /// <summary>
        ///  判断角色是否存在
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetAllRoleByName")]
        public async Task<IActionResult> GetAllRoleByName(string name = "")
        {
            try
            {
                var list = await db.Queryable<role>().Where(r => r.Name == name).FirstAsync();
                if (list == null)
                {
                    re.code = 0;
                    re.message = "success";
                    re.data = false;
                    re.error = null;
                    return Ok(re);
                }
                else
                {
                    re.code = 0;
                    re.message = "success";
                    re.data = true;
                    re.error = null;
                    return Ok(re);
                }
            }
            catch (Exception ex)
            {
                re.code = 500;
                re.message = "success";
                re.data = ex.ToString();
                re.error = "服务器内部错误";
                return Ok(re);

            }

        }
        /// <summary>
        /// 查询所有角色
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetAllRole")]
        public async Task<object> GetAllrole()
        {
            try
            {
                var list = await db.Queryable<role>().ToListAsync();
                re.code = 0;
                re.message = "success";
                re.data = list;
                re.error = null;
                return Ok(re);

            }
            catch (Exception ex)
            {
                re.code = 500;
                re.message = "success";
                re.data = ex.ToString();
                re.error = "服务器内部错误";
                return Ok(re);

            }
        }
        /// <summary>
        /// 添加角色
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("AddRole")]
        public async Task<IActionResult> Addrole(role o)
        {
            try
            {
                int i = await db.Insertable(o).ExecuteCommandAsync(); //都是参数化实现
                re.code = 0;
                re.message = "success";
                re.data = i > 0;
                re.error = null;
                return Ok(re);

            }
            catch (Exception ex)
            {
                re.code = 500;
                re.message = "success";
                re.data = ex.ToString();
                re.error = "服务器内部错误";
                return Ok(re);

            }
        }
        /// <summary>
        /// 修改角色
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("UpdateRole")]
        public async Task<IActionResult> Updaterole(role o)
        {
            try
            {
                int i = await db.Updateable(o).ExecuteCommandAsync(); //都是参数化实现
                re.code = 0;
                re.message = "success";
                re.data = i > 0;
                re.error = null;
                return Ok(re);

            }
            catch (Exception ex)
            {
                re.code = 500;
                re.message = "success";
                re.data = ex.ToString();
                re.error = "服务器内部错误";
                return Ok(re);

            }

        }
        /// <summary>
        /// 删除角色
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("DeleteRole")]
        public async Task<IActionResult> Deleterole(int rId)
        {
            try
            {
                int i = db.Deleteable<role>().In(1).ExecuteCommand();
                re.code = 0;
                re.message = "success";
                re.data = i > 0;
                re.error = null;
                return Ok(re);

            }
            catch (Exception ex)
            {
                re.code = 500;
                re.message = "success";
                re.data = ex.ToString();
                re.error = "服务器内部错误";
                return Ok(re);

            }
        }

        /// <summary>
        /// 设置角色权限
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("setOrganizationstructure")]
        public async Task<IActionResult> setOrganizationstructure(setOrg s)
        {
            try
            {
                int i = 0;
                i = db.Deleteable<roleresourcemodule>().Where(it => it.RoleId == s.rid).ExecuteCommand();
                foreach (int o in s.orgid)
                {
                    roleresourcemodule so = new roleresourcemodule() { RoleId = s.rid, ResourceModuleId = o };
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
                re.code = 500;
                re.message = "success";
                re.data = ex.ToString();
                re.error = "服务器内部错误";
                return Ok(re);

            }
        }

        /// <summary>
        /// 编辑角色权限,如果有角色权限就选中
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>

        [HttpGet]
        [Route("GetRoleResourceWithOrg")]
        public object GetRoleResourceWithOrg(int roleId)
        {
            try
            {
                var result = db.Queryable<organizationstructure>()
         .Select(org => new
         {
             org.Id,
             org.Name,
             org.Code,
             org.ParentId,
             // 使用 SqlFunc.Subqueryable 构建子查询（核心修正）
             ischecked = SqlFunc.Subqueryable<roleresourcemodule>()
                 .Where(rm => rm.RoleId == roleId && rm.ResourceModuleId == org.Id)
                 .Any() // 存在关联则返回 true，否则 false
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
                re.code = 500;
                re.message = "success";
                re.data = ex.ToString();
                re.error = "服务器内部错误";
                return Ok(re);

            }
        }






    }

}
