using SmartConvModel.LocalModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;




namespace SmartConv.IServices
{
    public interface IAuthenticateService
    {
        bool IsAuthenticated(staff request, out string token);

    }
}
