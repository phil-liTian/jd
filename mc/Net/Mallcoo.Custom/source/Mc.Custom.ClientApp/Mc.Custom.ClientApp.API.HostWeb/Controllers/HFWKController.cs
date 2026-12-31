using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.HFWK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class HFWKController : BaseApiController
    {
        private HFWKService hfwkService => new HFWKService();

        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> SendRegVCode(CheckCodeRequest request)
        {
            return await hfwkService.SendRegVCode(request);
        }

        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> VerifyRegVCode(CheckCodeRequest request)
        {
            return await hfwkService.VerifyRegVCode(request);
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> OpenMallCard(OpenMallCardRequest request)
        {
            request.UID = UID;
            return await hfwkService.OpenMallCard(request);
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<bool>> OwnerValid(QuerySpecialTagRequest request)
        {
            return await hfwkService.OwnerValid(request.MallID, UID);
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<bool>> OwnerValidCheck(QuerySpecialTagRequest request)
        {
            return await hfwkService.OwnerValidCheck(request.MallID, UID);
        }
    }
}
