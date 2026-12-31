using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service.ContractModel.Coupons;
using Mc.Custom.ClientApp.Service.ContractModel.MallCard;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.ClientApp.Service.ContractModel.XCWY;
using Mc.Custom.Entity.XC;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.MQBusiness.WuYue.CMember
{
    /// <summary>
    /// 吾悦-大会员同步服务
    /// </summary>
    public class WuYueCMemberService
    {

        private static MLong_CustomRepostory<UserCoupon> userCouponRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<UserCoupon>>();
        private static MLong_CustomRepostory<UserUsedCoupon> userUsedCouponRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<UserUsedCoupon>>();


        private static MLong_CustomRepostory<MarketingProductRelatedCoupon> marketingProductRelatedCouponRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<MarketingProductRelatedCoupon>>();

        /// <summary>
        /// 大会员开绑卡 同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQOpenOrBindingMallCardResponse> wuyue_OpenOrBindingMallCard(MQOpenOrBindingMallCardRequest request)
        {
            try
            {
                var mallCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = request.Data.MallID,
                    UserID = request.Data.UID
                });
                if (mallCard.Code != 1)
                {
                    return new MQOpenOrBindingMallCardResponse() { Code = mallCard.Code, Message = mallCard.Message };
                }
                var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
                {
                    MallID = request.Data.MallID,
                    UID = request.Data.UID
                });
                string nickName = null, name = null, gender = "N", wxOpenId = "";
                if (user.Code == 1 && user.Data != null)
                {
                    nickName = user.Data.NickName;
                    name = user.Data.UserName;
                    if (user.Data.Gender_New.HasValue)
                    {
                        switch (user.Data.Gender_New.Value)
                        {
                            case Mall.Enum.GenderType.Unknown:
                                gender = "N";
                                break;
                            case Mall.Enum.GenderType.Male:
                                gender = "M";
                                break;
                            case Mall.Enum.GenderType.Female:
                                gender = "F";
                                break;
                            default:
                                gender = "N";
                                break;
                        }
                    }
                }
                var getUserSNS = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserSNSInfoAsync(new ClientUser.Service.ContractModel.GetUserSNSInfoRequest()
                {
                    MallID = request.Data.MallID,
                    UserID = request.Data.UID,
                    SNSType = Mall.Enum.SNSType.WeiXin
                });
                if (getUserSNS.Code == 1 && getUserSNS.Data != null)
                {
                    wxOpenId = getUserSNS.Data.WxMiniOpenID;
                }
                string refID = mallCard.Data.RefID.IsNullOrWhiteSpace() ? mallCard.Data.CardNo : mallCard.Data.RefID;
                var param = new
                {
                    businessMemberId = refID,
                    channelCode = mallCard.Data.DataSource.HasValue ? mallCard.Data.DataSource.GetValue() : 0,
                    channelName = mallCard.Data.DataSource.HasValue ? mallCard.Data.DataSource.GetDesc() : "",
                    wxOpenId = wxOpenId.ToNoNullTrim(),
                    mobile = mallCard.Data.Mobile,
                    registerTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    nickName = nickName,
                    name = name,
                    gender = gender
                }.ToJson();
                var result = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.Data.MallID,
                    Method = "RegisterCMember",
                    Args = new List<string>()
                    {
                      param
                    }
                })).ConfigureAwait(false);
                return new MQOpenOrBindingMallCardResponse() { Code = result.Code, Message = result.Message };

            }
            catch (Exception ex)
            {
                return new MQOpenOrBindingMallCardResponse() { Code = 0, Message = ex.Message };
            }
        }

        /// <summary>
        /// 大会员用户注销 同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> wuyue_UserLoginOff(MQUserLoginOffRequest request)
        {
            try
            {
                string refID = request.Data.MallCardRefID.IsNullOrWhiteSpace() ? request.Data.MallCardNo : request.Data.MallCardRefID;
                var result = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.Data.MallID,
                    Method = "ModifyCMemberStatus",
                    Args = new List<string>()
                    {
                        refID,
                        "ZX"
                    }
                })).ConfigureAwait(false);
                return new MQNoResultResponse() { Code = result.Code, Message = result.Message };
            }
            catch (Exception ex)
            {
                return new MQNoResultResponse() { Code = 500, Message = ex.Message };
            }
        }

        /// <summary>
        /// 大会员会员状态变更 同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MQNoResultResponse> wuyue_MallCardChangeStatus(MQMallCardChangeStatusRequest request)
        {
            try
            {
                string type = "";
                if (request.Data.UpdateStatus == Mall.Enum.Status.Freezed)
                {
                    type = "DJ";
                }
                if (request.Data.UpdateStatus == Mall.Enum.Status.Normal)
                {
                    type = "JD";
                }
                string refID = request.Data.RefID.IsNullOrWhiteSpace() ? request.Data.CardNo : request.Data.RefID;
                var result = await Task.Factory.StartNew(() => MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.Data.MallID,
                    Method = "ModifyCMemberStatus",
                    Args = new List<string>()
                    {
                        refID,
                        type
                    }
                })).ConfigureAwait(false);
                return new MQNoResultResponse() { Code = result.Code, Message = result.Message };
            }
            catch (Exception ex)
            {
                return new MQNoResultResponse() { Code = 500, Message = ex.Message };
            }
        }

        /// <summary>
        /// 大会员券核销 同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.MQ.MQNoResultResponse> wuyue_CouponUseNotify(MQCouponUseNotifyRequest request)
        {
            try
            {
                var _request = request.Data;
                var mallCard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = _request.MallID,
                    UserID = _request.UserID,
                });
                if (mallCard.Code != 1)
                {
                    return new ContractModel.MQ.MQNoResultResponse() { Code = mallCard.Code, Message = mallCard.Message };
                }
                var coupon = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CouponByIDOrVCodeAsync(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.CouponByIDOrVCodeParam
                {
                    MallID = _request.MallID,
                    VCode = _request.VCode,
                    CouponID = _request.CouponID
                });
                if (coupon.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    return new ContractModel.MQ.MQNoResultResponse() { Code = 0, Message = coupon.Message };
                }
                double amout = 0;
                if (coupon.Data.Type == CouponCenter.Enum.CardVoucherType.DiscountCoupon)
                {
                    amout = coupon.Data.DiscountAmount ?? 0;
                }
                if (coupon.Data.Type == CouponCenter.Enum.CardVoucherType.Vouchers)
                {
                    amout = coupon.Data.ReduceMoney ?? 0;
                }
                if (coupon.Data.Type == CouponCenter.Enum.CardVoucherType.ParkingTicket)
                {
                    amout = coupon.Data.InsteadMoney;
                }
                if (coupon.Data.Type == CouponCenter.Enum.CardVoucherType.Coupon)
                {
                    amout = coupon.Data.Subsidy;
                }
                var json = new
                {
                    businessMemberId = mallCard.Data.RefID,
                    mobile = mallCard.Data.Mobile,
                    operationType = "HX",
                    couponList = new List<object>()
                    {
                        new {
                            couponId=coupon.Data.CouponRuleNo,
                            code=request.Data.VCode,
                            couponName=request.Data.Name,
                            couponTypeId=request.Data.Type.GetValue(),
                            couponType=request.Data.Type.GetDesc(),
                            couponAmount=amout,
                            couponCode=request.Data.PICMIDEncrypt
                        }
                    }
                }.ToJson();
                var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = _request.MallID,
                    Method = "CMemberCouponNotify",
                    Args = new List<string> { json }
                })).ConfigureAwait(false);

                return new ContractModel.MQ.MQNoResultResponse() { Code = result.Code, Message = result.Message };
            }
            catch (Exception ex)
            {
                return new ContractModel.MQ.MQNoResultResponse() { Code = 500, Message = ex.Message };
            }
        }


        #region 吾悦集团营销活动券同步
        /// <summary>
        /// 吾悦集团营销活动券核销 同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.MQ.MQNoResultResponse> MarketingProductRelatedCouponUseNotify(MQCouponUseNotifyRequest request)
        {
            try
            {
                var mallCard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = request.Data.MallID,
                    UserID = request.Data.UserID,
                });
                if (mallCard.Code != 1)
                {
                    mallCard.Data = new ClientUser.Service.ContractModel.MallCardCModel
                    {
                        Mobile = "",
                        CardNo = "",
                        MallID = request.Data.MallID,
                        UID = request.Data.UserID
                    };
                }
                
                var coupon = new UserCoupon
                {
                    CardNo = mallCard.Data.CardNo,
                    CouponID = request.Data.CouponID,
                    CVRID = request.Data.CVRID,
                    MallID = request.Data.MallID,
                    Mobile = mallCard.Data.Mobile,
                    Name = request.Data.Name,
                    PlatformType = 1,
                    ReceiveState = 1,
                    SendTime = request.Data.SendTime,
                    State = 1,
                    UserId = request.Data.UserID,
                    UpdateTime = DateTime.Now,
                    VCode = request.Data.VCode,
                };
                var coupon_res =  await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CouponByIDOrVCodeAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.CouponByIDOrVCodeParam { 
                    CouponID = request.Data.CouponID,
                    MallID = request.Data.MallID,
                    VCode = request.Data.VCode
                });
                if (coupon_res.Code == Coupon.API.ClientCode.APIClientCode.Success && coupon_res.Data != null)
                {
                    var coupon_data = coupon_res.Data;
                    coupon.OperatorShopID = coupon_data.OperatorShopID;
                    coupon.VCode = coupon_data.VCode;
                    coupon.CouponID = coupon_data.CouponID;
                    coupon.OperatorShopName = coupon_data.OperatorShopName;
                    coupon.OperatorTime = coupon_data.OperatorTime;
                    coupon.OperatorMallName = coupon_data.OperatorMallName;
                    coupon.OperatorMallID = coupon_data.OperatorMallID;
                    coupon.OperatorName = coupon_data.OperatorName;
                    coupon.Verification = (int)coupon_data.Verification;
                    coupon.VerificationSource = (int)coupon_data.VerificationSource;
                    coupon.Type = (int)coupon_data.Type;
                }

                // 全量数据保存
                await userUsedCouponRepository.FindOneAndUpdateAsync(e => e.MallID == coupon.MallID && e.CouponID == coupon.CouponID, new UserUsedCoupon {
                    CardNo = mallCard.Data.CardNo,
                    CouponID = coupon.CouponID,
                    CVRID = request.Data.CVRID,
                    MallID = request.Data.MallID,
                    Mobile = mallCard.Data.Mobile,
                    Name = request.Data.Name,
                    OperatorShopID = coupon.OperatorShopID,
                    OperatorShopName = coupon.OperatorShopName,
                    OperatorTime = coupon.OperatorTime,
                    PlatformType = 1,
                    ReceiveState = 1,
                    SendTime = request.Data.SendTime,
                    State = 1,
                    Type = coupon.Type,
                    UserId = request.Data.UserID,
                    UpdateTime = DateTime.Now,
                    VCode = coupon.VCode,
                    Verification = coupon.Verification,
                    VerificationSource = coupon.VerificationSource,
                    OperatorMallName = coupon.OperatorMallName,
                    OperatorMallID = coupon.OperatorMallID,
                    OperatorName = coupon.OperatorName
                }, isUpsert: true);

                // 营销产品数据
                var productCoupon = await marketingProductRelatedCouponRepository.GetAsync(e => !e.IsDel && e.RuleID == coupon.CVRID);
                if(productCoupon == null)
                {
                    return new MQNoResultResponse { Code = 0 ,Message = "无营销券"};
                }
                coupon.MarketingProductID = productCoupon.ProductID;
                coupon.RelatedCouponID = productCoupon.ID;

                // 项目主数据ID
                var mall = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest 
                { MallID = request.Data.MallID });
                coupon.MainPrjID = mall.Data?.MainID;
                if (string.IsNullOrEmpty(coupon.MainPrjID))
                {
                    return new MQNoResultResponse { Code = 0, Message = "无商场主数据编号" };
                }
                // 查询核销商户主数据ID
                if (coupon.OperatorShopID > 0)
                {
                    var shop = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest
                    {
                        MallID = request.Data.MallID,
                        ShopID = coupon.OperatorShopID,
                        IsIgoredStatus = true
                    });
                    if (shop.Data != null && !string.IsNullOrEmpty(shop.Data.MainID))
                    {
                        coupon.OperatorMainShopID = shop.Data?.MainID;
                    }
                }

                await userCouponRepository.FindOneAndUpdateAsync(e => e.MallID == coupon.MallID && !e.IsDel && e.CouponID == coupon.CouponID, coupon, isUpsert: true);
                return new ContractModel.MQ.MQNoResultResponse() { Code = 1 };
            }
            catch (Exception ex)
            {
                return new ContractModel.MQ.MQNoResultResponse() { Code = 500, Message = ex.Message };
            }
        }

        /// <summary>
        /// 吾悦集团营销活动重新关联券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.MQ.MQNoResultResponse> RefreshMarketingProductBindCoupon(RefreshMarketingProductBindCouponByRelatedCouponIDRequest request)
        {
            try
            {
                // 营销产品数据
                var productCoupon = await marketingProductRelatedCouponRepository.GetAsync(e => !e.IsDel && e.ID == request.RelatedCouponID);
                if (productCoupon == null)
                {
                    return new MQNoResultResponse { Code = 0, Message = "无营销券" };
                }
                // 项目主数据ID
                var mall = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest
                { MallID = productCoupon.MallID });
                var mainPrjID = mall.Data?.MainID;
                if (string.IsNullOrEmpty(mainPrjID))
                {
                    return new MQNoResultResponse { Code = 0, Message = "无商场主数据编号" };
                }
                var usedCoupons = await userUsedCouponRepository.GetListAsync(e=>e.MallID == mall.Data.MallID && e.CVRID == productCoupon.RuleID);
                if(usedCoupons == null || usedCoupons.Count ==0)
                {
                    return new MQNoResultResponse { Code = 0, Message = "暂无已核销的券" };
                }

                new Task(async()=> {
                    var userCoupons = new List<UserCoupon>();
                    foreach (var usedCoupon in usedCoupons)
                    {
                        var userCoupon = new UserCoupon
                        {
                            CardNo = usedCoupon.CardNo,
                            CouponID = usedCoupon.CouponID,
                            CVRID = usedCoupon.CVRID,
                            MallID = usedCoupon.MallID,
                            Mobile = usedCoupon.Mobile,
                            Name = usedCoupon.Name,
                            OperatorShopID = usedCoupon.OperatorShopID,
                            OperatorShopName = usedCoupon.OperatorShopName,
                            OperatorTime = usedCoupon.OperatorTime,
                            PlatformType = usedCoupon.PlatformType,
                            ReceiveState = usedCoupon.ReceiveState,
                            SendTime = usedCoupon.SendTime,
                            State = usedCoupon.State,
                            Type = usedCoupon.Type,
                            UserId = usedCoupon.UserId,
                            UpdateTime = DateTime.Now,
                            VCode = usedCoupon.VCode,
                            Verification = usedCoupon.Verification,
                            VerificationSource = usedCoupon.VerificationSource,
                            OperatorMallName = usedCoupon.OperatorMallName,
                            OperatorMallID = usedCoupon.OperatorMallID,
                            OperatorName = usedCoupon.OperatorName,
                            CancelDesc = usedCoupon.CancelDesc,
                            CancelOperatorName = usedCoupon.CancelOperatorName,
                            MainPrjID = mainPrjID,
                            MarketingProductID = productCoupon.ProductID,
                            RelatedCouponID = productCoupon.ID,
                            UseCancelTime = usedCoupon.UseCancelTime,
                        };
                        if (usedCoupon.OperatorShopID > 0)
                        {
                            var shop = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest
                            {
                                MallID = usedCoupon.MallID,
                                ShopID = usedCoupon.OperatorShopID,
                                IsIgoredStatus = true
                            });
                            if( shop.Data !=null && !string.IsNullOrEmpty(shop.Data.MainID))
                            {
                                userCoupon.OperatorMainShopID = shop.Data?.MainID;
                            }
                        }
                        userCoupons.Add(userCoupon);
                    }
                    if (userCoupons.Count > 0)
                    {
                        // 逻辑删除已有的
                        await userCouponRepository.UpdateManyAsync(e => e.RelatedCouponID == productCoupon.ID && !e.IsDel,
                                Builders<UserCoupon>.Update.Set(e => e.IsDel, true));
                        await userCouponRepository.InsertBatchAsync(userCoupons);
                    }
                }).Start();
                return new ContractModel.MQ.MQNoResultResponse() { Code = 1 };
            }
            catch (Exception ex)
            {
                return new ContractModel.MQ.MQNoResultResponse() { Code = 500, Message = ex.Message };
            }
        }


        public static async Task XCSyncMainShopID()
        {
            var userCouponList = await userCouponRepository.GetListAsync(e => e.OperatorShopID > 0 && string.IsNullOrEmpty(e.OperatorMainShopID));
            if(userCouponList!=null && userCouponList.Count > 0)
            {
                foreach (var shop in userCouponList)
                {
                    // 根据券查询商户主数据ID
                    var shopres = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest
                    {
                        MallID = shop.MallID,
                        ShopID =shop.OperatorShopID
                    });
                    if(shopres.Code  == 1)
                    {
                        shop.OperatorMainShopID = shopres.Data?.MainID;
                        await userCouponRepository.UpdateOneAsync(e => e.ID == shop.ID, shop);
                    }
                }
               
            }
        }

        /// <summary>
        /// 吾悦集团营销活动券撤销核销 同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.MQ.MQNoResultResponse> MarketingProductRelatedCouponCancelUseNotify(MQCouponCancelUseNotifyModel request)
        {
            try
            {
                var usedCoupon = await userUsedCouponRepository.GetAsync(e => e.MallID == request.MallID && e.CouponID == request.CouponID);
                if(usedCoupon != null)
                {
                    usedCoupon.State = 5;
                    usedCoupon.CancelDesc = request.CancelDesc;
                    usedCoupon.CancelOperatorName = request.OperatorName;
                    usedCoupon.UseCancelTime = request.UseCancelTime;
                    await userUsedCouponRepository.FindOneAndUpdateAsync(e => e.MallID == usedCoupon.MallID && e.CouponID == usedCoupon.CouponID, usedCoupon);
                }

                var coupon = await userCouponRepository.GetAsync(e => e.MallID == request.MallID && !e.IsDel && e.CouponID == request.CouponID);
                if (coupon == null)
                {
                    return new ContractModel.MQ.MQNoResultResponse() { Code = 0, Message = "券不存在" };
                }
                // 更新券核销状态
                coupon.State = 5;
                coupon.CancelDesc = request.CancelDesc;
                coupon.CancelOperatorName = request.OperatorName;
                coupon.UseCancelTime = request.UseCancelTime;
                await userCouponRepository.FindOneAndUpdateAsync(e => e.MallID == coupon.MallID && !e.IsDel && e.CouponID == coupon.CouponID, coupon);
                return new ContractModel.MQ.MQNoResultResponse() { Code = 1 };
            }
            catch (Exception ex)
            {
                return new ContractModel.MQ.MQNoResultResponse() { Code = 500, Message = ex.Message };
            }
        }
        #endregion
    }
}
