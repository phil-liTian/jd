using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.AuctionPayment;
using Mc.Custom.ClientApp.Service.ContractModel.BFC;
using Mc.Custom.ClientApp.Service.ContractModel.YYWL;
using Mc.Custom.ClientApp.Service.ContractModel.Logs;
using Mc.Custom.ClientApp.Service.ContractModel.Point;
using Mc.PayCenter.Protocol;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.Custom.ClientApp.Service.ContractModel.Common;
using System;
using System.Collections.Generic;
using Mc.Custom.ClientApp.Service.ContractModel.Shop;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class CommonController : BaseApiController
    {
        private CommonService commonService => new CommonService();

        /// <summary>
        /// 获取猫酷升降级
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<MemberDemotionConditionResponse> QueryMcMemberDemotionCondition(BaseMallIdUIDRequest request)
        {
            try
            {
                request.UID = UID;
                return await commonService.QueryMcMemberDemotionCondition(request);
            }
            catch (Exception ex)
            {
                return new MemberDemotionConditionResponse() { Code = 500, Message = ex.Message };
            }

        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<MemberDemotionConditionResponse> QueryMemberDemotionConditionAsync(BaseMallIdUIDRequest request)
        {
            try
            {
                request.UID = UID;
                return await commonService.QueryMemberDemotionConditionAsync(request);
            }
            catch (Exception ex)
            {
                return new MemberDemotionConditionResponse() { Code = 500, Message = ex.Message };
            }

        }

        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> SendVCode(CheckCodeRequest request)
        {
            return await commonService.SendVCode(request);
        }

        /// <summary>
        /// 注册验证码-会判断是否已注册
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> SendRegVCode(CheckCodeRequest request)
        {
            return await commonService.SendRegVCode(request);
        }


        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> VerifyVCode(CheckCodeRequest request)
        {
            return await commonService.VerifyVCode(request);
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<MallCardGetResponse> GetMallCard(GetMallCardRequest request)
        {
            request.UID = UID;
            return await commonService.GetMallCard(request);
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<UserGetResponse> GetUserInfo(UserGetRequest request)
        {
            request.UID = UID;
            return await commonService.GetUserinfo(request);
        }

        /// <summary>
        /// 获取关键字列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<KeywordResponse> GetKeywordList(CommonRequest request)
        {
            return await commonService.GetKeywordList(request);
        }

        /// <summary>
        /// icon图标管理
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IconResponse> GetIconList(IconRequest request)
        {
            return await commonService.GetIconList(request);
        }


        /// <summary>
        ///  获取用户信息及卡数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetUserAndMallCardResponse> GetUserAndMallCard(CommonRequest request)
        {
            request.UID = UID;
            return await commonService.GetUserAndMallCard(request);
        }

        /// <summary>
        ///  我的券数量查询（支持多种组合条件，查询某个用户的券数量）【异步】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<long>> GetMyCouponCount(CommonRequest request)
        {
            return await commonService.GetMyCouponCount(request);
        }

        /// <summary>
        ///  获取用户信息，根据手机号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<UserGetResponse> GetUserInfoByMobile(UserGetRequest request)
        {
            return await commonService.GetUserInfoByMobile(request);
        }

        /// <summary>
        ///  获取用户信息，根据卡号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MallCardGetResponse> GetUserInfoByCardNo(CommonRequest request)
        {
            return await commonService.GetUserInfoByCardNo(request);
        }
        /// <summary>
        /// 获取用户手机号，根据入参
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> GetUserMobileByParam(CommonRequest request)
        {
            return await commonService.GetUserMobileByParam(request);
        }

        /// <summary>
        /// 添加会员标签标签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ClientUser.Service.ContractModel.ResponseModel> AddMemberTag(XTDValidateRequest request)
        {
            return await commonService.AddMemberTag(request);
        }

        /// <summary>
        ///  获取用户手机号-带星号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> GetUserMobileHide(UserGetRequest request)
        {
            request.UID = UID;
            return await commonService.GetUserMobileHide(request);
        }
        /// <summary>
        /// 获取商场卡等级配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MemberCardConfigResponse> GetMemberCardConfig(MemberCardConfigRequest request)
        {
            return await commonService.GetMemberCardConfig(request);
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<UserCheckInListResponse> GetUserCheckInList(UserCheckInListRequest request)
        {
            return await commonService.GetUserCheckInList(request);
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<GetNoticeFavoriteAndCheckinCountResponse> GetNoticeFavoriteAndCheckinCount(GetNoticeFavoriteAndCheckinCountRequest request)
        {
            request.UserID = UID;
            return await commonService.GetNoticeFavoriteAndCheckinCount(request);
        }

        #region 商场Logo信息
        /// <summary>
        /// 获取商场Logo信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<string>> GetMallLogo(CommonRequest request)
        {
            return await commonService.GetMallLogo(request);
        }
        #endregion


        #region 获取我的订单数量
        /// 获取我的订单数量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        //[CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> GetMyOrderCount(CommonRequest request)
        {
            request.UID = 1583845;
            return await commonService.GetMyOrderCount(request);
        }
        #endregion


        #region 拍卖支付下单接口
        [HttpPost]
        //[CheckUserToken]
        public async Task<AuctionPaymentResponse> AuctionPayment(AuctionPaymentRequest request)
        {
            //request.UID = UID;
            return await commonService.AuctionPayment(request);
        }

        /// <summary>
        /// 支付中心支付成功回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> AuctionPayOrderNotify(AppPayNotify notify)
        {
            Raven.Rpc.IContractModel.ResponseModel<int> result = new Raven.Rpc.IContractModel.ResponseModel<int>() { Code = 1 };
            if (notify == null)
            {
                result.Code = 0;
                result.Message = "参数异常";
                return result;
            }
            return await commonService.AuctionPayOrderNotify(notify);
        }
        #endregion

        #region 拍卖支付订单查询

        /// 拍卖支付订单查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel<int>> GetAuctionPaymentOrder(AuctionPaymentRequest request)
        {
            var res = await commonService.GetAuctionPaymentOrder(request);
            return res;
        }

        #endregion


        #region 异常日志记录
        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> AddExLog(ExceptionLogRequest request)
        {
            return await commonService.AddExLog(request);
        }
        #endregion


        #region 武汉花园道 升级相差条件
        /// <summary>
        ///  升级相差条件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetMallCardUpConditionResponse> GetMallCardUpCondition(GetMallCardUpConditionRequest request)
        {
            request.UID = UID;
            return await commonService.GetMallCardUpCondition(request);
        }
        #endregion

        #region 升降级 规则列表
        /// <summary>
        ///  升降级 规则列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GradeChangeRuleV2CModelResponse> GetGradeChangeRuleList(GetMallCardUpConditionRequest request)
        {
            request.UID = UID;
            return await commonService.GetGradeChangeRuleList(request);
        }
        #endregion

        #region 商户数据同步
        /// <summary>
        /// 商户数据同步
        /// </summary>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> ShopDataSyncJob(BaseMallIdRequest request)
        {
            DataSyncService.ShopSyncJob(request);
            return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel { };
        }

        /// <summary>
        /// 重置商户同步时间
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> ResetShopDataSyncTime(InitShopSyncRequest request)
        {
            await DataSyncService.ResetShopDataSyncTime(request);
            return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel { };
        }


        /// <summary>
        /// 业态数据同步
        /// </summary>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> CommercialDataSyncJob(BaseMallIdRequest request)
        {
            DataSyncService.CommercialSyncJob(request);
            return new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel { };
        }

        [HttpPost]
        public async Task<bool> deleteShopSyncData(DeleteShopSyncDataRequest request)
        {
            return await DataSyncService.deleteShopSyncData(request);
        }
        /// <summary>
        ///初始化商户同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> initShopSync(InitShopSyncRequest request)
        {
            return await DataSyncService.initShopSync(request);
        }
        #endregion

        #region crm3.0 清零积分详情接口
        /// <summary>
        ///   清零积分详情接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ClearBonusModelResponse> GetClearBonusDetail(GetMallCardUpConditionRequest request)
        {
            request.UID = UID;
            return await commonService.GetClearBonusDetail(request);
        }

        /// <summary>
        ///   清零积分接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GroupMallClearBonusModelResponse> GetMallClearBonus(GetMallCardUpConditionRequest request)
        {
            request.UID = UID;
            return await commonService.GetMallClearBonus(request);
        }

        #endregion

        #region  上年未处理积分
        /// <summary>
        ///   上年未处理积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> GetMemberByCardNoForPoint(CommonRequest request)
        {
            request.UID = UID;
            return await commonService.GetMemberByCardNoForPoint(request);
        }

        #endregion

        #region 通用身份证号验证（第三方） 实名认证
        [HttpPost]
        public async Task<RealNameResponse> GetIdCheck(RealNameRequest request)
        {
            var res = await commonService.GetIdCheck(request);
            return res;
        }

        #endregion

        #region 通用 定制广告 轮播图接口 
        /// <summary>
        ///  定制广告 轮播图
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ADConfigResponse> GetFocusPhotos(ADConfigRequest request)
        {
            return await commonService.GetFocusPhotos(request);
        }
        #endregion


        /// <summary>
        /// 发送测试邮件
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<Service.ContractModel.ResponseModel> SendTestEmail(long mallId, string configKey)
        {
            var configs = await MallExtentionConfigService.GetMallExtentionConfigValue<string[]>(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mallId,
                ConfigKey = configKey,
            });
            if (configs.Item1)
            {
                await CommonService.GetInstance.SendSysEmail(configs.Item2, null, "这是一封测试邮件", "测试邮件通知服务是否正常", false);
                return new Service.ContractModel.ResponseModel() { Code = 0 };
            }
            return new Service.ContractModel.ResponseModel() { Code = 1 };
        }

        /// <summary>
        /// 查询用户清零积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<UserExpiredBounsResponse> GetUserExpiredBonus(BaseMallIdRequest request)
        {
            return await commonService.GetUserExpiredBonus(request,UID);
        }
        /// <summary>
        /// 获取升降级规则列表（新规则）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<MemberCardGradeChangeRuleModelResponseV3> GetGradeChangeRuleListV3(BaseMallIdUIDRequest request)
        {
            request.UID = UID;
            return await commonService.GetGradeChangeRuleListV3(request);
        }
        /// <summary>
        /// 获取会员预降级记录V3
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<Mc.Custom.ClientApp.Service.ContractModel.Common.GetMallCardPreDeConditionV3Model>> GetMallCardPreDeConditionV3(BaseMallIdUIDRequest request)
        {
            request.UID = UID;
            return await commonService.GetMallCardPreDeConditionV3(request);
        }
        /// <summary>
        /// 会员攻略-获取升降级规则描述
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GradeMarginConditionCModelResponse> GetMallCardUpConditionV3(BaseMallIdUIDRequest request)
        {
            request.UID = UID;
            return await commonService.GetMallCardUpConditionV3(request);
        }
    }
}
