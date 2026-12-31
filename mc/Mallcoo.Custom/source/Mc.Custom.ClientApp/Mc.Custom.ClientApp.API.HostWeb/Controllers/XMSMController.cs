using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.Service;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    public class XMSMController : BaseController<XMSMService>
    {
        public async Task<ResponseModel> MerchantSynchJob()
        {
            return await DoService(baseBusiness.MerchantSynchJob);
        }
        /// <summary>
        /// 厦门SM商户同步
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel> MerchantSynchNewJob()
        {
            return await DoService(baseBusiness.MerchantSynchNewJob);
        }
    }
}
