using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SmartConv.IServices;
using SmartConv.Services;
using SmartConvModel.Model;
using SqlSugar;
using System.Reflection;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
#region 注册SqlSugar
//注册SqlSugar
builder.Services.AddSingleton<ISqlSugarClient>(s =>
{
    SqlSugarScope sqlSugar = new SqlSugarScope(new ConnectionConfig()
    {
        DbType = SqlSugar.DbType.MySql,
        ConnectionString = builder.Configuration.GetConnectionString("MySqlConnection"),
        IsAutoCloseConnection = true,
    },
   db =>
   {

       db.Aop.OnLogExecuting = (sql, pars) =>
       {
           Console.WriteLine(sql);
       };
   });
    return sqlSugar;
});
#endregion
//密码加密解密
builder.Services.AddSingleton<IEncryptHelper, EncryptHelper>();


//添加cors 服务 配置跨域处理     										
//可以设置允许访问的url地址类型，Cors组件已经升级，出于安全考虑必须明确要允许的内容。										
builder.Services.AddCors(options =>
{
    options.AddPolicy("any", builder =>
    {                                       //any为自定义策略名称，可以修改，需与其他位置保持一致				
        builder.AllowAnyMethod()
        .SetIsOriginAllowed(_ => true)
        .AllowAnyHeader()
        .AllowCredentials();

    });
});

//AddDefaultPolicy（bulider=>…….）表示添加默认策略										
//AddPolicy("any", builder=>…..) 表示添加名称为any的策略										

//注册Swagger生成器，定义一个Swagger 文档							
// 注册Swagger服务
//注册Swagger生成器，定义一个Swagger 文档						
builder.Services.AddSwaggerGen(c => {
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "系统设置",
        Description = "RESTful API"
    });
    c.SwaggerDoc("v2", new OpenApiInfo
    {
        Version = "v2",
        Title = "字典",
        Description = "RESTful API"
    });
    //// 为 Swagger 设置xml文档注释路径						
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
});



//token身份验证
builder.Services.Configure<TokenManagement>(builder.Configuration.GetSection("tokenManagement"));
var token = builder.Configuration.GetSection("tokenManagement").Get<TokenManagement>();

builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = false;
    x.SaveToken = true;
    x.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(token.Secret)),
        ValidIssuer = token.Issuer,
        ValidAudience = token.Audience,
        ValidateIssuer = false,
        ValidateAudience = false
    };
});

builder.Services.AddSingleton<IAuthenticateService, TokenAuthenticationService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    //启用中间件服务生成Swagger，指定Swagger JSON终结点							
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "系统设置 V1");
        c.SwaggerEndpoint("/swagger/v2/swagger.json", "字典 V1");
        // c.RoutePrefix = string.Empty;//设置根节点访问							
    });

}
app.UseSwagger();
//启用中间件服务生成Swagger，指定Swagger JSON终结点							
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "管理员 V1");
    c.SwaggerEndpoint("/swagger/v2/swagger.json", "字典 V1");
    // c.RoutePrefix = string.Empty;//设置根节点访问							
});


app.UseCors("any");			//配置Cors中间件，且策略名称需与前面定义的名称保持一致						

app.UseHttpsRedirection();
app.UseAuthentication();//授权

app.UseAuthorization();

app.MapControllers();

app.Run();
