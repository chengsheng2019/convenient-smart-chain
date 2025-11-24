using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartConvModel.LocalModel;
using SqlSugar;

namespace SmartConv.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("any")]
    [ApiExplorerSettings(GroupName = "v2")]
    public class CategoryitemsController : ControllerBase
    {
        public readonly ISqlSugarClient db;//链接数据库

        public CategoryitemsController(ISqlSugarClient _db)
        {
            db = _db;
        }
        /// <summary>
        ///查询字典
        /// </summary>
        /// <param name="tableName">英文的表名</param>
        /// <returns></returns>
        [HttpGet]     
        [Route("GetAllCategoryitems")]
        public async Task<object> GetAllCategoryitems(string tableName="")
        {
            var list = await db.Queryable<categoryitems>().Where(c=>(c.C_Category==tableName)||(tableName=="")).ToListAsync();
            return list;
        }
    }
}
