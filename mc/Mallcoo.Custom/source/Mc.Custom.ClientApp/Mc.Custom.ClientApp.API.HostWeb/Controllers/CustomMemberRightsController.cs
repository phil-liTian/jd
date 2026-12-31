using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.CustomMemberRights;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class CustomMemberRightsController : BaseApiController
    {

        private CustomMemberRightsService commonService => new CustomMemberRightsService();


        #region 
        [HttpPost]
        public async Task<CustomMemberRightsDetailResponse> GetCustomMemberRightsByID(CustomMemberRightsRequest request)
        {
            var res = await commonService.GetCustomMemberRightsByID(request);
            return res;
        }
        #endregion

        #region 
        [HttpPost]
        public async Task<CustomMemberRightsResponse> GetCustomMemberRights(CustomMemberRightsRequest request)
        {
            var res = await commonService.GetCustomMemberRights(request);
            return res;
        }
        [HttpPost]
        public async Task<CustomMemberRightsResponse> GetCustomMemberRightsBySubID(CustomMemberRightsRequest request)
        {
            var res = await commonService.GetCustomMemberRightsBySubID(request);
            return res;
        }
        #endregion

    }
}
