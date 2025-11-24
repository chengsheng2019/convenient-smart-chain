using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartConv.IServices;
using SmartConvModel;
using SmartConvModel.LocalModel;
using SqlSugar;

namespace SmartConv.Controllers
{
    /// <summary>
    /// 登录
    /// </summary>

    [ApiExplorerSettings(GroupName = "v1")]
    [EnableCors("any")]
    [Route("Login")]
    [ApiController]

    public class LoginController : ControllerBase
    {
        public readonly ISqlSugarClient db;//链接数据库
        public readonly IEncryptHelper encryptHelper;
        public LoginController(ISqlSugarClient _db, IEncryptHelper _encryptHelper)
        {
            db = _db;
            encryptHelper = _encryptHelper;
        }
        /// <summary>
        /// 登录
        /// </summary>
        /// <param name="username">手机号/邮箱</param>
        /// <param name="password">密码</param>
        /// <returns>登录成功</returns>
        [HttpGet]
        [Route("Login")]
        public async Task<IActionResult> Login(string username = "", string password = "")
        {
            //db.DbFirst.IsCreateAttribute().StringNullable().CreateClassFile("E:\\顾翔冷柜系统\\源码\\SmartConv\\SmartConvModel\\LocalModel", "SmartConvModel.LocalModel");
            //  return Ok(0);
            RelusrMessage re = new RelusrMessage();
            try
            {
                string[] str = username.Split('@');
                string pwd = encryptHelper.Encode(password);
                staff staff = new staff();//定义空对象
                if (str.Length > 1)
                {
                    //邮箱登录
                    staff = db.Queryable<staff>().Where(s => s.Email == username && s.PassWord == pwd).First();
                }
                else
                {
                    //电话号码登录
                    staff = db.Queryable<staff>().Where(s => s.PhoneNum == username && s.PassWord == pwd).First();
                }

                if (staff != null)
                {
                    //登录成功判断是否有权限
                    if (staff.DelFlag == 0)
                    {
                        re.code =1;
                        re.message = "该账号被禁用";
                        re.data = "";
                        re.error = null;
                        return Ok(re);
                    }
                    else if (staff.Approved != 1)
                    {
                        re.code =2;
                        re.message = "该账号待审核中";
                        re.data = "";
                        re.error = null;
                        return Ok(re);

                    }
                    else
                    {
                        re.code = 0;
                        re.message = "success";
                        re.data = staff;
                        re.error = null;
                        return Ok(re);
                    }

                }
                else
                {
                    re.code = -1;
                    re.message = "用户名或密码错误";
                    re.data = null;
                    re.error = null;
                    return Ok(re);
                }
            }
            catch (Exception ex)
            {
                re.code = 500;
                re.message = "服务器内部错误";
                re.data = null;
                re.error = ex.ToString();
                return Ok(re);
            }


        }

    }
}
