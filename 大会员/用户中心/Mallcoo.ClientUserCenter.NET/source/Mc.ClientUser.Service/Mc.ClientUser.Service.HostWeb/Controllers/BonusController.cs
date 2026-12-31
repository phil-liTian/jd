using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.HostWeb.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Controllers
{
    /// <summary>
    /// 会员积分服务
    /// </summary>
    public class BonusController : BaseApiController
    {
        /// <summary>
        /// 修改积分接口
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="sid">商户ID</param>
        /// <param name="uid">用户ID</param>  
        /// <param name="p">积分</param>
        /// <param name="r">描述</param>
        /// <param name="refid">关联订单唯一编号</param>
        /// <param name="co">消费金额</param>
        /// <param name="bac">积分操作行为</param>
        /// <param name="pwd">会员密码</param>
        /// <param name="_s">调用来源</param>
        /// <returns></returns>
        [HttpPost]
        [BlowMall]
        public async Task<BonusPostResponse> ModifyVipBonus(BonusPostRequest request)
        {
            var res = await BonusService.ModifyVipBonus(request);
            return res;
        }

        /// <summary>
        /// 会员加积分【itiandi定制】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [BlowMall]
        public async Task<BonusPostResponse> ModifyVipAddBonus(BonusAddBonusPostRequest request)
        {
            var res = await BonusService.ModifyVipAddBonus(request);
            return res;
        }

        /// <summary>
        /// 批量修改积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [BlowMall]
        public async Task<ModifyVipBonusBatchResponse> ModifyVipBonusBatch(ModifyVipBonusBatchRequest request)
        {
            var res = await BonusService.ModifyVipBonusBatch(request);
            return res;
        }
        /// <summary>
        /// 查询积分
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<BonusGetResponse> GetBonus([FromBody] BonusGetRequest request)
        {
            var res = await BonusService.GetBonus(request);
            return res;
        }

        /// <summary>
        /// 根据积分动作查询积分活动赢获取的积分值(目前只支持活跃积分)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetGainByBonusActionResponse> GetGainByBonusAction(GetGainByBonusActionRquest request)
        {
            var res = await BonusService.GetGainByBonusAction(request);
            return res;
        }

        /// <summary>
        /// 获取拍照申请记录列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PosTicketBonusResponse> GetPosTicketBonus(PosTicketBonusRequest request)
        {
            var res = await BonusService.GetPosTicketBonus(request);
            return res;
        }

        /// <summary>
        /// 获取拍照申请记录列表V2（返回更多信息）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PosTicketBonusResponseV2> GetPosTicketBonusV2(PosTicketBonusRequestV2 request)
        {
            var res = await BonusService.GetPosTicketBonusV2(request);
            return res;
        }

        /// <summary>
        /// 获取拍照申请记录详情(含消费单的退货信息)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetPosTicketBonusDetailsResponse> GetPosTicketBonusDetails(GetPosTicketBonusDetailsRequest request)
        {
            var res = await BonusService.GetPosTicketBonusDetails(request);
            return res;
        }


        /// <summary>
        /// 获取积分引导数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PreUserBonusResponse> GetPreUserBonus(PreUserBonusRequest request)
        {
            var res = await BonusService.GetPreUserBonus(request);
            return res;
        }
        /// <summary>
        /// 线下消费积分同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [BlowMall]
        public async Task<ResponseModel> UpdateCRMConsumeBonus(UpdateCRMConsumeBonusResquest request)
        {
            var res = await BonusService.UpdateCRMConsumeBonus(request);
            return res;
        }
        /// <summary>
        /// 线下消费积分同步,支持多种支付方式，多种优惠方式
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [BlowMall]
        public async Task<ResponseModel> UpdateCRMConsumeBonusV2(UpdateCRMConsumeBonusResquestV2 requestv2)
        {
            var res = await BonusService.UpdateCRMConsumeBonusV2(requestv2);
            return res;
        }

        /// <summary>
        /// 车场积分回滚接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<BonusRollbackResponse> BonusRollback(BonusRollbackRequest request)
        {
            var res = await BonusService.BonusRollback(request);
            return res;
        }

        /// <summary>
        /// 获取用户到期的积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<UserExpiredBounsResponse> GetUserExpiredBouns(UserExpiredBounsRequest request)
        {
            var res = await BonusService.GetUserExpiredBouns(request);
            return res;
        }

        /// <summary>
        /// 积分清零的积分计算或者积分清零操作
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<BonusClearResponse> BonusClear(BonusClearRequest request)
        {
            var res = await BonusService.BonusClear(request);
            return res;
        }

        [HttpPost]
        public async Task<CheckPTBonusIsExistResponse> CheckPosTicketBonusIsExist(CheckPTBonusIsExistRequest request)
        {
            var res = await BonusService.CheckPosTicketBonusIsExist(request);
            return res;
        }

        [HttpPost]
        public async Task<GetWaitApprovePTBonusResponse> GetWaitApprovePTBonus(GetWaitApprovePTBonusRequest request)
        {
            var res = await BonusService.GetWaitApprovePTBonus(request);
            return res;
        }
        /// <summary>
        /// 积分回滚
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ModifyVipBonusRevokeResponse> ModifyVipBonusRevoke(ModifyVipBonusRevokeRequest request)
        {
            var res = await BonusService.ModifyVipBonusRevoke(request);
            return res;
        }

        /// <summary>
        /// 获取商场待审核的超上限积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetWaitApproveBonusLimitResponse> GetWaitApproveBonusLimit(GetWaitApproveBonusLimitRequest request)
        {
            var res = await BonusService.GetWaitApproveBonusLimit(request);
            return res;
        }
        /// <summary>
        /// 获取商场审核失败拍照积分数量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetFailPosTicketBonusResponse> GetFailPosTicketBonus(GetFailPosTicketBonusRequest request)
        {
            var res = await BonusService.GetFailPosTicketBonus(request);
            return res;
        }

        /// <summary>
        /// 获取积分清零配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetBonusClearConfigResponse> GetBonusClearConfig(GetBonusClearConfigRequest request)
        {
            var res = await BonusService.GetBonusClearConfig(request);
            return res;
        }
        /// <summary>
        /// 线下积分审核回调接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> CRMBonusVerifyCallBack(CRMBonusVerifyCallBackRequest request)
        {
            var res = await BonusService.CRMBonusVerifyCallBack(request);
            return res;
        }

        /// <summary>
        /// 线下积分作废回调接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> CRMBonusInvalidCallBack(CRMBonusInvalidCallBackRequest request)
        {
            var res = await BonusService.CRMBonusInvalidCallBack(request);
            return res;
        }

        /// <summary>
        /// 获取用户积分清零明细
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetClearBonusDetailResponse> GetClearBonusDetail(GetClearBonusDetailRequest request)
        {
            var res = await BonusService.GetClearBonusDetail(request);
            return res;
        }

        /// <summary>
        /// 获取用户积分清零计划
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<UserExpiredBounsPlanResponse> GetUserExpiredBounsPlan(UserExpiredBounsPlanRequest request)
        {
            var res = await BonusService.GetUserExpiredBounsPlan(request);
            return res;
        }

        /// <summary>
        /// 积分变动查询支持分页接口(开放平台)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetBonusListForOpenResponse> GetBonusListForOpen(GetBonusListForOpenRequest request)
        {
            var res = await BonusService.GetBonusListForOpen(request);
            return res;
        }

        /// <summary>
        /// 获取客服台积分列表(指定审核人版，提供给猫管家)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetCsTicketBonusResponseForMG> GetCsTicketBonusListForMG(GetCsTicketBonusListRequestForMG request)
        {
            var res = await BonusService.GetCsTicketBonusListForMG(request);
            return res;
        }

        /// <summary>
        /// 获取客服台积分详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetCsTicketBonusDetailResponseForMG> GetCsTicketBonusDetailForMG(GetCsTicketBonusDetailRequestForMG request)
        {
            var res = await BonusService.GetCsTicketBonusDetailForMG(request);
            return res;
        }

        /// <summary>
        /// 获取作废原因配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<BonusDiscardReasonGetResponse> GetBonusDiscardReason(BonusDiscardReasonGetRequest request)
        {
            var res = await BonusService.GetBonusDiscardReason(request);
            return res;
        }


    }
}
