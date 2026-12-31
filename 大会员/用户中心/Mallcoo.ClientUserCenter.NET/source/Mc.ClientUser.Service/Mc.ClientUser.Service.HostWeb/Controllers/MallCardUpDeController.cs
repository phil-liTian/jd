using Mc.ClientUser.Business.MallCardUpDeCenter.Model;
using Mc.ClientUser.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Controllers
{
    public class MallCardUpDeController : BaseApiController
    {
        /// <summary>
        /// 获取升降级规则列表V2
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GradeChangeRuleV2CModelResponse> GetGradeChangeRuleV2List(GradeChangeRuleV2CModelRequest request)
        {
            return await MallCardUPDeService.GetGradeChangeRuleV2List(request);
        }

        /// <summary>
        /// 获取会员卡升级相差条件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GradeMarginConditionModelResponse> GetMallCardUpCondition(GradeMarginConditionModelRequest request)
        {
            var res = await MallCardUPDeService.GetMallCardUpCondition(request);
            return res;
        }

        /// <summary>
        /// 会员升降级按现有升降级规则重新计算
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<MallCardUpDeModel>> MallCardUpDeGradeRecalculate(MallCardUpDeRequest request)
        {
            var res = await MallCardUPDeService.MallCardUpDeGradeRecalculate(request);
            return res;
        }

        /// <summary>
        /// 获取会员预降级记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetMallCardPreDeConditionResponse> GetMallCardPreDeCondition(GetMallCardPreDeConditionRequest request)
        {
            var res = await MallCardUPDeService.GetMallCardPreDeCondition(request);
            return res;
        }

        /// <summary>
        /// 添加保级记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> AddProtectionRecord(AddProtectionRecordRequest request)
        {
            var res = await MallCardUPDeService.AddProtectionRecord(request);
            return res;
        }

        /// <summary>
        /// 只升级会员等级并写入降级白名单（最低保护等级=目标等级）
        /// </summary>
        [HttpPost]
        public async Task<ResponseModel> UpgradeMemberLevelWithWhite(UpgradeMemberLevelWithWhiteRequest request)
        {
            return await MallCardUPDeService.UpgradeMemberLevelWithWhite(request);
        }

        /// <summary>
        /// 获取升降级规则列表(新版)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<NewGradeChangeRuleResponse> GetNewGradeChangeRuleList(NewGradeChangeRuleRequest request)
        {
            return await MallCardUPDeService.GetNewGradeChangeRuleList(request);
        }

        /// <summary>
        /// 获取会员预降级记录(新版)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetMallCardPreDeConditionResponse> GetNewMallCardPreDeCondition(GetMallCardPreDeConditionRequest request)
        {
            var res = await MallCardUPDeService.GetNewMallCardPreDeCondition(request);
            return res;
        }
    }
}
