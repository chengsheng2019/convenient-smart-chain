using System;
using System.Linq;
using System.Text;
using SqlSugar;

namespace SmartConvModel.LocalModel
{
    ///<summary>
    ///
    ///</summary>
    [SugarTable("returninformation")]
    public partial class returninformation
    {
           public returninformation(){


           }
           /// <summary>
           /// Desc:
           /// Default:
           /// Nullable:False
           /// </summary>           
           [SugarColumn(IsPrimaryKey=true,IsIdentity=true)]
           public int code {get;set;}

           /// <summary>
           /// Desc:
           /// Default:
           /// Nullable:True
           /// </summary>           
           public string? type {get;set;}

           /// <summary>
           /// Desc:
           /// Default:
           /// Nullable:True
           /// </summary>           
           public string? message {get;set;}

    }
}
