using Mc.ClientUser.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Controllers
{
    public class MemberCardConfigController : BaseApiController
    {
        [HttpPost]
        public async Task<MemberCardConfigInitResponse> InitMemberCardConfig(MemberCardConfigInitRequest request)
        {
            return await MemberCardConfigSerivce.InitMemberCardConfig(request);
        }
        /// <summary>
        /// 查询商场会员卡集合
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MemberCardConfigResponse> GetMemberCardConfig(MemberCardConfigRequest request)
        {
            return await MemberCardConfigSerivce.GetMemberCardConfig(request);

        }

        /// <summary>
        /// 会员卡样变化通知
        /// </summary>
        /// <param name="memberCardConfigID"></param>
        /// <param name="act"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> MemberCardConfigNotify(MemberCardConfigNotifyRequest request)
        {
            return await MemberCardConfigSerivce.MemberCardConfigNotify(request);
        }
        /// <summary>
        /// 会员卡变化通知
        /// </summary>
        /// <param name="memberCardConfigID"></param>
        /// <param name="act"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> MallCardNotify(MallCardNotifyRequest request)
        {
            return await MemberCardConfigSerivce.MallCardNotify(request);
        }

        [HttpPost]
        public async Task<ResponseModel> AliPayMemberBenefit(AliPayMemberBenefitRequest request)
        {
            return await MemberCardConfigSerivce.AliPayMemberBenefit(request);
        }

        [HttpPost]
        public async Task<ResponseModel> AddAliPayVipCardConfig(AliPayVipCardConfigRequest request)
        {
            return await MemberCardConfigSerivce.AddAliPayVipCardConfig(request);
        }

        /// <summary>
        /// 获取第三方平台关联信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetMemberCardConfigSNSResponse> GetMemberCardConfigSNS(GetMemberCardConfigSNSRequest request)
        {
            return await MemberCardConfigSerivce.GetMemberCardConfigSNS(request);
        }
    }
}
