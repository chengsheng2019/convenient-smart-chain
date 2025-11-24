using System;
using System.Linq;
using System.Text;
using SqlSugar;

namespace SmartConvModel.LocalModel
{
    ///<summary>
    ///
    ///</summary>
    [SugarTable("staff_organizationstructure")]
    public partial class staff_organizationstructure
    {
           public staff_organizationstructure(){


           }
           /// <summary>
           /// Desc:
           /// Default:
           /// Nullable:True
           /// </summary>           
           public int? SId {get;set;}

           /// <summary>
           /// Desc:
           /// Default:
           /// Nullable:True
           /// </summary>           
           public int? OrgId {get;set;}

    }
}
