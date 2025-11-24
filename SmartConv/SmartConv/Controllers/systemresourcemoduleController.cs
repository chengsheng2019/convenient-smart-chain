using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartConvModel.LocalModel;
using SqlSugar;

namespace SmartConv.Controllers
{
    [ApiExplorerSettings(GroupName = "v1")]
    [EnableCors("any")]
    [Route("systemresourcemoduleController")]
    [ApiController]
   
    public class systemresourcemoduleController : ControllerBase
    {
        public readonly ISqlSugarClient db;//链接数据库

        public systemresourcemoduleController(ISqlSugarClient _db)
        {
            db = _db;
        }
        /// <summary>
        /// 获取所有系统权限
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetAllsystemresourcemodule")]
        public async Task<object> GetAllsystemresourcemodule()
        {
            var list = await db.Queryable<systemresourcemodule>().ToListAsync();
            return list;
        }
        /// <summary>
        /// 添加系统权限
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Addsystemresourcemodule")]
        public async Task<bool> Addsystemresourcemodule(systemresourcemodule o)
        {
            int i = await db.Insertable(o).ExecuteCommandAsync(); //都是参数化实现
            return i > 0;

        }
        /// <summary>
        /// 修改系统权限
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("Updatesystemresourcemodule")]
        public async Task<bool> Updatesystemresourcemodule(systemresourcemodule o)
        {
            int i = await db.Updateable(o).ExecuteCommandAsync(); //都是参数化实现
            return i > 0;

        }
        /// <summary>
        /// 删除系统权限
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("Deletesystemresourcemodule")]
        public async Task<bool> Deletesystemresourcemodule(int orgId)
        {
            // 1. 定义递归CTE，命名为RecursiveNodes（与表名区分）
            // 2. 添加RECURSIVE关键字支持递归
            // 3. 递归成员关联CTE结果（r指代RecursiveNodes）
            var deleteSql = $@"
    WITH RECURSIVE RecursiveNodes AS (
        -- 锚点成员：查询直接子节点（ParentId = 目标orgId）
        SELECT Id FROM systemresourcemodule WHERE ParentId = @ParentId
        UNION ALL
        -- 递归成员：查询子节点的子节点（关联CTE的递归结果）
        SELECT n.Id FROM systemresourcemodule n 
        JOIN RecursiveNodes r ON n.ParentId = r.Id  -- r是CTE的递归结果，非原表
    )
    -- 删除原表中所有在CTE递归结果中的节点（所有子孙节点）
    DELETE FROM systemresourcemodule 
    WHERE Id IN (SELECT Id FROM RecursiveNodes);
    ";

            // 使用异步方法执行，参数化查询避免注入
            var deleteCount = await db.Ado.ExecuteCommandAsync(deleteSql, new { ParentId = orgId });
            deleteCount= db.Deleteable<systemresourcemodule>().In(1).ExecuteCommand();
            return deleteCount > 0;
        }
    }
}
