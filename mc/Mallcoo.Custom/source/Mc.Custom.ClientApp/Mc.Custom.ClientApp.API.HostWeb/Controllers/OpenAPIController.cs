using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.BI;
using Mc.Custom.ClientApp.Service.ContractModel.OpenAPI;
using Mc.Custom.ClientApp.Service.ContractModel.Shop;
using Mc.Custom.ClientApp.Service.ContractModel.ShoppingMall;
using Mc.Custom.ClientApp.Service.Point;
using Mc.Custom.ClientApp.Service.Shop;
using Mc.Custom.Entity.MallcooOpenPlatform.ContractModel;
using Mc.Custom.Entity.MallcooOpenPlatform.User;
using Mc.Custom.Enum;
using Mc.Custom.WeiXin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 开放平台接口
    /// </summary>
    public class OpenAPIController : BaseApiController
    {
        /// <summary>
        /// 根据手机号码开卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<OpenAPIOpenCardResponse> OpenCard(OpenAPIOpenCardRequest request)
        {
            var appid = "";
            var publicKey = "";
            var privateKey = "";
            #region 开放平台授权参数
            var oauthConfig = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                MallID = request.MallID,
                ConfigKey = "MiniProgram_OpenAPI_OAuth"
            });
            if (oauthConfig.Code == 0)
            {
                return new OpenAPIOpenCardResponse
                {
                    Code = 0,
                    Message = "开放平台未授权"
                };
            }
            var oauthConfigs = oauthConfig.Data.ConfigValue.Split('#');
            if (oauthConfigs.Length == 3)
            {
                appid = oauthConfigs[0];
                publicKey = oauthConfigs[1];
                privateKey = oauthConfigs[2];
            }
            #endregion
            var res = await McOpenApi.GetInstance.OpenUserMallCardByMallCardTypeIDV2<OpenAPIOpenCardResponse>(request.Mobile, null, appid, publicKey, privateKey);
            if (res.Code == 1 || res.Code == 307)
            {
                var openUrl = $"https://m-t.mallcoo.cn/a/custom/{request.MallID}/jadyc/main?from=open_m";
                res.Data.CallbackUrl = string.Format("https://m-t.mallcoo.cn/a/open/user/v2/oauth/AutoLogin?AppID={0}&PublicKey={1}&CallbackUrl={2}&TraceID={3}&Ticket={4}",
                appid, publicKey, HttpUtility.UrlEncode(openUrl), Guid.NewGuid(), res.Data.Ticket);
            }

            return res;
        }

        #region 复星
        /// <summary>
        /// 复星BI接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<BIAPIResponse> FXBI(FXBIAPIRequest request)
        {
            return await BIService.FXBIAPI(request);
        }
        #endregion

        /// <summary>
        /// BI接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<BIAPIResponse> BI(BaseBIAPIRequest request)
        {
            return await BIService.BIAPI(request);
        }

        [HttpPost]
        public async Task<ResponseModel<int>> SaveBIConfig(SaveBIConfigRequest request)
        {
            return new ResponseModel<int>()
            {
                Data= await BIService.SaveBIConfig(request)
            };
        }

        /// <summary>
        /// 查询用户的IMS营销规则参与情况
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MarketingTaskCheckResponse> MarketingTaskCheck(MarketingTaskCheckRequest request)
        {
            return await MarketingTaskService.MarketingTaskCheck(request);
        }

        public async Task<YTShoppingMallSaleDataResponse> YTShoppingMallSaleData(YTShoppingMallSaleDataRequest request)
        {
            return await ShoppingMallService.YTShoppingMallSaleData(request, Util.Config.EnvironmentType);
        }

        #region 新天地

        /// <summary>
        ///新天地大屏-登录信息查询接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.XTD.XTDBigScreenLoginResponse> XTDBigScreenInfo(Service.ContractModel.XTD.XTDBigScreenLoginRequest request)
        {
            return await XTDService.XTDBigScreenLoginQuery(request);
        }
        #endregion

        #region  运达汇
        [HttpPost]
        public async Task<GetConsumeSendCouponResponse> GetConsumeSendCoupon(GetConsumeSendCouponRequest request)
        {
            var result = new GetConsumeSendCouponResponse();
            //获取ShopID
            if (request.McShopID == 0)
            {
                request.McShopID = await ShopService.GetShopID(request.MallID, request.McShopID, request.CrmShopID, request.DevShopID);
            }
            if (request.McShopID == 0)
            {
                result.Code = 0;
                result.Message = "未找到对应的商户信息";
                return result;
            }
            var consumeRes = await Mc.Consume.Service.Client.APIClient.GetInstance.GetConsumeAsync(new Consume.Service.ContractModel.GetConsumeRequest()
            {
                SerialNumberWeak = new Consume.Service.ContractModel.SerialNumberWeak()
                {
                    MallID = request.MallID,
                    ShopID = request.McShopID,
                    Amount = request.Amount,
                    TradeTime = request.TradeTime,
                    TradeSerialNo = request.TradeSerialNo
                }
            });
            if (consumeRes.Code != 1)
            {
                result.Code = consumeRes.Code;
                result.Message = consumeRes.Message;
                return result;
            }
            if (consumeRes.Data == null || consumeRes.Data.ID == 0)
            {
                result.Code = 0;
                result.Message = "未找到此消费记录";
                return result;
            }

            var consumeSendResourceRecoredRes = await IMSSend.Client.ServiceClient.GetInstance.GetConsumeRecords(new IMS.Service.ContractModel.GetConsumeRecordsRequest()
            {
                MallId = request.MallID,
                Mobile = consumeRes.Data.Mobile,
                MemberCard = consumeRes.Data.CardNo,
                TradeID = consumeRes.Data.TradeID,
                EventBeginTime = consumeRes.Data.TradeTime,
                EventEndTime = DateTime.Now,
                //PageSize = 1000,
                //PageNum = 1,
            });
            //var consumeSendResourceRecoredRes = await BIService.BIGetConsumeSendResourceRecordRes(new BIAPIClient.ContractModel.BIGetConsumeSendResourceRecordRequest()
            //{
            //    MallId = request.MallID,
            //    TradeID = consumeRes.Data.TradeID,
            //    PageNum = 1000,
            //    //PageSize = 1,
            //});

            //var consumeSendCouponBussinessRes = await BIService.BIGetBatchOrderSendRes(new BIAPIClient.ContractModel.BIGetBatchOrderSendResRequest()
            //{
            //    mallID = request.MallID,
            //    tradeIDs = new List<string> { consumeRes.Data.TradeID }
            //});
            if (consumeSendResourceRecoredRes.Code != 1)
            {
                result.Code = consumeSendResourceRecoredRes.Code;
                result.Message = consumeSendResourceRecoredRes.Message;
                return result;
            }
            if (consumeSendResourceRecoredRes.TotalCount == 0 || consumeSendResourceRecoredRes.List.Count == 0)
            {
                result.Code = 0;
                result.Message = "未找到发放券记录";
                return result;
            }

            var businessIds = from o in consumeSendResourceRecoredRes.List
                              from p in o.Coupons
                              select p.BatchID;
            var businessCouponList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponListByBusinessIDsAsync(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponListByBusinessIDsParam()
            {
                MallID = request.MallID,
                BusinessIDList = businessIds.Distinct().ToList()
            });
            if (businessCouponList.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                result.Code = 0;
                result.Message = "未找到对应券记录";
#if DEBUG
                result.Message = $"未找到对应券记录,{string.Join(",", businessIds)}";
#endif
                return result;
            }

            //            var businessCouponList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponListByBusinessIDsAsync(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponListByBusinessIDsParam()
            //            {
            //                MallID = request.MallID,
            //                BusinessIDList = consumeSendCouponBussinessRes.result.Select(o => o.BussinessID).Distinct().ToList()
            //            });
            //            if (businessCouponList.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
            //            {
            //                result.Code = 0;
            //                result.Message = "未找到对应券记录";
            //#if DEBUG
            //                result.Message = $"未找到对应券记录,{string.Join(",", consumeSendCouponBussinessRes.result.Select(o => o.BussinessID))}";
            //#endif
            //                return result;
            //            }
            result.Data = new ConsumeSendCouponModel() { CouponInfoList = new List<ConsumeSendCouponListItem>() };

            //var couponIds = from o in businessCouponList.Data.GetCouponListByBusinessIDsDic
            //                from p in o.Value
            //                select p.CouponID;

            foreach (var sendBussiness in businessCouponList.Data.GetCouponListByBusinessIDsDic)
            {
                foreach (var coupon in sendBussiness.Value)
                {
                    var couponRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CouponByIDOrVCodeAsync(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.CouponByIDOrVCodeParam()
                    {
                        MallID = request.MallID,
                        CouponID = coupon.CouponID
                    });
                    if (couponRes.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        result.Data.CouponInfoList.Add(new ConsumeSendCouponListItem()
                        {
                            BussinessID = sendBussiness.Key,
                            CouponID = couponRes.Data.CouponID,
                            CouponName = couponRes.Data.Name,
                            CouponDesc = couponRes.Data.Desc,
                            CouponType = (int)couponRes.Data.Type,
                            CouponRuleNo = couponRes.Data.CouponRuleNo,
                            CouponSubtitle = couponRes.Data.Subtitle,
                            Deductible = couponRes.Data.Deductible ?? 0,
                            DiscountAmount = couponRes.Data.DiscountAmount ?? 0,
                            EnableTime = couponRes.Data.EnableTime,
                            ExchangeInfo = couponRes.Data.ExchangeInfo,
                            InsteadMoney = couponRes.Data.InsteadMoney,
                            InsteadTime = couponRes.Data.InsteadTime,
                            OverdueTime = couponRes.Data.OverdueTime,
                            PromotionInfo = couponRes.Data.YouHuiInfo,
                            ReduceMoney = couponRes.Data.ReduceMoney ?? 0,
                            VCode = couponRes.Data.VCode,
                            UseState = (int)couponRes.Data.UseState,
                        });
                    }
                }
            }
            return result;
        }
        #endregion


        /// <summary>
        /// 获取商户折扣信息-按会员等级
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetShopDiscountByMallCardTypeIDResponse> GetShopDiscountByMallCardTypeID(GetShopDiscountByMallCardTypeIDRequest request)
        {
            return await ShopDiscountService.GetDiscountByMalCardTypeIDAsync(request);
        }
        /// <summary>
        /// 获取商户折扣信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetShopDiscountsResponse> GetShopDiscounts(GetShopDiscountsRequest request)
        {
            return await ShopDiscountService.GetDiscountsAsync(request);
        }

        /// <summary>
        /// 消费积分数据录入 -  用户积分数据(进BI)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> UserScoreBIImportSave(UserScoreBIImportRequest request)
        {
            await UserScoreService.SaveBIImportData(request);
            return new ResponseModel() { Code = 1 };
        }

        /// <summary>
        /// 消费积分数据录入 - 查询用户积分数据(进BI)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<UserScoreGetBIImportDataResponseModel>> UserScoreGetBIImportData(UserScoreGetBIImportDataRequest request)
        {
            return await UserScoreService.GetBIImportData(request);
        }
        /// <summary>
        /// 消费积分数据录入 - 退货退积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> UserScoreReturnByBIImportData(UserScoreReturnByBIImportDataRequest request)
        {
            return await UserScoreService.ReturnByBIImportData(request);
        }
        #region 太古里
        /// <summary>
        /// 太古里定制查询券同步失败记录接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Service.ContractModel.TGL.TGLCouponNotifySyncErrorRecordResponse> TGLGetCouponNotifySyncErrorRecord(Service.ContractModel.Coupons.CouponNotifySyncErrorRecordRequest request)
        {
            return await TGLService.GetCouponNotifySyncErrorRecord(request);
        }

        /// <summary>
        /// 太古里定制券同步完成接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Service.ContractModel.ResponseModel> TGLCouponNotifySyncCompleteMany(Service.ContractModel.TGL.TGLCouponNotifySyncCompleteManyRequest request)
        {
            return await TGLService.CouponNotifySyncCompleteMany(request);
        }

        #endregion

        #region 积分抵现

        /// <summary>
        /// 积分抵现 - 检查
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.Point.PointDeductionCheckResponse> PointDeductionCheck(Service.ContractModel.Point.PointDeductionCheckRequest request)
        {
            return await PointDeductionService.CheckOpenAPI(request);
        }

        /// <summary>
        /// 积分抵现
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.Point.PointDeductionUseResponse> PointDeductionUse(Service.ContractModel.Point.PointDeductionUseRequest request)
        {
            return await PointDeductionService.UseOpenAPI(request);
        }

        /// <summary>
        /// 积分抵现 - 退回
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.Point.PointDeductionReturnResponse> PointDeductionReturn(Service.ContractModel.Point.PointDeductionReturnRequest request)
        {
            return await PointDeductionService.ReturnOpenAPI(request);
        }
        #endregion
    }
}
