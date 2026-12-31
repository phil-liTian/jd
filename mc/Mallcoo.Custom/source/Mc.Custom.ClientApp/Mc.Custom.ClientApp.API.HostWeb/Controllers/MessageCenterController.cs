using Mc.Content.Service.ContractModel;
using Mc.Custom.ClientApp.Service;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    public class MessageCenterController : ApiController
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel ITCSendMessage()
        {
            Task.Run(async () => await ItcService.itcSendClearBonusMessage());
            return new ResponseModel() { Code = 1 }; ;
        }
    }
}
