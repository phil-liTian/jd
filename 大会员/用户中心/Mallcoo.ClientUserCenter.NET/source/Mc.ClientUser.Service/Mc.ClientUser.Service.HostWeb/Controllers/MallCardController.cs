using Mallcoo.Security;
using Mc.ClientUser.Cache;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.HostWeb.Filters;
using Mc.ClientUser.ThirdPartAgent;
using Mc.Mall.Code;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Controllers
{
    public class MallCardController : BaseApiController
    {
        /// <summary>
        /// Get会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MallCardGetResponse> GetMallCard(MallCardGetRequest request)
        {
            return await MallCardService.GetMallCard(request);
        }
        /// <summary>
        /// Post会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<UserLoginCModelResponse> PostMallCard(MallCardPostRequestV2 request)
        {
            return await MallCardService.PostMallCard(request);
        }

        /// <summary>
        ///用户第三方CRM开卡列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MallCardThirdGetResponse> GetUserCardThirdList(MallCardThirdGetRequest request)
        {
            return await MallCardService.GetUserCardThirdList(request);
        }

        /// <summary>
        /// 获取会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetMemberPrivilegeResponse> GetMemberPrivilege(GetMemberPrivilegeRequest request)
        {
            return await MallCardService.GetMemberPrivilege(request);
        }

        /// <summary>
        /// 获取用户积分列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<BonusHistoryCModelResponse> GetBonusHistoryList(BonusHistoryCModelRequest request)
        {
            return await MallCardService.GetBonusHistoryList(request);
        }
        [HttpPost]
        public async Task<BonusHistoryCModelResponseV2> GetBonusHistoryListV2(BonusHistoryCModelRequest request)
        {
            return await MallCardService.GetBonusHistoryListV2(request);
        }
        /// <summary>
        /// 获取积分详细
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<BonusHistoryDetallsRes> GetBonusHistoryDetalls(BonusHistoryWhereReq req)
        {

            return await MallCardService.GetDetallsById(req.UserID, req.Id);
        }

        /// <summary>
        /// 解除会员卡绑定
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> UnBindMallCard(UnBindMallCardRequest request)
        {
            return await MallCardService.UnBindMallCard(request);
        }
        /// <summary>
        /// 修改会员卡状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [BlowMall]
        public async Task<ResponseModel> ChangeMallCardStatus(ChangeMallCardStatusRequest request)
        {
            return await MallCardService.ChangeMallCardStatus(request);
        }

        /// <summary>
        /// 更新会员卡数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [BlowMall]
        public async Task<ResponseModel> UpdateMallCard(UpdateMallCardRequest request)
        {
            return await MallCardService.UpdateMallCard(request);
        }

        /// <summary>
        /// 修改线上会员卡等级
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [BlowMall]
        public async Task<ResponseModel> UpdateOnlineMallCard(UpdateOnlineMallCardRequest request)
        {
            return await MallCardService.UpdateOnlineMallCard(request);
        }

        /// <summary>
        /// 批量获取会员信息(消息中心，支付中心)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetBatchMallCardResponse> GetBatchMallCard(GetBatchMallCardRequest request)
        {
            return await MallCardService.GetBatchMallCard(request);
        }


        /// <summary>
        /// 批量获取分页会员信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetBatchMallCardResponse> GetBatchPagingMallCard(GetBatchPagingMallCardRequest request)
        {
            return await MallCardService.GetBatchPagingMallCard(request);
        }

        /// <summary>
        /// 支付宝付费会员绑定Mallcoo会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> BindAliPayVipMember(AliPayVipMemberRequest request)
        {
            return await MallCardService.BindAliPayVipMember(request);
        }
        /// <summary>
        /// 绑定Tmall会员
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<BindTmallMemberResponse> BindTmallMember(BindTmallMemberRequest request)
        {
            return await MallCardService.BindTmallMember(request);
        }
        /// <summary>
        /// 线下会员变更通知接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> MemberNotice(MemberNoticeRquest request)
        {
            return await MemberNoticeService.MemberNotice(request);
        }

        /// <summary>
        /// 获取会员等级变更记录信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetGradeRecordResponse> GetGradeRecord(GetGradeRecordRequest request)
        {
            return await MallCardService.GetGradeRecord(request);
        }
        /// <summary>
        /// 获取动态会员码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetDynamicMemberNoResponse> GetDynamicMemberNo(GetDynamicMemberNoRequest request)
        {
            return await MallCardService.GetDynamicMemberNo(request);
        }

        /// <summary>
        /// 获取会员与第三方SNS平台关联
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetMallCardSNSResponse> GetMallCardSNS(GetMallCardSNSRequest request)
        {
            return await MallCardService.GetMallCardSNS(request);
        }

        /// <summary>
        /// 获取会员信息-根据动态会员码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetMallCardByDynamicNoResponse> GetMallCardByDynamicMemberNo(GetMallCardByDynamicNoRequest request)
        {
            return await MallCardService.GetMallCardByDynamicMemberNo(request);
        }

        /// <summary>
        /// 获取异步开卡信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetAsyncOpenCardResponse> GetAsyncOpenCard(GetAsyncOpenCardRequest request)
        {
            return await MallCardService.GetAsyncOpenCard(request);
        }

        /// <summary>
        /// 会员注销(暂后台使用)-只注销会员
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [BlowMall]
        public async Task<ResponseModel> LoginOffMallCard(LoginOffMallCardRequest request)
        {
            return await MallCardService.LoginOffMallCard(request);
        }

        /// <summary>
        /// 获取会员最近一次等级变更记录信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetLastGradeRecordResponse> GetLastGradeRecord(GetGradeRecordRequest request)
        {
            return await MallCardService.GetLastGradeRecord(request);
        }

        /// <summary>
        /// 根据手机号获取对应商场的用户ID
        /// </summary>
        [HttpPost]
        public async Task<GetMallCardUserIDResponse> GetUserID(GetMallCardUserIDRequest request)
        {
            return await MallCardService.GetUserIDAsync(request);
        }

        /// <summary>
        /// 查询用户资料修改记录
        /// </summary>
        [HttpPost]
        public async Task<Service.ContractModel.GetUserInfoChangeHistoryResponse> GetUserInfoChangeHistory(GetUserInfoChangeHistoryRequest request)
        {
            return await MallCardService.GetUserInfoChangeHistory(request);
        }

        /// <summary>
        /// 查询用户资料修改记录明细
        /// </summary>
        [HttpPost]
        public async Task<Service.ContractModel.GetUserInfoChangeItemsResponse> GetUserInfoChangeItems(GetUserInfoChangeItemsRequest request)
        {
            return await MallCardService.GetUserInfoChangeItems(request);
        }

        /// <summary>
        /// 获取升降级备注配置
        /// </summary>
        [HttpPost]
        public async Task<Service.ContractModel.GetGradeCommentConfigResponse> GetGradeCommentConfig(GetGradeCommentConfigRequest request)
        {
            return await MallCardService.GetGradeCommentConfig(request);
        }

        /// <summary>
        /// 查询消费积分汇总(批量)
        /// </summary>
        [HttpPost]
        public async Task<Service.ContractModel.GetConsBonusSumBatchResponse> GetConsBonusSumBatch(GetConsBonusSumBatchRequest request)
        {
            return await MallCardService.GetConsBonusSumBatch(request);
        }

        /// <summary>
        /// 获取用户消费金额总和
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.GetConsumeAmonutSumResponse> GetConsumeAmonutSum(GetConsumeAmonutSumRequest request)
        {
            return await MallCardService.GetConsumeAmonutSum(request);
        }


        #region 招商定制接口
        /// <summary>
        /// 查询荟豆历史
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.GetZsskHuiDouListResponse> ZsskGetHuiDouList(GetZsskHuiDouListRequest request)
        {
            return await MallCardService.ZsskGetHuiDouList(request);
        }

        /// <summary>
        /// 查询荟豆详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.GetZsskHuiDouDetailResponse> ZsskGetHuiDouDetail(GetZsskHuiDouDetailRequest request)
        {
            return await MallCardService.ZsskGetHuiDouDetail(request);
        }

        /// <summary>
        /// 切换成社商银行的时候，crm中用户积分拆解详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.GetCrmUserBonusDetailListResponse> GetCrmUserBonusDetailList(GetCrmUserBonusDetailListRequest request)
        {
            return await MallCardService.GetCrmUserBonusDetailList(request);
        }
        #endregion

        #region {开发平台定制接口（交投定制）}


        /// <summary>
        /// 查询会员信息（开放平台查询会员，仅支持：加密手机号、临时授权码）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MallCardGetForOpenResponse> GetMallCardForOpen(MallCardGetForOpenRequest request)
        {
            var response = new MallCardGetForOpenResponse();
            try
            {
                if (request == null || (string.IsNullOrWhiteSpace(request.EncryptedMobile) && string.IsNullOrWhiteSpace(request.Ticket)))
                {
                    response.Code = CodeEnum.Error.GetValue();
                    response.Message = "参数错误";
                    return response;
                }
                return await MallCardService.GetMallCardForOpenAsync(request);
            }
            catch (Exception ex)
            {
                Mallcoo.Extensions.NLogFactory.Instance.Error($"{ex.Message} | {ex.StackTrace}");
                response.Code = CodeEnum.Error.GetValue();
                response.Message = CodeEnum.Error.GetDesc();
                return response;
            }
        }

        #endregion

        #region 会员信息查询 - 与会员卡号、微信公众号OpenID、OpenUserID四选一，四选一内第一优先级，查不到不做其它入参补充查询
        /// <summary>
        /// 会员信息查询（与会员卡号、微信公众号OpenID、OpenUserID四选一，四选一内第一优先级，查不到不做其它入参补充查询）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MallCardGetInfoResponse> GetMallCardInfo(MallCardGetInfoRequest request)
        {
            return await MallCardService.GetMallCardInfo(request);
        }
        #endregion
    }
}
