using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.Mall;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class MallController : BaseApiController
    {
        [HttpPost]
        public ResponseModel<string> GetMallName(MallNameRequest request)
        {
            var result = new ResponseModel<string>();
            var mallRes = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest {
                MallID = request.MallID
            });
            if (mallRes.Code != 1)
            {
                result.Code = 0;
                result.Message = "商场不存在";
            }
            result.Data = mallRes.Data.MallName;
            return result;
        }
    }
}
