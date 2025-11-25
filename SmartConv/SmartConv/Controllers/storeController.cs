using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartConv.IServices;
using SmartConvModel;
using SmartConvModel.LocalModel;
using SqlSugar;

namespace SmartConv.Controllers
{
    [Route("store")]
    [ApiController]
    [EnableCors("any")]
    [ApiExplorerSettings(GroupName = "v1")]
    public class storeController : ControllerBase
    {
        public readonly ISqlSugarClient db;//链接数据库

        RelusrMessage re = new RelusrMessage();


        public storeController(ISqlSugarClient _db)
        {
            db = _db;

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="OrgId">门店所属机构</param>
        /// <param name="name">门店名称</param>
        /// <param name="page">页码数</param>
        /// <param name="limit">每页显示的数据</param>
        /// <returns></returns>
        [HttpGet]

        [Route("查询门店")]
        public async Task<object> Getstore(int OrgId = 0, string name = "", int page = 1, int limit = 10)

        {
            try
            {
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
                var childOrgs = db.Ado.SqlQuery<int>(sql, new { ParentId = OrgId }).ToList();
                var result = db.Queryable<organizationstructure, store>((org, s) =>
                    // 关联条件：员工的OrgId = 机构的Id
                    org.Id == s.OrgId
                    // 筛选条件：只包含子机构（机构Id在childOrgIds中）
                    && childOrgs.Contains(org.Id)
                ).ToList();
                return result;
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
        /// 删除门店
        /// </summary>
        /// <param name="id">需要删除门店的id</param>
        /// <returns></returns>
        [HttpDelete]
        [Route("Deletestore")]
        public async Task<object> Deletestore(int id)
        {
            try
            {
                var result = await db.Deleteable<store>(new store() { SId = id }).ExecuteCommandAsync();
                return result;
            }
            catch (Exception ex)
            {
                re.code = 11;
                re.message = "删除失败";
                re.data = null;
                re.error = ex.ToString();
                return Ok(re);
            }
        }
        /// <summary>
        /// 添加门店
        /// </summary>
        /// <param name="store">需要添加的门店的信息</param>
        /// <returns></returns>
        [HttpPost]
        [Route("Addstore")]
        public async Task<object> Addstore([FromBody] store store)
        {
            try
            {
                var result = await db.Insertable(store).ExecuteCommandAsync();
                return result;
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
        /// <summary>
        /// 修改门店
        /// </summary>
        /// <param name="store">需要修改门店的信息</param>
        /// <returns></returns>
        [HttpPut]
        [Route("Updatestore")]
        public async Task<object> Updatestore([FromBody] store store)
        {
                try
                {
                    var result = await db.Updateable(store).ExecuteCommandAsync();

                    return Ok(result);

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
    }
}