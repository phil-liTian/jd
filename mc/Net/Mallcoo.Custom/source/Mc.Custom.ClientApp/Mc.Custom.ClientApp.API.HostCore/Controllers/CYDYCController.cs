using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.CYDYC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class CYDYCController : BaseApiController
    {
        private CYDYCService cydycService => new CYDYCService();


        #region 朝阳大悦城 实名认证
        [HttpPost]
        [CheckUserToken]
        public async Task<RealNameResponse> GetIdCheck(RealNameRequest request)
        {
            request.UID = UID;
            var res = await cydycService.GetIdCheck(request);
            return res;
        }

        #endregion

        [HttpPost]
        [CheckUserToken]
        public async Task<Service.ContractModel.ResponseModel<string>> GetBount(GetBountRequest request)
        {
            request.UID = UID;
            var res = await cydycService.GetBount(request);
            return res;
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<Service.ContractModel.ResponseModel<string>> GetMemberSalesListByTime(GetMemberSalesListByTimeRequest request)
        {
            request.UID = UID;
            var res = await cydycService.GetMemberSalesListByTime(request);
            return res;
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<Service.ContractModel.ResponseModel<string>> GetMemberPlusSalesListByTime(GetMemberSalesListByTimeRequest request)
        {
            request.UID = UID;
            var res = await cydycService.GetMemberPlusSalesListByTime(request);
            return res;
        }

        //[HttpPost]
        //public async Task<Service.ContractModel.ResponseModel<string>> UpdatePaymentcard(UpdatePayentardRequest request)
        //{
        //    //request.UID = UID;
        //    var res = await CYDYCService.UpdatePaymentcard(request);
        //    return res;
        //}

        [HttpPost]
        [CheckUserToken]
        public async Task<IsPassIdCheckResponse> IsPassIdCheck(IsPassIdCheckRequest request)
        {
            request.UID = UID;
            var res = await CYDYCService.IsPassIdCheck(request);
            return res;
        }
    }
}
