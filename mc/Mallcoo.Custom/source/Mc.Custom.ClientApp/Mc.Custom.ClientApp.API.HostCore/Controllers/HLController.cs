using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.HL;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class HLController : BaseApiController
    {
        private HLService hlService => new HLService();

        #region 恒隆会员信息(定制)
        [HttpPost]
        public async Task<GetMemberProfileResponse> GetMemberProfile(GetMemberProfileRequest request)
        {
            var res = await hlService.GetMemberProfile(request);
            return res;
        }
        [HttpPost]
        [CheckUserToken]
        public async Task<GetMemberProfileResponse> GetMemberProfileV2(GetMemberProfileRequest request)
        {
            request.UID = UID;
            var res = await hlService.GetMemberProfileV2(request);
            return res;
        }
        #endregion


        #region 恒隆2.26.注册准会员(定制)
        [HttpPost]
        public async Task<RegisterPreMemberResponse> RegisterPreMember(RegisterPreMemberRequest request)
        {
            var res = await hlService.RegisterPreMember(request);
            return res;
        }
        #endregion

        #region 恒隆2.28.自助创建交易记录
        [HttpPost]
        public async Task<SelfCreateTransactionResponse> SelfCreateTransaction(SelfCreateTransactionRequest request)
        {
            var res = await hlService.SelfCreateTransaction(request);
            return res;
        }
        #endregion

        #region 恒隆 2.29.上传交易图片
        [HttpPost]
        public async Task<UploadTransactionImageResponse> UploadTransactionImage(UploadTransactionImageRequest request)
        {
            var res = await hlService.UploadTransactionImage(request);
            return res;
        }
        #endregion

        #region 恒隆 2.31.查询商户
        [HttpPost]
        public async Task<GetTenantsResponse> GetTenants(GetTenantsRequest request)
        {
            var res = await hlService.GetTenants(request);
            return res;
        }
        #endregion


        #region 恒隆 重新开卡
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> ReCreateMallcard(GetMemberProfileRequest request)
        {
            request.UID = UID;
            var res = await hlService.ReCreateMallcard(request);
            return res;
        }
        #endregion


        #region 恒隆 开卡
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> CreateMallcard(GetMemberProfileRequest request)
        {
            request.UID = UID;
            var res = await hlService.CreateMallcard(request);
            return res;
        }
        [HttpPost]
        [CheckUserToken] 
        public async Task<ResponseModel> HLCreateMallcard(GetMemberProfileRequest request)
        {//线上有卡，直接本地开卡，线上无卡，线上开卡
            request.UID = UID;
            var res = await hlService.HLCreateMallcard(request);
            return res;
        }
        #endregion


        #region 恒隆短信发送

        [HttpPost]
        public async Task<SendMobileMessageResponse> SendMobileMessage(SendMobileMessageRequest request)
        {
            var res = await hlService.SendMobileMessage(request);
            return res;
        }

        #endregion

        #region 恒隆积分商城
        /// <summary>
        /// 查询账户积分信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Service.ContractModel.ResponseModel<string>> GetPointAccountInfo(GetPointAccountInfo request)
        {
            request.UID = UID;
            return await hlService.GetPointAccountInfo(request);
        }
        /// <summary>
        /// 查询账户积分历史
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetPointHistoryResponse> GetPointHistory(GetPointHistoryRequest request)
        {
            request.UID = UID;
            return await hlService.GetPointHistory(request);
        }

        /// <summary>
        /// 查询兑换分类
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetRewardSubjectResponse> GetRewardSubject(GetRewardSubjectRequest request)
        {
            request.UID = UID;
            return await hlService.GetRewardSubject(request);
        }

        /// <summary>
        /// 查询兑换列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetRewardListResponse> GetRewardList(GetRewardListRequest request)
        {
            request.UID = UID;
            return await hlService.GetRewardList(request);
        }

        /// <summary>
        /// 查询奖赏详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetRewardItemResponse> GetRewardItem(GetRewardItemRequest request)
        {
            request.UID = UID;
            return await hlService.GetRewardItem(request);
        }

        /// <summary>
        /// 查询会员类型
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetTiersResponse> GetTiers(GetTiersRequest request)
        {
            return await hlService.GetTiers(request);
        }

        /// <summary>
        /// 兑换奖赏
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetRewardRedemptionResponse> GetRewardRedemption(GetRewardRedemptionRequest request)
        {
            request.UID = UID;
            return await hlService.GetRewardRedemption(request);
        }

        /// <summary>
        /// 查询奖赏兑换历史
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetRedemptionHistoryResponse> GetRedemptionHistory(GetRedemptionHistoryRequest request)
        {
            request.UID = UID;
            return await hlService.GetRedemptionHistory(request);
        }

        /// <summary>
        /// 查询奖赏兑换历史
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetRedemptionRecordResponse> GetRedemptionRecord(GetRedemptionRecordRequest request)
        {
            request.UID = UID;
            return await hlService.GetRedemptionRecord(request);
        }
        /// <summary>
        /// 取消兑换
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetVoidRedemptionResponse> GetVoidRedemption(GetVoidRedemptionRequest request)
        {
            request.UID = UID;
            return await hlService.GetVoidRedemption(request);
        }
        /// <summary>
        /// 检查是否VIP
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Service.ContractModel.ResponseModel<int>> CheckVIP(GetMemberProfileRequest request)
        {
            request.UID = UID;
            return await hlService.CheckVIP(request);
        }
        #endregion

        #region 无锡恒隆扫码积分
        /// <summary>
        /// 扫码积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<SelfCreateTransactionResponse> GetBonus(QRSelfCreateTransactionRequest request)
        {
            var res = await hlService.GetBonus(request);
            return res;
        }
        #endregion
    }
}
