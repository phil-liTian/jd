using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.CSJM;
using Mc.Custom.ClientApp.Service.ContractModel.JMJT;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    public class JMJTController : BaseController<JMJTPunchCardActivityBusiness>
    {
        public async Task<JMJTMemberCheckResponse> MQJMJTMemberCheck(JMJTMemberCheckRequest request)
        {
            return await GetResult(baseBusiness.MemberCheck, request);
        }

        [CheckUserToken(false)]
        public async Task<Service.ContractModel.ResponseModel<ActivityResponse>> ActivityById(JMJTActivityRequest request)
        {
            return await GetResult(baseBusiness.GetById, request);
        }

        [CheckUserToken]
        public async Task<Service.ContractModel.ResponseModel> ActivitySuccess(JMJTActivityRequest request)
        {

            return await GetResult(baseBusiness.ActivitySuccess, request);

        }

        [CheckUserToken]
        public async Task<Service.ContractModel.ResponseModel<CheckUserResponse>> UserISSubscribe(BaseMallIdUIDRequest request)
        {

            return await GetResult(baseBusiness.UserISSubscribe, request);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<CleanupBonusModel>> GetCleanupBonus(CommonRequest request)
        {
            request.UID = UID;
            return await CSJMService.getCleanupBonus(request);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<JMCleanupBonusExtModel>> GetCleanupBonusExtConfig(BaseMallIdRequest request)
        {
            return await CSJMService.getCleanupBonusExtConfig(request);
        }
    }
}
