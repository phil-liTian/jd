using Mc.ClientUser.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Controllers
{
    public class MallCardSettingController : BaseApiController
    {
        /// <summary>
        /// Get商场
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MallCardSettingResponse> GetMallCardSetting(MallCardSettingGetRequest request)
        {
            var res = await MallCardSettingService.GetMallCardSetting(request);
            return res;
        }

        [HttpPost]
        public async Task<MallCardFieldsSettingResponse> GetMallCardFieldsSetting()
        {
            var res = await MallCardSettingService.GetMallCardFieldsSetting();
            return res;
        }

        [HttpPost]
        public async Task<ResponseModel> PostMallCardSetting(MallCardSettingPostRequest request)
        {
            var res = await MallCardSettingService.PostMallCardSetting(request);
            return res;
        }


        /// <summary>
        /// Get商场
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MallCardSettingResponse> InitMallCardSetting(MallCardSettingGetRequest request)
        {
            var res = await MallCardSettingService.InitMallCardSetting(request);
            return res;
        }

        /// <summary>
        /// 获取商场会员卡配置-提供给开放平台
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MallCardSettingForOpenResponse> GetMallCardSettingForOpen(MallCardSettingForOpenRequest request)
        {
            var res = await MallCardSettingService.GetMallCardSettingForOpen(request);
            return res;
        }
        /// <summary>
        /// 获取会员权益配置-可见范围
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MemberCardConfigEquitySettingResponse> GetMemberCardConfigEquitySetting(MemberCardConfigEquitySettingRequest request)
        {
            var res = await MallCardSettingService.GetMemberCardConfigEquitySetting(request);
            return res;
        }
        /// <summary>
        /// 保存会员权益配置-可见范围
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MemberCardConfigEquitySettingSaveResponse> MemberCardConfigEquitySettingSave(MemberCardConfigEquitySettingSaveRequest request)
        {
            var res = await MallCardSettingService.MemberCardConfigEquitySettingSave(request);
            return res;
        }
    }
}
