using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartConvModel;
using SmartConvModel.LocalModel;
using SqlSugar;

namespace SmartConv.Controllers
{
    [Route("returninformation")]
    [ApiController]
    [EnableCors("any")]
    [ApiExplorerSettings(GroupName = "v2")]
    public class returninformationController : ControllerBase
    {
        public readonly ISqlSugarClient db;//链接数据库
        RelusrMessage re = new RelusrMessage();

        public returninformationController(ISqlSugarClient _db)
        {
            db = _db;

        }
        /// <summary>
        /// 提示码字典
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetAlleturninformation")]
        public async Task<object> GetAlleturninformation()
        {
            try
            {
                var list = await db.Queryable<returninformation>().ToListAsync();
                return list;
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
