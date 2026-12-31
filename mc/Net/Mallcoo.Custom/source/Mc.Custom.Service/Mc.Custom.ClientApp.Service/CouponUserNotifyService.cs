using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository.Coupon;
using Mc.Custom.ClientApp.Service.ContractModel.Coupons;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 券核销
    /// </summary>
    public class CouponUserNotifyService
    {

        #region 卓越集团
        /// <summary>
        /// 卓越集团
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.MQ.MQNoResultResponse> CouponUseNotify_ZhuoYueGroup(MQCouponUseNotifyModel request)
        {
            try
            {
                var mallCard = await CommonService.GetInstance.ClientUser_GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = request.MallID,
                    UserID = request.UserID
                });
                if (mallCard.Code != 1)
                {
                    return new MQNoResultResponse()
                    {
                        Code = mallCard.Code,
                        Message = mallCard.Message
                    };
                }
                var couponInfo = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CouponByIDOrVCodeAsync(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.CouponByIDOrVCodeParam
                {
                    MallID = request.MallID,
                    VCode = request.VCode,
                });
                if (couponInfo.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    return new MQNoResultResponse() { Code = couponInfo.Code.GetValue(), Message = couponInfo.Message };
                }
                string cardCode = "";
                var cardConfig = await CommonService.GetInstance.ClientUser_MemberCardConfigAsync(new MemberCardConfigRequest() { MallID = request.MallID });
                if (cardConfig.Code == 1)
                {
                    if (mallCard.Data.CardTypeID.HasValue)
                    {
                        cardCode = cardConfig.Data.FirstOrDefault(s => s.ID == mallCard.Data.CardTypeID.Value)?.Code;
                    }
                    else
                    {
                        cardCode = cardConfig.Data.FirstOrDefault(s => s.CardLevel == mallCard.Data.CardLevel)?.Code;
                    }
                }
                var jsonData = new
                {
                    mallID = request.MallID,
                    userID = request.UserID,
                    cardNo = mallCard.Data.CardNo,
                    mobile = mallCard.Data.Mobile,
                    id = request.CouponID,
                    cvrId = request.CVRID,
                    vcode = request.VCode,
                    cardVoucherName = request.Name,
                    cardVoucherType = request.Type.GetValue(),
                    picId = request.ChannelEnumValue.GetValue(),
                    verification = request.Verification.GetValue(),
                    verificationSource = request.VerificationSource.GetValue(),
                    operatorTime = request.OperatorTime.DateTimeToString(),
                    operatorShopName = request.OperatorShopName,
                    operatorMallName = request.OperatorMallName,
                    operatorName = request.OperatorName,
                    picmId = request.PICMID,
                    sendTime = request.SendTime.DateTimeToString(),
                    cardTypeID = cardCode
                }.ToJson();
                var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.MallID,
                    Method = "CouponUse",
                    Args = new List<string>() { jsonData }
                });
                return new MQNoResultResponse() { Code = result.Code, Message = result.Message };
            }
            catch (Exception ex)
            {
                return new MQNoResultResponse() { Code = 500, Message = ex.Message };
            }
        }
        #endregion

        #region 旅悦荟
        /// <summary>
        /// 旅悦荟
        /// 卷核销通知
        /// </summary>
        /// <param name="request"></param>
        /// <param name="couponSettingRepo"></param>
        /// <returns></returns>
        public static async Task<ContractModel.MQ.MQNoResultResponse> Lyh_CouponUseNotify(MQCouponUseNotifyRequest request, XYTGHGiftCouponSettingRepo couponSettingRepo)
        {
            var _request = request.Data;
            var user = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest()
            {
                MallID = _request.MallID,
                UID = _request.UserID,
            });
            if (user.Code != 1)
            {
                return new ContractModel.MQ.MQNoResultResponse() { Code = 0, Message = "未找到对应的用户" };
            }
            var couponInfo = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CouponByIDOrVCodeAsync(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.CouponByIDOrVCodeParam
            {
                MallID = _request.MallID,
                VCode = _request.VCode,
            });
            if (couponInfo.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                return new Service.ContractModel.MQ.MQNoResultResponse() { Code = couponInfo.Code.GetValue(), Message = couponInfo.Message };
            }
            //查询券同步规则
            var entity = await couponSettingRepo.getByMallIDAndRuleIDAsync(_request.MallID);
            //如果配置了核销通知规则 并且核销的券在规则中则通知
            if (entity != null && entity.Any(f => f.CardVoucherRuleNo == couponInfo.Data.CouponRuleNo))
            {
                var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = _request.MallID,
                    Method = "CouponOffNotice",
                    Args = new List<string> { user.Data.Mobile, _request.VCode, _request.PICMIDEncrypt }
                })).ConfigureAwait(false);

                return new ContractModel.MQ.MQNoResultResponse() { Code = result.Code, Message = result.Message };
            }
            else
            {
                return new ContractModel.MQ.MQNoResultResponse() { Code = 0, Message = "此CouponID:" + _request.CouponID + "核销无需通知" };
            }
        }
        #endregion

        #region 复地集团
        /// <summary>
        /// 
        /// </summary>
        public static XYTGHGiftCouponSettingRepo couponSettingRepo => RepositoryContainer.Resolve<XYTGHGiftCouponSettingRepo>();

        /// <summary>
        /// 复地集团券状态同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.MQ.MQNoResultResponse> FuYuGroup_CouponUseNotify(MQCouponUseNotifyRequest request)
        {
            try
            {
                var _request = request.Data;
                var mallCard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest()
                {
                    MallID = _request.MallID,
                    UserID = _request.UserID,
                });
                if (mallCard.Code != 1)
                {
                    return new ContractModel.MQ.MQNoResultResponse() { Code = mallCard.Code, Message = mallCard.Message };
                }
                var couponInfo = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CouponByIDOrVCodeAsync(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.CouponByIDOrVCodeParam
                {
                    MallID = _request.MallID,
                    VCode = _request.VCode,
                });
                if (couponInfo.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    return new Service.ContractModel.MQ.MQNoResultResponse() { Code = couponInfo.Code.GetValue(), Message = couponInfo.Message };
                }
                var entity = await couponSettingRepo.getByMallIDAndRuleIDAsync(_request.MallID);
                //如果配置了核销通知规则 并且核销的券在规则中则通知
                if (entity != null && entity.Any(f => f.CardVoucherRuleNo == couponInfo.Data.CouponRuleNo))
                {
                    var json = new
                    {
                        OrgCode = request.Data.MallID.ToString(),
                        CouponCode = request.Data.VCode
                    }.ToJson();
                    var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                    {
                        MallID = _request.MallID,
                        Method = "UpdateCouponStateToThird",
                        Args = new List<string> { json }
                    })).ConfigureAwait(false);

                    return new ContractModel.MQ.MQNoResultResponse() { Code = result.Code, Message = result.Message };
                }
                else
                {
                    return new ContractModel.MQ.MQNoResultResponse() { Code = 0, Message = "此CouponID:" + _request.CouponID + "核销无需通知" };
                }

            }
            catch (Exception ex)
            {
                return new ContractModel.MQ.MQNoResultResponse() { Code = 500, Message = ex.Message };
            }


        }
        #endregion
    }
}
