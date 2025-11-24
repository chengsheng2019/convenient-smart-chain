using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using SmartConvModel;
using SmartConvModel.LocalModel;
using SqlSugar;

namespace SmartConv.Controllers
{
    [ApiExplorerSettings(GroupName = "v1")]
    [EnableCors("any")]
    [Route("Organizationstructure")]
    [ApiController]
    public class OrganizationstructureController : ControllerBase
    {
        public readonly ISqlSugarClient db;//链接数据库
        RelusrMessage re = new RelusrMessage();
        public OrganizationstructureController(ISqlSugarClient _db)
        {
            db = _db;
        }
        /// <summary>
        /// 获取所有组织架构
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetAllOrganizationstructure")]
        public async Task<object> GetAllOrganizationstructure()
        {
            try
            {
                var list = await db.Queryable<organizationstructure>().ToListAsync();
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
        /// 添加组织机构
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("AddOrganizationstructure")]
        public async Task<IActionResult> AddOrganizationstructure(organizationstructure o)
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
        /// 判断组织机构是否存在
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetOrganizationstructureByName")]
        public async Task<IActionResult> GetOrganizationstructureByName(string name)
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
        /// 修改组织机构
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("UpdateOrganizationstructure")]
        public async Task<IActionResult> UpdateOrganizationstructure(organizationstructure o)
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
        /// 删除组织机构
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("DeleteOrganizationstructure")]
        public async Task<IActionResult> DeleteOrganizationstructure(int orgId)
        {
            try
            {
                // 1. 定义递归CTE，命名为RecursiveNodes（与表名区分）
                // 2. 添加RECURSIVE关键字支持递归
                // 3. 递归成员关联CTE结果（r指代RecursiveNodes）
                var deleteSql = $@"
    WITH RECURSIVE RecursiveNodes AS (
        -- 锚点成员：查询直接子节点（ParentId = 目标orgId）
        SELECT Id FROM organizationstructure WHERE ParentId = @ParentId
        UNION ALL
        -- 递归成员：查询子节点的子节点（关联CTE的递归结果）
        SELECT n.Id FROM organizationstructure n 
        JOIN RecursiveNodes r ON n.ParentId = r.Id  -- r是CTE的递归结果，非原表
    )
    -- 删除原表中所有在CTE递归结果中的节点（所有子孙节点）
    DELETE FROM organizationstructure 
    WHERE Id IN (SELECT Id FROM RecursiveNodes);
    ";

                // 使用异步方法执行，参数化查询避免注入
                var deleteCount = await db.Ado.ExecuteCommandAsync(deleteSql, new { ParentId = orgId });
                deleteCount = db.Deleteable<organizationstructure>().In(1).ExecuteCommand();
                re.code = 0;
                re.message = "success";
                re.data = deleteCount > 0;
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
