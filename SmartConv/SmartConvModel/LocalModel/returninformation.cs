using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartConvModel.LocalModel
{
    internal class returninformation
    {
        [Key] // 标记主键
        public int Code { get; set; }

        public string Type { get; set; }

        public string Message { get; set; }
    }
}
