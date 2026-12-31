using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.CityMemberRight;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 七宝城市会员  
    /// </summary>
    public class CityMemberRightController : BaseApiController
    {
        private CityMemberRightService memberRightService => new CityMemberRightService();

        [HttpPost]
        public async Task<CityMemberRightResponse> GetMemberRightList(CityMemberRightRequest request)
        {
            return await memberRightService.GetMemberRightList(request);
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<CityMemberRightResponse> AcquireMemberRight(CityMemberRightRequest request)
        {
            request.UID = UID;
            return await memberRightService.AcquireMemberRight(request);
        }

        [HttpPost]
        public async Task<CityMedalResponse> GetCityMedalList(CityMemberRightRequest request)
        {
            return await memberRightService.GetCityMedalList(request);
        }

        [HttpPost]
        public async Task<ResponseModel<List<CustomizeTagVo>>> GetMemberByMobile(CityMemberRightRequest request)
        {
            return await memberRightService.GetMemberByMobile(request);
        }

        #region 获取指定勋章配置
        [HttpPost]
        public async Task<ResponseModel<CityMedalInfo>> GetCityMedalConfig(CityMemberRightRequest request)
        {
            return await memberRightService.GetCityMedalConfig(request);
        }
        #endregion
        #region 点亮线下勋章
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> AddCityMemberTag(CityMemberRightRequest request)
        {
            request.UID = UID;
            return await memberRightService.AddCityMemberTag(request);
        }
        #endregion



    }
}
