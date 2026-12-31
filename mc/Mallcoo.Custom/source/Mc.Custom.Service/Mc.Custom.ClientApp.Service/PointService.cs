using Mc.ClientUser.Service.ContractModel;
using Mc.Consume.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository;
using Mc.Custom.ClientApp.Repository.OpenPlatform_Ext;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.CloudTicket;
using Mc.Custom.ClientApp.Service.ContractModel.CustomConsumeBonus;
using Mc.Custom.ClientApp.Service.ContractModel.GAGModel;
using Mc.Custom.ClientApp.Service.ContractModel.HDModel;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using Mc.Custom.ClientApp.Service.ContractModel.Point;
using Mc.Custom.ClientApp.Service.ContractModel.ShareScanCodeBonus;
using Mc.Custom.ClientApp.Service.ContractModel.Sm;
using Mc.Custom.ClientApp.Service.ContractModel.XC;
using Mc.Custom.ClientApp.Service.TaikooLi;
using Mc.Custom.Entity;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class PointService
    {
        public static TradeRecordRepo tradeRecordRepo => RepositoryContainer.Resolve<TradeRecordRepo>();
        private ThirdPartyShopCodeRepo thirdPartyShopCodeRepo => RepositoryContainer.Resolve<ThirdPartyShopCodeRepo>();

        private Lazy<QTTaikooliService> QTTaikooliService => new Lazy<QTTaikooliService>();

        #region 18.07.3之前
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<Mc.MVip.Contract.Model.GetBonusListModel>> GetList(GetBonusListRequest request, int type = 1)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<Mc.MVip.Contract.Model.GetBonusListModel>();

            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.QueryBonusList(new MVip.Contract.Param.GetBonusListParam
            {
                BonusListType = "0",
                StartTime = request.Date,
                EndTime = request.Date,
                MallID = request.MallID,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize,
                Query = request.Mobile,
                QueryType = MVip.Code.Enum.QueryType.Mobile
            })).ConfigureAwait(false);

            res.Data = result.Data;
            res.Code = result.Code;
            res.Message = result.Message;
            return res;
        }

        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<double>> QueryBonus(QueryTotalBonusRequest request)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<double>();
            //查询猫酷会员
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

            if (mallCardRes.Code != (int)CodeEnum.Success)
            {
                res.Code = mallCardRes.Code;
                res.Message = mallCardRes.Message;
                return res;
            }

            var result = await Task.Factory.StartNew(() =>
            MallCardOutSideHelper.QueryUserBonus(new MVip.Contract.Param.QueryMemberParam { MallID = request.MallID, Query = mallCardRes.Data.RefID, QueryType = MVip.Code.Enum.QueryType.CardNo })).ConfigureAwait(false);
            if (result.Code != 1)
            {
                res.Code = 0;
                res.Message = result.Message;
                return res;
            }

            res.Data = result.Data;
            return res;
        }

        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> QueryTodayBonus(CommonRequest request)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>();
            //查询猫酷会员
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

            if (mallCardRes.Code != (int)CodeEnum.Success)
            {
                res.Code = mallCardRes.Code;
                res.Message = mallCardRes.Message;
                return res;
            }

            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam { MallID = request.MallID, Args = new List<string> { mallCardRes.Data.Mobile, string.IsNullOrWhiteSpace(mallCardRes.Data.RefID) ? mallCardRes.Data.CardNo : mallCardRes.Data.RefID }, Method = "GetDayBonus" })).ConfigureAwait(false);
            if (result.Code != 1)
            {
                res.Code = 0;
                res.Message = result.Message;
                return res;
            }

            res.Data = result.Data;
            return res;
        }

        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<MVip.Contract.Model.QueryCleanupBonusModel>> QueryCleanupBonus(CommonRequest request)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<MVip.Contract.Model.QueryCleanupBonusModel>();
            //查询猫酷会员
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

            if (mallCardRes.Code != (int)CodeEnum.Success)
            {
                res.Code = mallCardRes.Code;
                res.Message = mallCardRes.Message;
                return res;
            }

            var result = await Task.Factory.StartNew(() =>
            MallCardOutSideHelper.QueryCleanupBonus(new MVip.Contract.Param.QueryCleanupBonusParam { MallID = request.MallID, QueryMode = new MVip.Contract.Param.QueryMode { CardNo = mallCardRes.Data.RefID, DisplayCardNo = mallCardRes.Data.CardNo, Mobile = mallCardRes.Data.Mobile } })).ConfigureAwait(false);
            if (result.Code != 1)
            {
                res.Code = 0;
                res.Message = result.Message;
                return res;
            }

            res.Data = result.Data;
            return res;
        }


        #endregion

        #region 扫码定制


        #endregion

        #region 新城消费列表
        public async Task<GetConsumeListResponse> QueryConsumeList(GetConsumeListRequest request)
        {
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.UserID
            });

            if (cardRes.Code != 1)
            {
                return new GetConsumeListResponse
                {
                    Code = cardRes.Code,
                    Message = cardRes.Message
                };
            }

            GetConsumeListRequest getConsumeList = new GetConsumeListRequest()
            {
                MallID = request.MallID,
                UserID = request.UserID,
                ConsumeEndTime = request.ConsumeEndTime,
                ConsumeStartTime = request.ConsumeStartTime,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize
            };
            var consumeListResponse = await Consume.Service.Client.APIClient.GetInstance.GetConsumeListAsync(getConsumeList);
            if (consumeListResponse.Code != 1)
            {
                return new GetConsumeListResponse() { Code = consumeListResponse.Code, Message = consumeListResponse.Message };
            }
            return new GetConsumeListResponse() { Code = 1, Data = consumeListResponse.Data, Message = consumeListResponse.Message };
        }

        public async Task<ConsumeDetailsModel> QueryConsumeDetails(ConsumeDetailsRequest request)
        {
            try
            {

                var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
                {
                    MallID = request.MallID,
                    UserID = request.UID
                });

                if (cardRes.Code != 1)
                {
                    return new ConsumeDetailsModel
                    {
                        Code = cardRes.Code,
                        Message = cardRes.Message
                    };
                }
                GetConsumeByTradeIDRequest getConsumeRequest = new GetConsumeByTradeIDRequest()
                {
                    TradeID = request.TradeID,
                    MallID = request.MallID
                };
                var consumeResponse = await Consume.Service.Client.APIClient.GetInstance.GetConsumeByTradeIDAsync(getConsumeRequest);
                if (consumeResponse.Code != 1)
                {
                    return new ConsumeDetailsModel
                    {
                        Code = consumeResponse.Code,
                        Message = consumeResponse.Message
                    };
                }
                var paytype = consumeResponse.Data.ConsumePayList?.FirstOrDefault();
                ConsumeDetailsEntity consumeDetails = new ConsumeDetailsEntity()
                {
                    Amount = consumeResponse.Data.Amount,
                    Bonus = consumeResponse.Data.Bonus,
                    CardNo = consumeResponse.Data.CardNo,
                    CreateTime = consumeResponse.Data.CreateTime,
                    DeviceID = consumeResponse.Data.DeviceID,
                    ID = consumeResponse.Data.ID,
                    MallID = consumeResponse.Data.MallID,
                    Mobile = consumeResponse.Data.Mobile,
                    Other = consumeResponse.Data.Other,
                    PromotionAmount = consumeResponse.Data.PromotionAmount,
                    ShopCode = consumeResponse.Data.ShopCode,
                    ShopID = consumeResponse.Data.ShopID,
                    ShopName = consumeResponse.Data.ShopName,
                    TotalAmount = consumeResponse.Data.TotalAmount,
                    TradeID = consumeResponse.Data.TradeID,
                    TradeNO = consumeResponse.Data.TradeNO,
                    TradeSerialNo = consumeResponse.Data.TradeSerialNo,
                    TradeTime = consumeResponse.Data.TradeTime,
                    UserID = consumeResponse.Data.UserID,
                    Pay = paytype?.PayType.GetDesc(),
                    ConsumeSkuList = new List<ConsumeSkuEntity>()
                };
                if (consumeResponse.Data.ConsumeSkuList != null && consumeResponse.Data.ConsumeSkuList.Any())
                {
                    consumeDetails.ConsumeSkuList.AddRange(consumeResponse.Data.ConsumeSkuList.Select(f => new ConsumeSkuEntity()
                    {
                        DealWithAmount = f.DealWithAmount,
                        DiscountsAmount = f.DiscountsAmount,
                        Remark = f.Remark,
                        ShopName = f.ShopName,
                        ShopNumber = f.ShopNumber,
                        ShopTotalPrice = f.ShopTotalPrice,
                        ShopType = f.ShopType,
                        ShopUnitCost = f.ShopUnitCost,
                        SkuNumber = f.SkuNumber
                    }));
                }
                return new ConsumeDetailsModel
                {
                    Code = 1,
                    Data = consumeDetails,
                    Message = consumeResponse.Message
                };

            }
            catch (Exception ex)
            {
                return new ConsumeDetailsModel
                {
                    Code = 0,
                    Message = ex.Message
                };
            }
        }

        #endregion

        #region 扫码定制

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cardInfo"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<PointResponseModel>> ShareConsumeBonus(PointRequest request, MallCardCModel cardInfo)
        {
            var response = new ContractModel.ResponseModel<PointResponseModel>();
            try
            {
                var mallExtention = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest()
                {
                    MallID = request.MallID,
                    ConfigKey = "ShareScanCodeBonusConfig"
                });
                if (mallExtention.Code != 1 || mallExtention.Data == null)
                {
                    return new ContractModel.ResponseModel<PointResponseModel>() { Code = 0, Message = "扫码积分未配置" };
                }
                var shareScanCode = mallExtention.Data.ConfigValue.ToJsonObject<ShareScanCodeBonusConfig>();
                if (!shareScanCode.Enable)
                {
                    return new ContractModel.ResponseModel<PointResponseModel>() { Code = 0, Message = "扫码积分未启用" };
                }
                var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = shareScanCode.Method,
                    Args = new List<string> { request.FN }
                })).ConfigureAwait(false);
                if (result.Code == -1)
                {
                    // 接口超时
                    response.Code = 0;
                    response.Message = result.Message;
                    return response;
                }
                if (result.Code != 1)
                {
                    // 失败
                    response.Code = -2;
                    response.Message = result.Message;
                    return response;
                }
                var tradeInfoEntity = result.Data.ToJsonObject<ConsumeTradeInfoEntity>();
                if (tradeInfoEntity != null)
                {
                    // 交易时间
                    var tradeTime = tradeInfoEntity.tradeTime.StrToDateTime("yyyy-MM-dd HH:mm:ss");
                    // 查询扫码积分有效期
                    var consumeConfig = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeConfigAsync(new GetConsumeConfigRequest()
                    {
                        MallID = request.MallID
                    });
                    if (consumeConfig.Code == 1)
                    {
                        //判断是否在有效期内
                        var day = consumeConfig.Data.ConsumeDay;
                        if (tradeTime.AddDays(day) < DateTime.Now)
                        {
                            response.Code = 0;
                            response.Message = "该小票已超过可积分时间了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                            return response;
                        }
                    }

                    var param = new ConsumeRequest
                    {
                        Amount = tradeInfoEntity.amount,
                        TotalAmount = tradeInfoEntity.totalAmount,
                        MallID = request.MallID,
                        OpreateUserID = cardInfo.UID,
                        UserID = cardInfo.UID,
                        TradeTime = tradeTime,
                        TradeSerialNo = tradeInfoEntity.tradeSerialNo,
                        DeviceID = tradeInfoEntity.deviceID,
                        Channel = 4,
                        BonusChannel = ClientUser.Enum.ConsBonusOrigin.BigPos
                    };
                    if (shareScanCode.ShopCode)
                    {
                        param.ShopCode = tradeInfoEntity.shopCode;
                    }
                    else
                    {
                        if (shareScanCode.DevShopID)
                        {
                            var shopID = await thirdPartyShopCodeRepo.GetShopIDByThirdPartyCode(request.MallID, tradeInfoEntity.shopCode);
                            if (shopID > 0)
                            {
                                param.ShopID = shopID;
                            }
                        }
                    }

                    // 扫码积分（走用户中心）
                    var bonusRel = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(param);
                    if (bonusRel.Code == 1)
                    {
                        response.Data = new PointResponseModel
                        {
                            Bonus = bonusRel.Data.Bonus,
                            CurrentBonus = bonusRel.Data.CurBonus
                        };
                    }
                    else if (bonusRel.Code == 3 || bonusRel.Code == 8)
                    {
                        response.Code = -1;
                        response.Message = "该小票已经被扫过了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                    }
                    else if (bonusRel.Code == 7)
                    {
                        response.Code = 0;
                        response.Message = bonusRel.Message;
                    }
                    else
                    {
                        response.Code = 0;
                        response.Message = bonusRel.Message;
                    }
                }
                else
                {
                    response.Code = 0;
                    response.Message = "扫码积分失败，如有疑问请拨打客服电话，或移步客服台进行咨询";
                }
            }
            catch (Exception)
            {
                response.Code = 0;
                response.Message = "很抱歉，服务器开小差了，请稍后再试";
            }
            // 查询回调地址
            var configRes = await MallExtentionConfigService.GetMallExtentionConfigList(new MallExtentionConfigRequest
            {
                MallID = request.MallID
            });
            if (configRes.Code == 1)
            {
                var callback = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Success_Callback")?.ConfigValue ?? "";
                var errMsg = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Fail_Message")?.ConfigValue ?? response.Message;
                if (response.Code != 1)
                {
                    response.Message = errMsg;
                }
                else
                {
                    response.Data.CallBack = callback;
                }
            }

            return response;
        }

        /// <summary>
        /// 北京互帮 
        /// 奥克斯 运达汇 万摩 使用
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cardInfo"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<PointResponseModel>> huBangConsumeBonus(PointRequest request, MallCardCModel cardInfo)
        {
            var response = new ContractModel.ResponseModel<PointResponseModel>();
            try
            {
                var consumeTradeInfo = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "getConsumeTradeInfo",
                    Args = new List<string> { request.FN }
                })).ConfigureAwait(false);
                if (consumeTradeInfo.Code == -1)
                {
                    // 接口超时
                    response.Code = 0;
                    response.Message = consumeTradeInfo.Message;
                    return response;
                }
                if (consumeTradeInfo.Code != 1)
                {
                    // 失败
                    response.Code = -2;
                    response.Message = consumeTradeInfo.Message;
                    return response;
                }
                var tradeInfoEntity = consumeTradeInfo.Data.ToJsonObject<ConsumeTradeInfoEntity>();
                if (tradeInfoEntity.totalAmount < tradeInfoEntity.amount)
                {
                    tradeInfoEntity.totalAmount = tradeInfoEntity.amount;
                }
                if (tradeInfoEntity != null)
                {
                    // 交易时间
                    var tradeTime = tradeInfoEntity.tradeTime.StrToDateTime("yyyy-MM-dd HH:mm:ss");
                    // 查询扫码积分有效期
                    var consumeConfig = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeConfigAsync(new GetConsumeConfigRequest()
                    {
                        MallID = request.MallID
                    });
                    if (consumeConfig.Code == 1)
                    {
                        //判断是否在有效期内
                        var day = consumeConfig.Data.ConsumeDay;
                        if (tradeTime.AddDays(day) < DateTime.Now)
                        {
                            response.Code = 0;
                            response.Message = "该小票已超过可积分时间了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                            return response;
                        }
                    }

                    var param = new ConsumeRequest
                    {
                        Amount = tradeInfoEntity.amount,
                        TotalAmount = tradeInfoEntity.totalAmount,
                        MallID = request.MallID,
                        OpreateUserID = cardInfo.UID,
                        UserID = cardInfo.UID,
                        TradeTime = tradeTime,
                        TradeSerialNo = tradeInfoEntity.tradeSerialNo,
                        DeviceID = tradeInfoEntity.deviceID,
                        Channel = 4,
                        BonusChannel = ClientUser.Enum.ConsBonusOrigin.BigPos,
                        BusinessSourceData = "aux定制扫码积分",
                        ShopID = tradeInfoEntity.shopCode.ToLong()
                    };
                    // 扫码积分（走用户中心）
                    var bonusRel = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(param);
                    if (bonusRel.Code == 1)
                    {
                        response.Data = new PointResponseModel
                        {
                            Bonus = bonusRel.Data.Bonus,
                            CurrentBonus = bonusRel.Data.CurBonus
                        };
                    }
                    else if (bonusRel.Code == 3 || bonusRel.Code == 8)
                    {
                        response.Code = -1;
                        response.Message = "该小票已经被扫过了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                    }
                    else if (bonusRel.Code == 7)
                    {
                        response.Code = 0;
                        response.Message = bonusRel.Message;
                    }
                    else
                    {
                        response.Code = 0;
                        response.Message = bonusRel.Message;
                    }
                }
                else
                {
                    response.Code = 0;
                    response.Message = "扫码积分失败，如有疑问请拨打客服电话，或移步客服台进行咨询";
                }
            }
            catch (Exception)
            {
                response.Code = 0;
                response.Message = "很抱歉，服务器开小差了，请稍后再试";
            }
            // 查询回调地址
            var configRes = await MallExtentionConfigService.GetMallExtentionConfigList(new MallExtentionConfigRequest
            {
                MallID = request.MallID
            });
            if (configRes.Code == 1)
            {
                var callback = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Success_Callback")?.ConfigValue ?? "";
                var errMsg = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Fail_Message")?.ConfigValue ?? response.Message;
                if (response.Code != 1)
                {
                    response.Message = errMsg;
                }
                else
                {
                    response.Data.CallBack = callback;
                }
            }

            return response;
        }

        /// <summary>
        /// 博荟使用
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cardInfo"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<PointResponseModel>> HDTradeConsumeBonus(PointRequest request, MallCardCModel cardInfo)
        {
            var response = new ContractModel.ResponseModel<PointResponseModel>();
            try
            {
                var consumeTradeInfo = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "getConsumeTradeInfo",
                    Args = new List<string> { request.FN }
                })).ConfigureAwait(false);
                if (consumeTradeInfo.Code == -1)
                {
                    // 接口超时
                    response.Code = 0;
                    response.Message = consumeTradeInfo.Message;
                    return response;
                }
                if (consumeTradeInfo.Code != 1)
                {
                    // 失败
                    response.Code = -2;
                    response.Message = consumeTradeInfo.Message;
                    return response;
                }
                var tradeInfoEntity = consumeTradeInfo.Data.ToJsonObject<ConsumeTradeInfoEntity>();
                if (tradeInfoEntity.totalAmount < tradeInfoEntity.amount)
                {
                    tradeInfoEntity.totalAmount = tradeInfoEntity.amount;
                }
                if (tradeInfoEntity != null)
                {
                    // 交易时间
                    var tradeTime = tradeInfoEntity.tradeTime.StrToDateTime("yyyy-MM-dd HH:mm:ss");
                    // 查询扫码积分有效期
                    var consumeConfig = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeConfigAsync(new GetConsumeConfigRequest()
                    {
                        MallID = request.MallID
                    });
                    if (consumeConfig.Code == 1)
                    {
                        //判断是否在有效期内
                        var day = consumeConfig.Data.ConsumeDay;
                        if (tradeTime.AddDays(day) < DateTime.Now)
                        {
                            response.Code = 0;
                            response.Message = "该小票已超过可积分时间了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                            return response;
                        }
                    }

                    var param = new ConsumeRequest
                    {
                        Amount = tradeInfoEntity.amount,
                        TotalAmount = tradeInfoEntity.totalAmount,
                        MallID = request.MallID,
                        OpreateUserID = cardInfo.UID,
                        UserID = cardInfo.UID,
                        TradeTime = tradeTime,
                        TradeSerialNo = tradeInfoEntity.tradeSerialNo,
                        DeviceID = tradeInfoEntity.deviceID,
                        Channel = 4,
                        BonusChannel = ClientUser.Enum.ConsBonusOrigin.BigPos,
                        ShopCode = tradeInfoEntity.shopCode
                    };
                    // 扫码积分（走用户中心）
                    var bonusRel = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(param);
                    if (bonusRel.Code == 1)
                    {
                        response.Data = new PointResponseModel
                        {
                            Bonus = bonusRel.Data.Bonus,
                            CurrentBonus = bonusRel.Data.CurBonus
                        };
                    }
                    else if (bonusRel.Code == 3 || bonusRel.Code == 8)
                    {
                        response.Code = -1;
                        response.Message = "该小票已经被扫过了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                    }
                    else if (bonusRel.Code == 7)
                    {
                        response.Code = 0;
                        response.Message = bonusRel.Message;
                    }
                    else
                    {
                        response.Code = 0;
                        response.Message = bonusRel.Message;
                    }
                }
                else
                {
                    response.Code = 0;
                    response.Message = "扫码积分失败，如有疑问请拨打客服电话，或移步客服台进行咨询";
                }
            }
            catch (Exception)
            {
                response.Code = 0;
                response.Message = "很抱歉，服务器开小差了，请稍后再试";
            }
            // 查询回调地址
            var configRes = await MallExtentionConfigService.GetMallExtentionConfigList(new MallExtentionConfigRequest
            {
                MallID = request.MallID
            });
            if (configRes.Code == 1)
            {
                var callback = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Success_Callback")?.ConfigValue ?? "";
                var errMsg = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Fail_Message")?.ConfigValue ?? response.Message;
                if (response.Code != 1)
                {
                    response.Message = errMsg;
                }
                else
                {
                    response.Data.CallBack = callback;
                }
            }

            return response;
        }

        /// <summary>
        /// 昆明顺城昂捷扫码积分定制
        /// </summary>
        /// <param name="request"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<PointResponseModel>> AngJiePosBonus(PointRequest request, MallCardCModel data)
        {
            string privateKey = string.Empty;
            string publicKey = string.Empty;
            string sign16, shopID64, posID, money, useTime64, useTime, seralNum, shopCode, remark = string.Empty, devShopID = string.Empty, payTypeString = string.Empty, param;
            long shopID = 0;
            var result = new ContractModel.ResponseModel<PointResponseModel>();
            //新版解析
            request.UID = data.UID;
            string[] datas = request.FN.Split('|');
            sign16 = datas[0];
            publicKey = datas[1];
            shopID64 = datas[2];
            posID = datas[3];
            money = datas[4];
            useTime64 = datas[5];
            seralNum = datas[6];
            shopCode = datas[7];
            remark = datas[8];
            devShopID = datas[9];
            //shopID=0时排除
            if (shopID64 == "0")
            {
                shopID = 0;
            }
            else
            {
                shopID = DesUtil.Str64ToLong10(shopID64);
            }
            useTime = DesUtil.Str64ToLong10(useTime64).ToString();

            //支付方式可选
            switch (datas.Length)
            {
                case 10:
                    param = string.Format("?z={0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}", publicKey, shopID, posID, money, useTime, seralNum, shopCode, remark, devShopID);
                    break;
                case 11:
                    payTypeString = datas[10];
                    param = string.Format("?z={0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}|{9}", publicKey, shopID, posID, money, useTime, seralNum, shopCode, remark, devShopID, payTypeString);
                    break;
                default:
                    result.Code = (int)Mc.Mall.Code.CodeEnum.ParamsError;
                    result.Message = "参数不正确";
                    return result;
            }


            if (shopID <= 0 && string.IsNullOrEmpty(shopCode) && string.IsNullOrEmpty(devShopID))
            {
                result.Code = (int)Mc.Mall.Code.CodeEnum.ParamsError;
                result.Message = "参数不正确";
                return result;
            }
            //获取商场扩展配置-开放平台密钥
            var configResult = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = request.MallID,
                ConfigKey = "KMSC_AngJie_QRCode_Key"
            });
            if (configResult.Code == 1)
            {
                var configValue = configResult.Data.ConfigValue;
                try
                {
                    var keys = JsonConvert.DeserializeObject<Dictionary<string, string>>(configValue);

                    if (keys.ContainsKey(publicKey))
                    {
                        privateKey = keys[publicKey];
                    }
                    else
                    {
                        result.Code = -1;
                        result.Message = "商场未配置此项扫码积分";
                        return result;
                    }
                }
                catch (Exception)
                {
                    result.Code = -1;
                    result.Message = "商场扫码积分配置错误";
                    return result;
                }
            }
            else
            {
                result.Code = -1;
                result.Message = "商场未配置扫码积分";
                return result;
            }
            //加密Key
            string key = string.Empty;
            //判断POSID是否为空，并生成加密后的Key
            if (string.IsNullOrWhiteSpace(posID))
            {
                //POSID为空，对私钥进行32位大写的MD5加密
                key = DesUtil.MD5EncryptTo32(privateKey);
            }
            else
            {
                //POSID不为空，对私钥进行16位大写的MD5加密，对POSID进行16位大写的MD5加密
                key = DesUtil.MD5EncryptTo16(privateKey) + DesUtil.MD5EncryptTo16(posID);
            }

            string sign = DesUtil.Des64Encrypt(param, key.Substring(0, 8));
            string _sign16 = DesUtil.MD5EncryptTo16(sign);
            if (sign16 != _sign16)
            {
                //签名验证失败 
                result.Code = 0;
                result.Message = "签名验证失败";
                return result;
            }

            //转换参数
            double amount = Convert.ToDouble(money);
            DateTime tradeTime = DateTime.ParseExact(useTime, "yyyyMMddHHmmss", System.Globalization.CultureInfo.InvariantCulture);
            var consumeConfig = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeConfigAsync(new GetConsumeConfigRequest()
            {
                MallID = request.MallID
            });
            if (consumeConfig.Code == 1)
            {
                //判断是否在有效期内
                var day = consumeConfig.Data.ConsumeDay;
                if (tradeTime.AddDays(day) < DateTime.Now)
                {
                    result.Code = 0;
                    result.Message = "已过期";
                    return result;
                }
            }
            //调用用户中心扫码积分
            var consumeRequest = new Consume.Service.ContractModel.ConsumeRequest()
            {
                MallID = request.MallID,
                UserID = request.UID,
                Amount = amount,
                Desc = remark,
                TradeSerialNo = seralNum,
                TradeTime = tradeTime,
                //扫码积分固定值
                BonusChannel = ClientUser.Enum.ConsBonusOrigin.BigPos,
                Channel = 4,
                IsComplate = true,
                OpreateUserID = request.UID,
            };

            if (shopID == 0 && !string.IsNullOrEmpty(shopCode))
            {
                shopID = await thirdPartyShopCodeRepo.GetShopIDByThirdPartyCode(request.MallID, shopCode);
                if (shopID == 0)
                {
                    result.Code = 4;
                    result.Message = "找不到商户外部ID配置";
                    return result;
                }
            }
            else
            {
                consumeRequest.ShopCode = shopCode;
            }

            if (!string.IsNullOrEmpty(posID))
            {
                consumeRequest.DeviceID = posID;
            }
            Mc.ClientUser.Enum.PayType payType;
            if (!System.Enum.TryParse(payTypeString, out payType))
            {
                payType = ClientUser.Enum.PayType.Other;
                consumeRequest.PayType = payType;
            }

            var shopResult = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest()
            {
                MallID = request.MallID,
                ShopID = shopID,
                ShopCode = shopCode
            });
            if (shopResult.Code != 1)
            {
                result.Code = 0;
                result.Message = shopResult.Message;
                return result;
            }

            if (shopID > 0)
            {
                consumeRequest.ShopID = shopID;
            }

            // 扫码积分（走用户中心）
            var bonusRel = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(consumeRequest);
            if (bonusRel.Code == 1)
            {
                result.Data = new PointResponseModel
                {
                    Bonus = bonusRel.Data.Bonus,
                    CurrentBonus = bonusRel.Data.CurBonus
                };
            }
            else if (bonusRel.Code == 3 || bonusRel.Code == 8)
            {
                result.Code = -1;
                result.Message = "该小票已经被扫过了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
            }
            else if (bonusRel.Code == 7)
            {
                result.Code = 0;
                result.Message = bonusRel.Message;
            }
            else
            {
                result.Code = 0;
                result.Message = bonusRel.Message;
            }

            // 查询回调地址
            var configRes = await MallExtentionConfigService.GetMallExtentionConfigList(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                MallID = request.MallID
            });
            if (configRes.Code == 1)
            {
                var callback = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Success_Callback")?.ConfigValue ?? "";
                var errMsg = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Fail_Message")?.ConfigValue ?? "";
                if (result.Code != 1)
                {
                    result.Message = errMsg;
                }
                else
                {
                    result.Data.CallBack = callback;
                }
            }

            return result;
        }

        /// <summary>
        /// 新城扫码定制
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        public async Task<QueryTradeResponse> QueryTrade(QueryTradeRequest request, long uID)
        {
            var billType = request.BillType.ToLower();
            //区分前滩太古里
            if (billType == "hdqt")
            {
                //特殊开头特征码
                if (request.TradeNo.StartsWith("1111M"))
                {
                    return await QTTaikooLiQueryTrade(request, uID);
                }
                request.BillType = "hd";
            }
            if (request.BillType == "gd")
            {
                // 高德维斯 花果园
                return await McPOSBonusRedeem(request, uID);
            }
            var response = new QueryTradeResponse();
            // 校验
            var existTrade = await tradeRecordRepo.GetAsync(e => e.MallID == request.MallID && e.TradeNo == request.TradeNo
                && e.Status != Enum.XC.TradeRecordStatus.Fail && e.Status != Enum.XC.TradeRecordStatus.Timeout);
            if (existTrade != null)
            {
                if (existTrade.Status == Enum.XC.TradeRecordStatus.Doing && existTrade.UID == uID)
                {
                    response.Code = -1;
                    response.Message = "积分中，我们将在3个工作日内帮您完成积分";
                    return response;
                }
                else if (existTrade.Status == Enum.XC.TradeRecordStatus.Doing && existTrade.UID != uID)
                {
                    response.Code = -1;
                    response.Message = "该小票已被他人扫过";
                    return response;
                }
                response.Code = -1;
                response.Message = "该小票已经被扫过了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                return response;
            }

            // 会员信息
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = uID
            });
            if (cardRes.Code != 1)
            {
                response.Code = 0;
                response.Message = cardRes.Message;
                return response;
            }

            TradeRecord tradeRecord = null;
            var IfGAGInterFaceNew = false;//是否使用新接口
            var tradeimgurl = "";
            string InterFaceName = "GetGAGMemberTrade";
            // 会员信息数据
            try
            {
                var mallExtentionConfig = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest { MallID = request.MallID, ConfigKey = "GAGInterFaceNew_XC" });
                if (mallExtentionConfig.Code == 1 && mallExtentionConfig.Data != null)
                {
                    var xcmallid = mallExtentionConfig.Data.ConfigValue.Split(',').ToList();
                    IfGAGInterFaceNew = xcmallid.Any(f => f == request.MallID.ToString());
                    if (IfGAGInterFaceNew)
                    {
                        InterFaceName = "GetGAGMemberTradeSku";
                    }
                }

                var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = (request.BillType.ToLower() == "hd" ? "GetHDMemberTrade" : InterFaceName),
                    Args = new List<string> { request.TradeNo }
                })).ConfigureAwait(false);
                if (result.Code == -1)
                {
                    // 失败
                    response.Code = -2;
                    response.Message = "获取消费信息超时，请稍后扫码重试";
                    return response;
                }
                if (result.Code != 1)
                {
                    // 失败
                    response.Code = -2;
                    response.Message = "二维码有误，请到服务台进行人工积分";
                    return response;
                }

                if (request.BillType.ToLower() == "hd")
                {
                    IfGAGInterFaceNew = true;
                    var resObj = JsonConvert.DeserializeObject<HDTradeEntity>(result.Data);
                    if (resObj.retCode == -1 || resObj.retCode == -2 || resObj.retCode == -3 || resObj.retCode == -4 || resObj.retCode == -2001 || resObj.retCode == -3001)
                    {
                        // 失败
                        response.Code = -2;
                        response.Message = "二维码有误，请到服务台进行人工积分";
                        response.ExceptTraceCode = "HD" + resObj.retCode;
                        return response;
                    }
                    else if (resObj.retCode == 3001)
                    {
                        // 失败
                        response.Code = -2;
                        response.Message = "获取消费信息超时，请稍后扫码重试";
                        response.ExceptTraceCode = "HD" + resObj.retCode;
                        return response;
                    }
                    else if (resObj.retCode == 0)
                    {
                        var trade = resObj.data;
                        if (billType != "hdqt")
                        {
                            // 2019年8月19日 修改第三方商户编码
                            trade.shopCode = trade.thirdSysShopCode;
                        }
                        // 商户id转化
                        var dev_shop_cnf = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest { MallID = request.MallID, ConfigKey = "IsUseDevShopID" });
                        var shopId = 0L;
                        if(dev_shop_cnf.Code == 1 && dev_shop_cnf.Data != null)
                        {
                            shopId = await thirdPartyShopCodeRepo.GetShopIDByThirdPartyCode(request.MallID, trade.shopCode);
                        }


                        //trade.tradeTime = trade.tradeTime.AddHours(8);
                        tradeRecord = new TradeRecord
                        {
                            Amount = trade.tradeAmount.ToDouble(),
                            PromotionAmount = trade.discountAmount.ToDouble(),
                            ReceivableAmount = trade.tradeAmount.ToDouble(),
                            BillType = request.BillType,
                            MallID = request.MallID,
                            ShopID = shopId,
                            ShopCode = trade.shopCode,
                            ShopName = trade.shopName,
                            TradeNo = request.TradeNo,
                            TicketNumber = trade.ticketNumber,
                            TradeTime = trade.tradeTime.StrToDateTime("yyyy-MM-dd HH:mm:ss"),
                            UID = uID,
                            PosID = trade.collectionTerminalNo,
                            Status = Enum.XC.TradeRecordStatus.Doing,
                            CardID = cardRes.Data.RefID,
                            CardNo = cardRes.Data.CardNo,
                            Mobile = cardRes.Data.Mobile,
                            UserName = cardRes.Data.UserName,
                            CreateTime = DateTime.Now
                        };
                        
                        if (trade.articleItems != null && trade.articleItems.Any())
                        {
                            List<Consume.Service.ContractModel.ConsumeSku> consumeSkus = new List<Consume.Service.ContractModel.ConsumeSku>();
                            consumeSkus.AddRange(trade.articleItems.Select(r => new Consume.Service.ContractModel.ConsumeSku()
                            {
                                ShopName = r.name,
                                ShopUnitCost = r.price.ToDouble(),
                                DealWithAmount = r.amount.ToDouble(),
                                ShopNumber = r.qty.ToDouble(),
                                ShopType = r.businessCategoryName
                            }));
                            tradeRecord.ConsumeSkuList = consumeSkus;
                        }
                        if (trade.discountItems != null && trade.discountItems.Any())
                        {
                            List<Consume.Service.ContractModel.ConsumePromotion> consumePromotions = new List<Consume.Service.ContractModel.ConsumePromotion>();
                            consumePromotions.AddRange(trade.discountItems.Select(r => new Consume.Service.ContractModel.ConsumePromotion()
                            {
                                Amount = r.amount.ToDouble(),
                                Desc = r.name
                            }));
                            tradeRecord.ConsumePromotionList = consumePromotions;
                        }

                    }
                    else
                    {
                        // 处理中
                        tradeRecord = new TradeRecord
                        {
                            BillType = request.BillType,
                            MallID = request.MallID,
                            TradeNo = request.TradeNo,
                            UID = uID,
                            Status = Enum.XC.TradeRecordStatus.Doing,
                            CardID = cardRes.Data.RefID,
                            CardNo = cardRes.Data.CardNo,
                            Mobile = cardRes.Data.Mobile,
                            UserName = cardRes.Data.UserName,
                            CreateTime = DateTime.Now
                        };
                        await tradeRecordRepo.FindOneAndUpdateAsync(Builders<TradeRecord>.Filter.Where(e => e.MallID == request.MallID && e.TradeNo == tradeRecord.TradeNo), tradeRecord, true);
                        response.Code = -3;
                        response.Message = "我们将在3个工作日内帮您完成积分，在此期间请您保留小票以便核对";
                        return response;
                    }
                }
                else
                {
                    if (IfGAGInterFaceNew)
                    {
                        #region New
                        var resObj = JsonConvert.DeserializeObject<GAGInterFaceEntity<GAGBillEntityDetails>>(result.Data);
                        if (resObj.rescode == "OPEN_SUCCESS")
                        {
                            var configResponse = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest()
                            {
                                MallID = request.MallID,
                                ConfigKey = "GAG_ChannelType"
                            });
                            if (configResponse.Code != 1)
                            {
                                response.Code = configResponse.Code;
                                response.Message = configResponse.Message;
                                return response;
                            }
                            string _channelType = configResponse.Data.ConfigValue;
                            //查询店铺对应关系
                            var store = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                            {
                                MallID = request.MallID,
                                Method = "GetGAGStoreSingleRelation",
                                Args = new List<string> { resObj.data.shopEntityId, _channelType }
                            })).ConfigureAwait(false);
                            if (store.Code != 1)
                            {
                                response.Code = store.Code;
                                response.Message = store.Message;
                                return response;
                            }
                            var storeSingle = JsonConvert.DeserializeObject<GAGInterFaceEntity<StoreSingleEntity>>(store.Data);
                            if (storeSingle.data == null || string.IsNullOrEmpty(storeSingle.data.merchantCode))
                            {
                                response.Code = -1;
                                response.Message = "未找到店铺信息";
                                return response;
                            }
                            var tradeTime = resObj.data.saleTime.TimeStampToDateTime();

                            #region SKU
                            List<Consume.Service.ContractModel.ConsumeSku> sku = new List<Consume.Service.ContractModel.ConsumeSku>();
                            if (resObj.data.goodsDetails != null && resObj.data.goodsDetails.Any())
                            {
                                sku.AddRange(resObj.data.goodsDetails.Select(s => new Consume.Service.ContractModel.ConsumeSku()
                                {
                                    ShopName = s.name,
                                    ShopTotalPrice = s.price.ToDouble(),
                                    DealWithAmount = s.paidinamount.ToDouble(),
                                    DiscountsAmount = s.discountPrice.ToDouble(),
                                    Remark = "",
                                    ShopNumber = s.totalnum.ToDouble(),
                                    ShopType = s.goodstype,
                                    ShopUnitCost = s.price.ToDouble(),
                                    SkuNumber = s.itemserial,
                                }));
                            }
                            #endregion
                            tradeimgurl = resObj.data.billImage;
                            tradeRecord = new TradeRecord
                            {
                                Amount = resObj.data.receivableAmount.ToDouble() + resObj.data.couponAmount.ToDouble(),
                                PromotionAmount = resObj.data.couponAmount.ToDouble(),
                                ConsumeSkuList = sku,
                                ReceivableAmount = resObj.data.receivableAmount.ToDouble(),
                                BillType = request.BillType,
                                MallID = request.MallID,
                                ShopCode = storeSingle.data.merchantCode,
                                ShopName = storeSingle.data.merchantName,
                                TradeNo = request.TradeNo,
                                TicketNumber = resObj.data.billSerialNumber,
                                TradeTime = tradeTime,
                                UID = uID,
                                PosID = resObj.data.deskNo,
                                Status = Enum.XC.TradeRecordStatus.Doing,
                                CardID = cardRes.Data.RefID,
                                CardNo = cardRes.Data.CardNo,
                                Mobile = cardRes.Data.Mobile,
                                UserName = cardRes.Data.UserName,
                            };
                        }
                        else
                        {
                            response.Code = 0;
                            response.Message = "扫码积分失败，如有疑问请拨打客服电话，或移步客服台进行咨询";
                            return response;

                        }
                        #endregion
                    }
                    else
                    {
                        #region Old
                        // 购阿购
                        var resObj = JsonConvert.DeserializeObject<GAGTradeRes>(result.Data);
                        if (resObj.rescode == "OPEN_SUCCESS")
                        {
                            var tradeTime = DateTime.Now;
                            DateTime.TryParseExact(resObj.saleTime, "yyyyMMddHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out tradeTime);
                            //tradeTime = tradeTime.AddHours(8);
                            tradeRecord = new TradeRecord
                            {
                                Amount = Convert.ToDouble(resObj.amount),
                                BillType = request.BillType,
                                MallID = request.MallID,
                                ShopCode = resObj.merchantCode,
                                ShopName = resObj.merchantName,
                                TradeNo = request.TradeNo,
                                TicketNumber = resObj.billserialnumber,
                                TradeTime = tradeTime,
                                UID = uID,
                                PosID = resObj.deskno,
                                Status = Enum.XC.TradeRecordStatus.Doing,
                                CardID = cardRes.Data.RefID,
                                CardNo = cardRes.Data.CardNo,
                                Mobile = cardRes.Data.Mobile,
                                UserName = cardRes.Data.UserName,
                                UUID = resObj.uuid
                            };
                        }
                        else
                        {
                            response.Code = 0;
                            response.Message = "扫码积分失败，如有疑问请拨打客服电话，或移步客服台进行咨询";
                            return response;
                        }
                        #endregion
                    }
                }
            }
            catch (Exception)
            {
                response.Code = 0;
                response.Message = "很抱歉，服务器开小差了，请稍后再试";
                response.ExceptTraceCode = "MC0";
                return response;
            }

            //排除天河城
            if (request.MallID != 10159 && request.MallID != 10160)
            {
                var mallResponse = await Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest() { MallID = request.MallID, ShopCode = tradeRecord.ShopCode });
                if (mallResponse.Code == 1 && mallResponse.Data != null && !mallResponse.Data.IsBonusShop)
                {
                    response.Code = -1;
                    response.Message = "亲，该商户已开通自动积分功能，不支持扫码积分，若您未积分成功请持小票至客服台处理!";
                    return response;
                }
            }

            //判断有效期
            var consumeConfig = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeConfigAsync(new GetConsumeConfigRequest()
            {
                MallID = request.MallID
            });
            if (consumeConfig.Code == 1)
            {
                //判断是否在有效期内
                var day = consumeConfig.Data.ConsumeDay;
                var currdays = DateTime.Now.Subtract(tradeRecord.TradeTime).TotalDays;
                if (day > 0 && currdays > day)
                {
                    response.Code = 0;
                    response.Message = $"该笔消费已超{day}天，无法积分。";
                    return response;
                }
            }

            var bonusRel = new ConsumeResponse();
            if (IfGAGInterFaceNew)
            {
                var consumeRequest = new ConsumeRequestV2
                {
                    TotalAmount = tradeRecord.Amount,
                    PayAmount = tradeRecord.ReceivableAmount,
                    PromotionAmount = tradeRecord.PromotionAmount,
                    ConsumeSkuList = tradeRecord.ConsumeSkuList,
                    ConsumePromotionList = null,
                    ConsumePayList = null,
                    MallID = tradeRecord.MallID,
                    OpreateUserID = tradeRecord.UID,
                    UserID = tradeRecord.UID,
                    TradeTime = tradeRecord.TradeTime,
                    TradeSerialNo = tradeRecord.TicketNumber,
                    //TradeNO = tradeRecord.TradeNo,
                    //ShopCode = tradeRecord.ShopCode,
                    Channel = 4,
                    BonusChannel = ClientUser.Enum.ConsBonusOrigin.BigPos,
                    Other = tradeimgurl//存储小票地址
                };
                if (tradeRecord.ShopID > 0)
                    consumeRequest.ShopID = tradeRecord.ShopID;
                else
                    consumeRequest.ShopCode = tradeRecord.ShopCode;
                bonusRel = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeV2Async(consumeRequest);
            }
            else
            {
                bonusRel = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(new ConsumeRequest
                {
                    Amount = tradeRecord.Amount,
                    MallID = tradeRecord.MallID,
                    OpreateUserID = tradeRecord.UID,
                    UserID = tradeRecord.UID,
                    TradeTime = tradeRecord.TradeTime,
                    TradeSerialNo = tradeRecord.TicketNumber,
                    // TradeNO = tradeRecord.TradeNo,
                    ShopCode = tradeRecord.ShopCode,
                    Channel = 4,
                    BonusChannel = ClientUser.Enum.ConsBonusOrigin.BigPos,
                    Other = tradeRecord.UUID//天河城使用
                });
            }

            // 扫码积分（走用户中心）

            tradeRecord.Status = Enum.XC.TradeRecordStatus.Success;
            tradeRecord.CreateTime = DateTime.Now;
            if (bonusRel.Code == 3 || bonusRel.Code == 8)
            {
                response.Code = -1;
                response.Message = "该小票已经被扫过了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                return response;
            }
            else if (bonusRel.Code != 1)
            {
                tradeRecord.Status = Enum.XC.TradeRecordStatus.Fail;
                await tradeRecordRepo.FindOneAndUpdateAsync(Builders<TradeRecord>.Filter.Where(e => e.TicketNumber == tradeRecord.TicketNumber), tradeRecord, true);
                response.Code = 0;
                response.Message = bonusRel.Message;
                return response;
            }
            else if (bonusRel.Code == 7)
            {
                tradeRecord.Status = Enum.XC.TradeRecordStatus.Timeout;
                await tradeRecordRepo.FindOneAndUpdateAsync(Builders<TradeRecord>.Filter.Where(e => e.TicketNumber == tradeRecord.TicketNumber), tradeRecord, true);
                response.Code = 0;
                response.Message = bonusRel.Message;
                return response;
            }

            tradeRecord.Bonus = bonusRel.Data.Bonus;
            tradeRecord = await tradeRecordRepo.FindOneAndUpdateAsync(Builders<TradeRecord>.Filter.Where(e => e.TicketNumber == tradeRecord.TicketNumber), tradeRecord, true);
            response.Data = new QueryTradeModel
            {
                ID = tradeRecord.ID,
                Amount = tradeRecord.Amount,
                Bonus = tradeRecord.Bonus,
                ShopCode = tradeRecord.ShopCode,
                ShopName = tradeRecord.ShopName,
                TicketNumber = tradeRecord.TicketNumber,
                TradeTime = tradeRecord.TradeTime,
                CreateTime = tradeRecord.CreateTime,
                Status = (int)tradeRecord.Status
            };
            return response;
        }

        /// <summary>
        /// 查询小票信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        public async Task<QueryTradeResponse> GetTradeInfo(QueryTradeRequest request, long uID)
        {
            var billType = request.BillType.ToLower();
            //区分前滩太古里
            if (billType == "hdqt")
            {
                //特殊开头特征码
                if (request.TradeNo.StartsWith("1111M"))
                {
                    return await QTTaikooLiGetTradeInfo(request, uID);
                }
                request.BillType = "hd";
            }
            if (request.BillType == "gd")
            {
                // 高德维斯 花果园
                return await McPOSBonusRedeem(request, uID);
            }
            var response = new QueryTradeResponse();
            // 校验
            var existTrade = await tradeRecordRepo.GetAsync(e => e.MallID == request.MallID && e.TradeNo == request.TradeNo
                && e.Status != Enum.XC.TradeRecordStatus.Fail && e.Status != Enum.XC.TradeRecordStatus.Timeout);
            if (existTrade != null)
            {
                if (existTrade.Status == Enum.XC.TradeRecordStatus.Doing && existTrade.UID == uID)
                {
                    response.Code = -1;
                    response.Message = "积分中，我们将在3个工作日内帮您完成积分";
                    return response;
                }
                else if (existTrade.Status == Enum.XC.TradeRecordStatus.Doing && existTrade.UID != uID)
                {
                    response.Code = -1;
                    response.Message = "该小票已被他人扫过";
                    return response;
                }
                response.Code = -1;
                response.Message = "该小票已经被扫过了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                return response;
            }

            // 会员信息
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = uID
            });
            if (cardRes.Code != 1)
            {
                response.Code = 0;
                response.Message = cardRes.Message;
                return response;
            }

            TradeRecord tradeRecord = null;
            var IfGAGInterFaceNew = false;//是否使用新接口
            var tradeimgurl = "";
            string InterFaceName = "GetGAGMemberTrade";
            // 会员信息数据
            try
            {
                var mallExtentionConfig = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest { MallID = request.MallID, ConfigKey = "GAGInterFaceNew_XC" });
                if (mallExtentionConfig.Code == 1 && mallExtentionConfig.Data != null)
                {
                    var xcmallid = mallExtentionConfig.Data.ConfigValue.Split(',').ToList();
                    IfGAGInterFaceNew = xcmallid.Any(f => f == request.MallID.ToString());
                    if (IfGAGInterFaceNew)
                    {
                        InterFaceName = "GetGAGMemberTradeSku";
                    }
                }

                var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = (request.BillType.ToLower() == "hd" ? "GetHDMemberTrade" : InterFaceName),
                    Args = new List<string> { request.TradeNo }
                })).ConfigureAwait(false);
                if (result.Code == -1)
                {
                    // 失败
                    response.Code = -2;
                    response.Message = "获取消费信息超时，请稍后扫码重试";
                    return response;
                }
                if (result.Code != 1)
                {
                    // 失败
                    response.Code = -2;
                    response.Message = "二维码有误，请到服务台进行人工积分";
                    return response;
                }

                if (request.BillType.ToLower() == "hd")
                {
                    IfGAGInterFaceNew = true;
                    var resObj = JsonConvert.DeserializeObject<HDTradeEntity>(result.Data);
                    switch (resObj.retCode)
                    {
                        case -1:
                        case -2:
                        case -3:
                        case -4:
                        case -3001:
                            // 失败
                            response.Code = -2;
                            response.Message = "二维码有误，请到服务台进行人工积分";
                            response.ExceptTraceCode = "HD" + resObj.retCode;
                            return response;
                        case 3001:
                            // 失败
                            response.Code = -2;
                            response.Message = "获取消费信息超时，请稍后扫码重试";
                            response.ExceptTraceCode = "HD" + resObj.retCode;
                            return response;
                        case 0:
                            var trade = resObj.data;
                            //前滩太古里使用shopCode，其他使用thirdSysShopCode
                            if (billType != "hdqt")
                            {
                                // 2019年8月19日 修改第三方商户编码
                                trade.shopCode = trade.thirdSysShopCode;
                            }
                            //trade.tradeTime = trade.tradeTime.AddHours(8);
                            tradeRecord = new TradeRecord
                            {
                                Amount = trade.tradeAmount.ToDouble(),
                                PromotionAmount = trade.discountAmount.ToDouble(),
                                ReceivableAmount = trade.tradeAmount.ToDouble(),
                                BillType = request.BillType,
                                MallID = request.MallID,
                                ShopCode = trade.shopCode,
                                ShopName = trade.shopName,
                                TradeNo = request.TradeNo,
                                TicketNumber = trade.ticketNumber,
                                TradeTime = trade.tradeTime.StrToDateTime("yyyy-MM-dd HH:mm:ss"),
                                UID = uID,
                                PosID = trade.collectionTerminalNo,
                                Status = Enum.XC.TradeRecordStatus.Doing,
                                CardID = cardRes.Data.RefID,
                                CardNo = cardRes.Data.CardNo,
                                Mobile = cardRes.Data.Mobile,
                                UserName = cardRes.Data.UserName,
                                CreateTime = DateTime.Now
                            };
                            if (trade.articleItems != null && trade.articleItems.Any())
                            {
                                List<Consume.Service.ContractModel.ConsumeSku> consumeSkus = new List<Consume.Service.ContractModel.ConsumeSku>();
                                consumeSkus.AddRange(trade.articleItems.Select(r => new Consume.Service.ContractModel.ConsumeSku()
                                {
                                    ShopName = r.name,
                                    ShopUnitCost = r.price.ToDouble(),
                                    DealWithAmount = r.amount.ToDouble(),
                                    ShopNumber = r.qty.ToDouble(),
                                    ShopType = r.businessCategoryName
                                }));
                                tradeRecord.ConsumeSkuList = consumeSkus;
                            }
                            if (trade.discountItems != null && trade.discountItems.Any())
                            {
                                List<Consume.Service.ContractModel.ConsumePromotion> consumePromotions = new List<Consume.Service.ContractModel.ConsumePromotion>();
                                consumePromotions.AddRange(trade.discountItems.Select(r => new Consume.Service.ContractModel.ConsumePromotion()
                                {
                                    Amount = r.amount.ToDouble(),
                                    Desc = r.name
                                }));
                                tradeRecord.ConsumePromotionList = consumePromotions;
                            }
                            //积分预计算
                            var bonusCheckRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ConsumeBonusCheckAsync(new ConsumeBonusCheckResquest()
                            {
                                MallID = request.MallID,
                                Amount = tradeRecord.ReceivableAmount,
                                ConsBonusOrigin = ClientUser.Enum.ConsBonusOrigin.BigPos,
                                UserID = uID,
                                TradeSerialNo = tradeRecord.TicketNumber,
                                ShopCode = tradeRecord.ShopCode,
                                TradeTime = tradeRecord.TradeTime,
                            });
                            if (bonusCheckRes.Code == 1)
                            {
                                tradeRecord.Bonus = bonusCheckRes.Data.Bonus;
                            }
                            break;
                        default:
                            // 处理中
                            tradeRecord = new TradeRecord
                            {
                                BillType = request.BillType,
                                MallID = request.MallID,
                                TradeNo = request.TradeNo,
                                UID = uID,
                                Status = Enum.XC.TradeRecordStatus.Doing,
                                CardID = cardRes.Data.RefID,
                                CardNo = cardRes.Data.CardNo,
                                Mobile = cardRes.Data.Mobile,
                                UserName = cardRes.Data.UserName,
                                CreateTime = DateTime.Now
                            };
                            //await tradeRecordRepo.FindOneAndUpdateAsync(Builders<TradeRecord>.Filter.Where(e => e.MallID == request.MallID && e.TradeNo == tradeRecord.TradeNo), tradeRecord, true);
                            //response.Code = -3;
                            //response.Message = "我们将在3个工作日内帮您完成积分，在此期间请您保留小票以便核对";
                            //return response;
                            break;
                    }

                }
                else
                {
                    if (IfGAGInterFaceNew)
                    {
                        #region New
                        var resObj = JsonConvert.DeserializeObject<GAGInterFaceEntity<GAGBillEntityDetails>>(result.Data);
                        if (resObj.rescode == "OPEN_SUCCESS")
                        {
                            var configResponse = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest()
                            {
                                MallID = request.MallID,
                                ConfigKey = "GAG_ChannelType"
                            });
                            if (configResponse.Code != 1)
                            {
                                response.Code = configResponse.Code;
                                response.Message = configResponse.Message;
                                return response;
                            }
                            string _channelType = configResponse.Data.ConfigValue;
                            //查询店铺对应关系
                            var store = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                            {
                                MallID = request.MallID,
                                Method = "GetGAGStoreSingleRelation",
                                Args = new List<string> { resObj.data.shopEntityId, _channelType }
                            })).ConfigureAwait(false);
                            if (store.Code != 1)
                            {
                                response.Code = store.Code;
                                response.Message = store.Message;
                                return response;
                            }
                            var storeSingle = JsonConvert.DeserializeObject<GAGInterFaceEntity<StoreSingleEntity>>(store.Data);
                            if (storeSingle.data == null || string.IsNullOrEmpty(storeSingle.data.merchantCode))
                            {
                                response.Code = -1;
                                response.Message = "未找到店铺信息";
                                return response;
                            }
                            var tradeTime = resObj.data.saleTime.TimeStampToDateTime();

                            #region SKU
                            List<Consume.Service.ContractModel.ConsumeSku> sku = new List<Consume.Service.ContractModel.ConsumeSku>();
                            if (resObj.data.goodsDetails != null && resObj.data.goodsDetails.Any())
                            {
                                sku.AddRange(resObj.data.goodsDetails.Select(s => new Consume.Service.ContractModel.ConsumeSku()
                                {
                                    ShopName = s.name,
                                    ShopTotalPrice = s.price.ToDouble(),
                                    DealWithAmount = s.paidinamount.ToDouble(),
                                    DiscountsAmount = s.discountPrice.ToDouble(),
                                    Remark = "",
                                    ShopNumber = s.totalnum.ToDouble(),
                                    ShopType = s.goodstype,
                                    ShopUnitCost = s.price.ToDouble(),
                                    SkuNumber = s.itemserial,
                                }));
                            }
                            #endregion
                            tradeimgurl = resObj.data.billImage;
                            tradeRecord = new TradeRecord
                            {
                                Amount = resObj.data.receivableAmount.ToDouble() + resObj.data.couponAmount.ToDouble(),
                                PromotionAmount = resObj.data.couponAmount.ToDouble(),
                                ConsumeSkuList = sku,
                                ReceivableAmount = resObj.data.receivableAmount.ToDouble(),
                                BillType = request.BillType,
                                MallID = request.MallID,
                                ShopCode = storeSingle.data.merchantCode,
                                ShopName = storeSingle.data.merchantName,
                                TradeNo = request.TradeNo,
                                TicketNumber = resObj.data.billSerialNumber,
                                TradeTime = tradeTime,
                                UID = uID,
                                PosID = resObj.data.deskNo,
                                Status = Enum.XC.TradeRecordStatus.Doing,
                                CardID = cardRes.Data.RefID,
                                CardNo = cardRes.Data.CardNo,
                                Mobile = cardRes.Data.Mobile,
                                UserName = cardRes.Data.UserName,
                            };
                        }
                        else
                        {
                            response.Code = 0;
                            response.Message = "扫码积分失败，如有疑问请拨打客服电话，或移步客服台进行咨询";
                            return response;

                        }
                        #endregion
                    }
                    else
                    {
                        #region Old
                        // 购阿购
                        var resObj = JsonConvert.DeserializeObject<GAGTradeRes>(result.Data);
                        if (resObj.rescode == "OPEN_SUCCESS")
                        {
                            var tradeTime = DateTime.Now;
                            DateTime.TryParseExact(resObj.saleTime, "yyyyMMddHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out tradeTime);
                            //tradeTime = tradeTime.AddHours(8);
                            tradeRecord = new TradeRecord
                            {
                                Amount = Convert.ToDouble(resObj.amount),
                                BillType = request.BillType,
                                MallID = request.MallID,
                                ShopCode = resObj.merchantCode,
                                ShopName = resObj.merchantName,
                                TradeNo = request.TradeNo,
                                TicketNumber = resObj.billserialnumber,
                                TradeTime = tradeTime,
                                UID = uID,
                                PosID = resObj.deskno,
                                Status = Enum.XC.TradeRecordStatus.Doing,
                                CardID = cardRes.Data.RefID,
                                CardNo = cardRes.Data.CardNo,
                                Mobile = cardRes.Data.Mobile,
                                UserName = cardRes.Data.UserName,
                                UUID = resObj.uuid
                            };
                        }
                        else
                        {
                            response.Code = 0;
                            response.Message = "扫码积分失败，如有疑问请拨打客服电话，或移步客服台进行咨询";
                            return response;
                        }
                        #endregion
                    }
                }
            }
            catch (Exception)
            {
                response.Code = 0;
                response.Message = "很抱歉，服务器开小差了，请稍后再试";
                response.ExceptTraceCode = "MC0";
                return response;
            }

            //判断有效期
            var consumeConfig = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeConfigAsync(new GetConsumeConfigRequest()
            {
                MallID = request.MallID
            });
            if (consumeConfig.Code == 1)
            {
                //判断是否在有效期内
                var day = consumeConfig.Data.ConsumeDay;
                var currdays = DateTime.Now.Subtract(tradeRecord.TradeTime).TotalDays;
                if (day > 0 && currdays > day)
                {
                    response.Code = 0;
                    response.Message = $"该笔消费已超{day}天，无法积分。";
                    return response;
                }
            }

            response.Data = new QueryTradeModel
            {
                ID = tradeRecord.ID,
                Amount = tradeRecord.Amount,
                Bonus = tradeRecord.Bonus,
                ShopCode = tradeRecord.ShopCode,
                ShopName = tradeRecord.ShopName,
                TicketNumber = tradeRecord.TicketNumber,
                TradeTime = tradeRecord.TradeTime,
                CreateTime = tradeRecord.CreateTime,
                Status = (int)tradeRecord.Status
            };
            return response;
        }

        #region 前滩太古里
        /// <summary>
        /// 前滩太古里 - POS特征码扫码积分
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        public async Task<QueryTradeResponse> QTTaikooLiQueryTrade(QueryTradeRequest request, long uID)
        {
            return await QTTaikooliService.Value.DoPosTradePoint(request, uID);
        }

        /// <summary>
        /// 前滩太古里 - POS特征码查询小票信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        public async Task<QueryTradeResponse> QTTaikooLiGetTradeInfo(QueryTradeRequest request, long uID)
        {
            var res = await QTTaikooliService.Value.GetPosTradeInfo(request, uID);
            return res.queryTradeRes;
        }
        #endregion

        /// <summary>
        /// 购阿购扫码积分定制
        /// 标准【使用旧版接口】
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cardInfo"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<PointResponseModel>> GAGPosBonus(PointRequest request, MallCardCModel cardInfo)
        {
            var response = new ContractModel.ResponseModel<PointResponseModel>();
            try
            {
                var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,//
                    Method = "GetGAGMemberTrade",
                    Args = new List<string> { request.FN }
                })).ConfigureAwait(false);
                if (result.Code == -1)
                {
                    // 失败
                    response.Code = 0;
                    response.Message = result.Message;
                    return response;
                }
                var mallExtentionConfig = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest()
                {
                    MallID = request.MallID,
                    ConfigKey = "GAG_ErrMeg"
                });
                if (result.Code != 1)
                {
                    // 失败
                    response.Code = -2;
                    response.Message = mallExtentionConfig == null ? "二维码有误，请到服务台进行人工积分" : result.Message;
                    return response;
                }
                // 购阿购
                var resObj = JsonConvert.DeserializeObject<GAGTradeRes>(result.Data);
                if (resObj.rescode == "OPEN_SUCCESS")
                {

                    var tradeTime = DateTime.Now;
                    DateTime.TryParseExact(resObj.saleTime, "yyyyMMddHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out tradeTime);
                    var consumeConfig = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeConfigAsync(new GetConsumeConfigRequest()
                    {
                        MallID = request.MallID
                    });
                    if (consumeConfig.Code == 1)
                    {
                        //判断是否在有效期内
                        var day = consumeConfig.Data.ConsumeDay;
                        if (tradeTime.AddDays(day) < DateTime.Now)
                        {
                            response.Code = 0;
                            response.Message = "已过期";
                            return response;
                        }
                    }
                    // 查询第三方商户编码
                    var param = new ConsumeRequest
                    {
                        Amount = Convert.ToDouble(resObj.amount),
                        MallID = request.MallID,
                        OpreateUserID = cardInfo.UID,
                        UserID = cardInfo.UID,
                        TradeTime = tradeTime,
                        TradeSerialNo = resObj.billserialnumber,
                        Other = resObj.uuid,
                        //TradeNO = resObj.billserialnumber,
                        ShopCode = resObj.merchantCode,
                        Channel = 4,
                        DeviceID = resObj.deskno,
                        BonusChannel = ClientUser.Enum.ConsBonusOrigin.BigPos
                    };
                    var shopID = await thirdPartyShopCodeRepo.GetShopIDByThirdPartyCode(request.MallID, resObj.merchantCode);
                    if (shopID > 0)
                    {
                        param.ShopID = shopID;
                    }
                    else
                    {
                        param.ShopCode = resObj.merchantCode;
                    }
                    // 扫码积分（走用户中心）
                    var bonusRel = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(param);
                    if (bonusRel.Code == 1)
                    {
                        response.Data = new PointResponseModel
                        {
                            Bonus = bonusRel.Data.Bonus,
                            CurrentBonus = bonusRel.Data.CurBonus
                        };
                    }
                    else if (bonusRel.Code == 3 || bonusRel.Code == 8)
                    {
                        response.Code = -1;
                        response.Message = "该小票已经被扫过了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                    }
                    else if (bonusRel.Code == 7)
                    {
                        response.Code = 0;
                        response.Message = bonusRel.Message;
                    }
                    else
                    {
                        response.Code = 0;
                        response.Message = bonusRel.Message;
                    }
                }
                else
                {
                    response.Code = 0;
                    response.Message = "扫码积分失败，如有疑问请拨打客服电话，或移步客服台进行咨询";
                }
            }
            catch (Exception)
            {
                response.Code = 0;
                response.Message = "很抱歉，服务器开小差了，请稍后再试";
            }
            // 查询回调地址
            var configRes = await MallExtentionConfigService.GetMallExtentionConfigList(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                MallID = request.MallID
            });
            if (configRes.Code == 1)
            {
                var callback = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Success_Callback")?.ConfigValue ?? "";
                var errMsg = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Fail_Message")?.ConfigValue ?? response.Message;
                if (response.Code != 1)
                {
                    response.Message = errMsg;
                }
                else
                {
                    response.Data.CallBack = callback;
                }
            }

            return response;
        }

        /// <summary>
        /// 购阿购消费积分
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cardInfo"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<PointResponseModel>> goagoConsumeBonus(PointRequest request, MallCardCModel cardInfo)
        {
            var response = new ContractModel.ResponseModel<PointResponseModel>();
            try
            {
                var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "GetGAGMemberTradeSku",
                    Args = new List<string> { request.FN }
                })).ConfigureAwait(false);
                if (result.Code == -1)
                {
                    // 失败
                    response.Code = 0;
                    response.Message = result.Message;
                    return response;
                }
                var mallExtentionConfig = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest()
                {
                    MallID = request.MallID,
                    ConfigKey = "GAG_ErrMeg"
                });
                if (result.Code != 1)
                {
                    // 失败
                    response.Code = -2;
                    response.Message = mallExtentionConfig == null ? "二维码有误，请到服务台进行人工积分" : result.Message;
                    return response;
                }
                // 购阿购
                var resObj = JsonConvert.DeserializeObject<GAGInterFaceEntity<GAGBillEntityDetails>>(result.Data);
                if (resObj.rescode == "OPEN_SUCCESS")
                {
                    var tradeTime = resObj.data.saleTime.TimeStampToDateTime();
                    var consumeConfig = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeConfigAsync(new GetConsumeConfigRequest()
                    {
                        MallID = request.MallID
                    });
                    if (consumeConfig.Code == 1)
                    {
                        //判断是否在有效期内
                        var day = consumeConfig.Data.ConsumeDay;
                        if (tradeTime.AddDays(day) < DateTime.Now)
                        {
                            response.Code = 0;
                            response.Message = "已过期";
                            return response;
                        }
                    }
                    //是否启用 DevShopID
                    bool isDevShopID = false;
                    // 使用id还是billSerialNumber作为TradeSerialNo
                    bool useIdAsTradeSerialNo = false;
                    var mallExtention = await MallExtentionConfigService.GetMallExtentionConfigHasCache(new MallExtentionConfigRequest()
                    {
                        MallID = request.MallID,
                        ConfigKey = "ConsumeBonus_Extention"
                    });
                    var customDesc = "";// 自定义备注
                    if (mallExtention.Code == 1 && mallExtention.Data != null)
                    {
                        var smScanCode = mallExtention.Data.ConfigValue.ToJsonObject<SmScanCodeExtention>();
                        isDevShopID = smScanCode.isDevShopID;
                        useIdAsTradeSerialNo = smScanCode.useIdAsTradeSerialNo.NullDefVal("0") == "1";
                        customDesc = smScanCode.customTypeName.NullDefVal("");
                    }

                    var param = new ConsumeRequest
                    {
                        Amount = resObj.data.receivableAmount.ToDouble(),
                        MallID = request.MallID,
                        OpreateUserID = cardInfo.UID,
                        UserID = cardInfo.UID,
                        TradeTime = tradeTime,
                        TradeSerialNo = useIdAsTradeSerialNo? resObj.data.id : resObj.data.billSerialNumber,
                        Other = resObj.data.id,
                        //TradeNO = resObj.data.billSerialNumber,
                        Channel = 4,
                        DeviceID = resObj.data.deskNo,
                        BonusChannel = ClientUser.Enum.ConsBonusOrigin.BigPos,
                        Desc = customDesc
                    };
                    if (isDevShopID)
                    {
                        var shopID = await thirdPartyShopCodeRepo.GetShopIDByThirdPartyCode(request.MallID, resObj.data.shopEntityId);
                        if (shopID > 0)
                        {
                            param.ShopID = shopID;
                        }
                    }
                    else
                    {
                        param.ShopCode = resObj.data.shopEntityId;
                    }
                    // 扫码积分（走用户中心）
                    var bonusRel = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(param);
                    if (bonusRel.Code == 1)
                    {
                        response.Data = new PointResponseModel
                        {
                            Bonus = bonusRel.Data.Bonus,
                            CurrentBonus = bonusRel.Data.CurBonus
                        };
                    }
                    else if (bonusRel.Code == 3 || bonusRel.Code == 8)
                    {
                        response.Code = -1;
                        response.Message = "该小票已经被扫过了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                    }
                    else if (bonusRel.Code == 7)
                    {
                        response.Code = 0;
                        response.Message = bonusRel.Message;
                    }
                    else
                    {
                        response.Code = 0;
                        response.Message = bonusRel.Message;
                    }
                }
                else
                {
                    response.Code = 0;
                    response.Message = "扫码积分失败，如有疑问请拨打客服电话，或移步客服台进行咨询";
                }
            }
            catch (Exception)
            {
                response.Code = 0;
                response.Message = "很抱歉，服务器开小差了，请稍后再试";
            }
            // 查询回调地址
            var configRes = await MallExtentionConfigService.GetMallExtentionConfigList(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                MallID = request.MallID
            });
            if (configRes.Code == 1)
            {
                var callback = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Success_Callback")?.ConfigValue ?? "";
                var errMsg = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Fail_Message")?.ConfigValue ?? response.Message;
                if (response.Code != 1)
                {
                    response.Message = errMsg;
                }
                else
                {
                    response.Data.CallBack = callback;
                }
            }

            return response;
        }

        /// <summary>
        /// 购阿购扫码积分定制
        /// [第三方开发者商户编号中查询猫酷&数衍店铺关系]
        /// <param name="request"></param>
        /// <param name="cardInfo"></param>
        /// <returns></returns>
        /// </summary>
        public async Task<ContractModel.ResponseModel<PointResponseModel>> GAGScanCodePosBonus(PointRequest request, MallCardCModel cardInfo)
        {
            var response = new ContractModel.ResponseModel<PointResponseModel>();
            try
            {
                var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "GetGAGMemberTradeSku",
                    Args = new List<string> { request.FN }
                })).ConfigureAwait(false);
                if (result.Code == -1)
                {
                    // 失败
                    response.Code = 0;
                    response.Message = result.Message;
                    return response;
                }
                var mallExtentionConfig = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest()
                {
                    MallID = request.MallID,
                    ConfigKey = "GAG_ErrMeg"
                });
                if (result.Code != 1)
                {
                    // 失败
                    response.Code = -2;
                    response.Message = mallExtentionConfig == null ? "二维码有误，请到服务台进行人工积分" : result.Message;
                    return response;
                }
                // 购阿购
                var resObj = JsonConvert.DeserializeObject<GAGInterFaceEntity<GAGBillEntityDetails>>(result.Data);
                if (resObj.rescode == "OPEN_SUCCESS")
                {
                    var tradeTime = resObj.data.saleTime.TimeStampToDateTime();
                    var consumeConfig = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeConfigAsync(new GetConsumeConfigRequest()
                    {
                        MallID = request.MallID
                    });
                    if (consumeConfig.Code == 1)
                    {
                        //判断是否在有效期内
                        var day = consumeConfig.Data.ConsumeDay;
                        if (tradeTime.AddDays(day) < DateTime.Now)
                        {
                            response.Code = 0;
                            response.Message = "已过期";
                            return response;
                        }
                    }
                    var param = new ConsumeRequest
                    {
                        Amount = resObj.data.receivableAmount.ToDouble(),
                        MallID = request.MallID,
                        OpreateUserID = cardInfo.UID,
                        UserID = cardInfo.UID,
                        TradeTime = tradeTime,
                        TradeSerialNo = resObj.data.billSerialNumber,
                        Other = resObj.data.id,
                        //TradeNO = resObj.data.billSerialNumber,
                        Channel = 4,
                        DeviceID = resObj.data.deskNo,
                        BonusChannel = ClientUser.Enum.ConsBonusOrigin.BigPos,
                    };
                    var shopID = await thirdPartyShopCodeRepo.GetShopIDByThirdPartyCode(request.MallID, resObj.data.shopEntityId);
                    if (shopID > 0)
                    {
                        param.ShopID = shopID;
                    }
                    else
                    {
                        param.ShopCode = resObj.data.shopEntityId;
                    }
                    // 扫码积分（走用户中心）
                    var bonusRel = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(param);
                    if (bonusRel.Code == 1)
                    {
                        response.Data = new PointResponseModel
                        {
                            Bonus = bonusRel.Data.Bonus,
                            CurrentBonus = bonusRel.Data.CurBonus
                        };
                    }
                    else if (bonusRel.Code == 3 || bonusRel.Code == 8)
                    {
                        response.Code = -1;
                        response.Message = "该小票已经被扫过了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                    }
                    else if (bonusRel.Code == 7)
                    {
                        response.Code = 0;
                        response.Message = bonusRel.Message;
                    }
                    else
                    {
                        response.Code = 0;
                        response.Message = bonusRel.Message;
                    }
                }
                else
                {
                    response.Code = 0;
                    response.Message = "扫码积分失败，如有疑问请拨打客服电话，或移步客服台进行咨询";
                }
            }
            catch (Exception)
            {
                response.Code = 0;
                response.Message = "很抱歉，服务器开小差了，请稍后再试";
            }
            // 查询回调地址
            var configRes = await MallExtentionConfigService.GetMallExtentionConfigList(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                MallID = request.MallID
            });
            if (configRes.Code == 1)
            {
                var callback = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Success_Callback")?.ConfigValue ?? "";
                var errMsg = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Fail_Message")?.ConfigValue ?? response.Message;
                if (response.Code != 1)
                {
                    response.Message = errMsg;
                }
                else
                {
                    response.Data.CallBack = callback;
                }
            }

            return response;
        }

        /// <summary>
        /// 购阿购扫码积分定制
        /// 标准【使用新版接口[shopcodethird]】
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cardInfo"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<PointResponseModel>> GAGPosBonusVersionThird(PointRequest request, MallCardCModel cardInfo)
        {
            var response = new ContractModel.ResponseModel<PointResponseModel>();
            try
            {
                var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "GetGAGMemberTradeSku",
                    Args = new List<string> { request.FN }
                })).ConfigureAwait(false);
                if (result.Code == -1)
                {
                    // 失败
                    response.Code = 0;
                    response.Message = result.Message;
                    return response;
                }
                if (result.Code != 1)
                {
                    // 失败
                    response.Code = -2;
                    response.Message = "二维码有误，请到服务台进行人工积分";
                    return response;
                }
                //第三方机构ID或者贸ID
                var mallExtentionConfig = await MallExtentionConfigService.GetMallExtentionConfigList(new MallExtentionConfigRequest()
                {
                    MallID = request.MallID
                });
                if (mallExtentionConfig.Code != 1)
                {
                    response.Code = -3;
                    response.Message = "未查到第三方机构ID";
                    return response;
                }
                string _squareCode = mallExtentionConfig.Data.FirstOrDefault(f => f.ConfigKey == "GAG_SquareCode")?.ConfigValue;
                string _channelCode = mallExtentionConfig.Data.FirstOrDefault(f => f.ConfigKey == "GAG_ChannelCode")?.ConfigValue;
                var storeresult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.MallID,
                    Method = "GetGAGStoresRelation",
                    Args = new List<string>() { _squareCode, _channelCode }
                })).ConfigureAwait(false);
                if (storeresult.Code != 1)
                {
                    response.Code = 0;
                    response.Message = storeresult.Message;
                    return response;
                }
                var storeEntityRelation = JsonConvert.DeserializeObject<GAGInterFaceEntity<StoreEntityRelation>>(storeresult.Data);
                if (storeEntityRelation.rescode != "OPEN_SUCCESS")
                {
                    response.Code = -4;
                    response.Message = "未找到相关店铺";
                    return response;
                }
                // 购阿购
                var resObj = JsonConvert.DeserializeObject<GAGInterFaceEntity<GAGBillEntityDetails>>(result.Data);
                if (resObj.rescode == "OPEN_SUCCESS")
                {
                    var shopEntity = storeEntityRelation.data.shopEntityRelationList.FirstOrDefault(r => r.shopEntityId == resObj.data.shopEntityId);
                    var note = shopEntity?.note;
                    var shopEntityNote = JsonConvert.DeserializeObject<shopEntityNoteJson>(note);
                    List<string> other = new List<string>()
                    {
                        resObj.data.id,
                        shopEntityNote?.goodsNo ?? "",
                        shopEntityNote?.Inx ?? "",
                    };
                    var tradeTime = resObj.data.saleTime.TimeStampToDateTime();
                    ///查询扫码积分有效期
                    var consumeConfig = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeConfigAsync(new GetConsumeConfigRequest()
                    {
                        MallID = request.MallID
                    });
                    if (consumeConfig.Code == 1)
                    {
                        //判断是否在有效期内
                        var day = consumeConfig.Data.ConsumeDay;
                        if (tradeTime.AddDays(day) < DateTime.Now)
                        {
                            response.Code = 0;
                            response.Message = "已过期";
                            return response;
                        }
                    }
                    // 查询第三方商户编码
                    var param = new ConsumeRequest
                    {
                        Amount = resObj.data.receivableAmount.ToDouble(),
                        MallID = request.MallID,
                        OpreateUserID = cardInfo.UID,
                        UserID = cardInfo.UID,
                        TradeTime = tradeTime,
                        TradeSerialNo = resObj.data.billSerialNumber,
                        Other = string.Join(",", other),
                        //TradeNO = resObj.data.billSerialNumber,
                        ShopCode = shopEntity.shopEntityId,
                        Channel = 4,
                        DeviceID = resObj.data.deskNo,
                        BonusChannel = ClientUser.Enum.ConsBonusOrigin.BigPos,
                    };
                    // 扫码积分（走用户中心）
                    var bonusRel = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(param);
                    if (bonusRel.Code == 1)
                    {
                        response.Data = new PointResponseModel
                        {
                            Bonus = bonusRel.Data.Bonus,
                            CurrentBonus = bonusRel.Data.CurBonus
                        };
                    }
                    else if (bonusRel.Code == 3 || bonusRel.Code == 8)
                    {
                        response.Code = -1;
                        response.Message = "该小票已经被扫过了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                    }
                    else if (bonusRel.Code == 7)
                    {
                        response.Code = 0;
                        response.Message = bonusRel.Message;
                    }
                    else
                    {
                        response.Code = 0;
                        response.Message = bonusRel.Message;
                    }
                }
                else
                {
                    response.Code = 0;
                    response.Message = "扫码积分失败，如有疑问请拨打客服电话，或移步客服台进行咨询";
                }
            }
            catch (Exception)
            {
                response.Code = 0;
                response.Message = "很抱歉，服务器开小差了，请稍后再试";
            }
            // 查询回调地址
            var configRes = await MallExtentionConfigService.GetMallExtentionConfigList(new MallExtentionConfigRequest
            {
                MallID = request.MallID
            });
            if (configRes.Code == 1)
            {
                var callback = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Success_Callback")?.ConfigValue ?? "";
                var errMsg = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Fail_Message")?.ConfigValue ?? response.Message;
                if (response.Code != 1)
                {
                    response.Message = errMsg;
                }
                else
                {
                    response.Data.CallBack = callback;
                }
            }

            return response;
        }

        /// <summary>
        /// 购阿购扫码积分定制
        /// 标准【使用新版接口[shopcodeus]】
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cardInfo"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<PointResponseModel>> GAGPosBonusVersionUS(PointRequest request, MallCardCModel cardInfo)
        {
            var response = new ContractModel.ResponseModel<PointResponseModel>();
            try
            {
                var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "GetGAGMemberTradeSku",
                    Args = new List<string> { request.FN }
                })).ConfigureAwait(false);
                if (result.Code == -1)
                {
                    // 失败
                    response.Code = 0;
                    response.Message = result.Message;
                    return response;
                }
                if (result.Code != 1)
                {
                    // 失败
                    response.Code = -2;
                    response.Message = "二维码有误，请到服务台进行人工积分";
                    return response;
                }
                var mallExtentionConfig = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest()
                {
                    MallID = request.MallID,
                    ConfigKey = "GAG_ChannelType"
                });
                if (mallExtentionConfig.Code != 1)
                {
                    response.Code = mallExtentionConfig.Code;
                    response.Message = mallExtentionConfig.Message;
                    return response;
                }

                // 购阿购
                var resObj = JsonConvert.DeserializeObject<GAGInterFaceEntity<GAGBillEntityDetails>>(result.Data);

                var store = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "GetGAGStoreSingleRelation",
                    Args = new List<string> { resObj.data.shopEntityId, mallExtentionConfig.Data.ConfigValue }
                })).ConfigureAwait(false);
                if (store.Code != 1)
                {
                    response.Code = store.Code;
                    response.Message = store.Message;
                    return response;
                }

                var storeSingle = JsonConvert.DeserializeObject<GAGInterFaceEntity<StoreSingleEntity>>(store.Data);

                if (resObj.rescode == "OPEN_SUCCESS")
                {
                    var tradeTime = resObj.data.saleTime.TimeStampToDateTime();
                    ///查询扫码积分有效期
                    var consumeConfig = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeConfigAsync(new GetConsumeConfigRequest()
                    {
                        MallID = request.MallID
                    });
                    if (consumeConfig.Code == 1)
                    {
                        //判断是否在有效期内
                        var day = consumeConfig.Data.ConsumeDay;
                        if (tradeTime.AddDays(day) < DateTime.Now)
                        {
                            response.Code = 0;
                            response.Message = "已过期";
                            return response;
                        }
                    }
                    // 查询第三方商户编码
                    var param = new ConsumeRequest
                    {
                        Amount = resObj.data.receivableAmount.ToDouble(),
                        MallID = request.MallID,
                        OpreateUserID = cardInfo.UID,
                        UserID = cardInfo.UID,
                        TradeTime = tradeTime,
                        TradeSerialNo = resObj.data.billSerialNumber,
                        Other = resObj.data.id,
                        //TradeNO = resObj.data.billSerialNumber,
                        //ShopCode = storeSingle.data.merchantCode,
                        ShopID = (long)storeSingle.data.merchantCode.ToDouble(),
                        Channel = 4,
                        DeviceID = resObj.data.deskNo,
                        BonusChannel = ClientUser.Enum.ConsBonusOrigin.BigPos,
                    };
                    // 扫码积分（走用户中心）
                    var bonusRel = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(param);
                    if (bonusRel.Code == 1)
                    {
                        response.Data = new PointResponseModel
                        {
                            Bonus = bonusRel.Data.Bonus,
                            CurrentBonus = bonusRel.Data.CurBonus
                        };
                    }
                    else if (bonusRel.Code == 3 || bonusRel.Code == 8)
                    {
                        response.Code = -1;
                        response.Message = "该小票已经被扫过了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                    }
                    else if (bonusRel.Code == 7)
                    {
                        response.Code = 0;
                        response.Message = bonusRel.Message;
                    }
                    else
                    {
                        response.Code = 0;
                        response.Message = bonusRel.Message;
                    }
                }
                else
                {
                    response.Code = 0;
                    response.Message = "扫码积分失败，如有疑问请拨打客服电话，或移步客服台进行咨询";
                }
            }
            catch (Exception)
            {
                response.Code = 0;
                response.Message = "很抱歉，服务器开小差了，请稍后再试";
            }
            // 查询回调地址
            var configRes = await MallExtentionConfigService.GetMallExtentionConfigList(new MallExtentionConfigRequest
            {
                MallID = request.MallID
            });
            if (configRes.Code == 1)
            {
                var callback = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Success_Callback")?.ConfigValue ?? "";
                var errMsg = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Fail_Message")?.ConfigValue ?? response.Message;
                if (response.Code != 1)
                {
                    response.Message = errMsg;
                }
                else
                {
                    response.Data.CallBack = callback;
                }
            }

            return response;
        }

        /// <summary>
        /// 天汇IGC 云盒扫码积分
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cardInfo"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<PointResponseModel>> CloudboxPosBonus(PointRequest request, MallCardCModel cardInfo)
        {
            var response = new ContractModel.ResponseModel<PointResponseModel>();
            try
            {
                var Ticketresult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "CloudTicketInquiry",
                    Args = new List<string> { request.FN }
                })).ConfigureAwait(false);
                if (Ticketresult.Code == -1)
                {
                    // 失败
                    response.Code = 0;
                    response.Message = Ticketresult.Message;
                    return response;
                }
                if (Ticketresult.Code != 1)
                {
                    // 失败
                    response.Code = -2;
                    response.Message = Ticketresult.Message;
                    return response;
                }

                // 购阿购
                var resObj = JsonConvert.DeserializeObject<CloudTicketResult>(Ticketresult.Data);

                if (resObj.returnCode == "0")
                {
                    var ticketEntity = resObj.data.FirstOrDefault();
                    var tradeTime = ticketEntity.graspingTime.StrToDateTime("yyyy-MM-dd HH:mm:ss");
                    ///查询扫码积分有效期
                    var consumeConfig = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeConfigAsync(new GetConsumeConfigRequest()
                    {
                        MallID = request.MallID
                    });
                    if (consumeConfig.Code == 1)
                    {
                        //判断是否在有效期内
                        var day = consumeConfig.Data.ConsumeDay;
                        if (tradeTime.AddDays(day) < DateTime.Now)
                        {
                            response.Code = 0;
                            response.Message = "已过期";
                            return response;
                        }
                    }
                    // 查询第三方商户编码
                    var param = new ConsumeRequest
                    {
                        Amount = ticketEntity.totalPrice.ToDouble(),
                        MallID = request.MallID,
                        OpreateUserID = cardInfo.UID,
                        UserID = cardInfo.UID,
                        TradeTime = tradeTime,
                        TradeSerialNo = ticketEntity.receiptNum,
                        //TradeNO = ticketEntity.receiptNum,
                        ShopID = ticketEntity.shopCode.ToLong(),
                        Channel = 4,
                        DeviceID = ticketEntity.equipmentId,
                        BonusChannel = ClientUser.Enum.ConsBonusOrigin.BigPos,
                    };
                    // 扫码积分（走用户中心）
                    var bonusRel = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(param);
                    if (bonusRel.Code == 1)
                    {
                        response.Data = new PointResponseModel
                        {
                            Bonus = bonusRel.Data.Bonus,
                            CurrentBonus = bonusRel.Data.CurBonus
                        };
                    }
                    else if (bonusRel.Code == 3 || bonusRel.Code == 8)
                    {
                        response.Code = -1;
                        response.Message = "该小票已经被扫过了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                    }
                    else if (bonusRel.Code == 7)
                    {
                        response.Code = 0;
                        response.Message = bonusRel.Message;
                    }
                    else
                    {
                        response.Code = 0;
                        response.Message = bonusRel.Message;
                    }
                }
                else
                {
                    response.Code = 0;
                    response.Message = resObj.message.IsNullOrWhiteSpace() ? "扫码积分失败，如有疑问请拨打客服电话，或移步客服台进行咨询" : resObj.message;
                }
            }
            catch (Exception)
            {
                response.Code = 0;
                response.Message = "很抱歉，服务器开小差了，请稍后再试";
            }
            // 查询回调地址
            var configRes = await MallExtentionConfigService.GetMallExtentionConfigList(new MallExtentionConfigRequest
            {
                MallID = request.MallID
            });
            if (configRes.Code == 1)
            {
                var callback = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Success_Callback")?.ConfigValue ?? "";
                var errMsg = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Fail_Message")?.ConfigValue ?? response.Message;
                if (response.Code != 1)
                {
                    response.Message = errMsg;
                }
                else
                {
                    response.Data.CallBack = callback;
                }
            }

            return response;
        }

        /// <summary>
        /// 厦门SM商业城 扫码积分
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cardInfo"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<PointResponseModel>> XiaMenSm_PosBonus(PointRequest request, MallCardCModel cardInfo)
        {
            var response = new ContractModel.ResponseModel<PointResponseModel>();
            try
            {
                var Ticketresult = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "GetConsumeTradeInfo",
                    Args = new List<string> { request.FN, cardInfo.Mobile, request.Other }
                })).ConfigureAwait(false);
                if (Ticketresult.Code == -1)
                {
                    // 失败
                    response.Code = 0;
                    response.Message = Ticketresult.Message;
                    return response;
                }
                if (Ticketresult.Code != 1)
                {
                    // 失败
                    response.Code = -2;
                    response.Message = Ticketresult.Message;
                    return response;
                }

                var resObj = Ticketresult.Data.Split(',');
                //0|ShopCode 1|金额 2|交易日期 3|流水号 4|POS
                if (resObj != null && resObj.Any())
                {
                    bool isDevShopID = false;//是否启用 DevShopID
                    bool isTradeTimeOneDay = false;//是否启用 扫码积分有效期为1天
                    int tradeTimeDays = 1;//扫码积分有效期天数
                    var mallExtention = await MallExtentionConfigService.GetMallExtentionConfigHasCache(new MallExtentionConfigRequest()
                    {
                        MallID = request.MallID,
                        ConfigKey = "smScanCode_Extention"
                    });
                    if (mallExtention.Code == 1 && mallExtention.Data != null)
                    {
                        var smScanCode = mallExtention.Data.ConfigValue.ToJsonObject<SmScanCodeExtention>();
                        isDevShopID = smScanCode.isDevShopID;
                        isTradeTimeOneDay = smScanCode.isTradeTimeOneDay;
                        tradeTimeDays = smScanCode.tradeTimeDays;
                    }
                    // 交易时间
                    var tradeTime = resObj[2].StrToDateTime("yyyy-MM-dd HH:mm:ss");
                    ///查询扫码积分有效期
                    var consumeConfig = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeConfigAsync(new GetConsumeConfigRequest()
                    {
                        MallID = request.MallID
                    });
                    if (consumeConfig.Code == 1)
                    {
                        //判断是否在有效期内
                        var day = consumeConfig.Data.ConsumeDay;
                        if (isTradeTimeOneDay)
                        {
                            day = tradeTimeDays;
                        }
                        if (tradeTime.AddDays(day) < DateTime.Now)
                        {
                            response.Code = 0;
                            if (isTradeTimeOneDay)
                            {
                                response.Message = "该小票已超过可积分时间了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                            }
                            else
                            {
                                response.Message = "已过期";
                            }
                            return response;
                        }
                    }

                    var param = new ConsumeRequest
                    {
                        Amount = resObj[1].ToDouble() / 100,
                        MallID = request.MallID,
                        OpreateUserID = cardInfo.UID,
                        UserID = cardInfo.UID,
                        TradeTime = tradeTime,
                        TradeSerialNo = resObj[3],
                        DeviceID = resObj[4],
                        Channel = 4,
                        BonusChannel = ClientUser.Enum.ConsBonusOrigin.BigPos,
                    };
                    if (isDevShopID)
                    {
                        // 查询Dev shopID
                        var shopID = await thirdPartyShopCodeRepo.GetShopIDByThirdPartyCode(request.MallID, resObj[0]);
                        if (shopID > 0)
                        {
                            param.ShopID = shopID;
                        }
                    }
                    else
                    {
                        param.ShopCode = resObj[0];
                    }
                    // 扫码积分（走用户中心）
                    var bonusRel = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(param);
                    if (bonusRel.Code == 1)
                    {
                        response.Data = new PointResponseModel
                        {
                            Bonus = bonusRel.Data.Bonus,
                            CurrentBonus = bonusRel.Data.CurBonus
                        };
                    }
                    else if (bonusRel.Code == 3)
                    {
                        response.Code = -1;
                        response.Message = "您已扫码成功，请至积分明细中查看。";
                    }
                    else if (bonusRel.Code == 8)
                    {
                        response.Code = -1;
                        response.Message = "该小票已被他人扫过，请联系客服。";
                    }
                    else if (bonusRel.Code == 7)
                    {
                        response.Code = 0;
                        response.Message = bonusRel.Message;
                    }
                    else
                    {
                        response.Code = 0;
                        response.Message = bonusRel.Message;
                    }
                }
                else
                {
                    response.Code = 0;
                    response.Message = "扫码积分失败，如有疑问请拨打客服电话，或移步客服台进行咨询";
                }
            }
            catch (Exception)
            {
                response.Code = 0;
                response.Message = "很抱歉，服务器开小差了，请稍后再试";
            }
            // 查询回调地址
            var configRes = await MallExtentionConfigService.GetMallExtentionConfigList(new MallExtentionConfigRequest
            {
                MallID = request.MallID
            });
            if (configRes.Code == 1)
            {
                var callback = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Success_Callback")?.ConfigValue ?? "";
                var errMsg = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Fail_Message")?.ConfigValue ?? response.Message;
                if (response.Code != 1)
                {
                    response.Message = errMsg;
                }
                else
                {
                    response.Data.CallBack = callback;
                }
            }

            return response;
        }


        public async Task<ContractModel.ResponseModel<PointResponseModel>> GAGPosBonus_LD(PointRequest request, MallCardCModel cardInfo)
        {
            var response = new ContractModel.ResponseModel<PointResponseModel>();
            try
            {
                var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,//
                    Method = "GetGAGMemberTrade",
                    Args = new List<string> { request.FN }
                })).ConfigureAwait(false);
                if (result.Code == -1)
                {
                    // 失败
                    response.Code = 0;
                    response.Message = result.Message;
                    return response;
                }
                if (result.Code != 1)
                {
                    // 失败
                    response.Code = -2;
                    response.Message = "二维码有误，请到服务台进行人工积分";
                    return response;
                }
                // 购阿购
                var resObj = JsonConvert.DeserializeObject<GAGTradeRes>(result.Data);
                if (resObj.rescode == "OPEN_SUCCESS")
                {
                    var tradeTime = DateTime.Now;
                    DateTime.TryParseExact(resObj.saleTime, "yyyyMMddHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out tradeTime);
                    // 商户编号
                    long shopID = 0;
                    long.TryParse(resObj.merchantCode, out shopID);
                    if (shopID == 0)
                    {
                        response.Code = 0;
                        response.Message = "无效的商户配置,请检查";
                        return response;
                    }

                    // 扫码积分（走用户中心）
                    var bonusRel = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(new Consume.Service.ContractModel.ConsumeRequest
                    {
                        Amount = Convert.ToDouble(resObj.amount),
                        MallID = request.MallID,
                        OpreateUserID = cardInfo.UID,
                        UserID = cardInfo.UID,
                        TradeTime = tradeTime,
                        TradeSerialNo = resObj.billserialnumber,
                        //TradeNO = resObj.billserialnumber,
                        //ShopCode = resObj.merchantCode,
                        ShopID = shopID,
                        Channel = 4,
                        BonusChannel = ClientUser.Enum.ConsBonusOrigin.BigPos
                    });
                    if (bonusRel.Code == 1)
                    {
                        response.Data = new PointResponseModel
                        {
                            Bonus = bonusRel.Data.Bonus,
                            CurrentBonus = bonusRel.Data.CurBonus
                        };
                    }
                    else if (bonusRel.Code == 3 || bonusRel.Code == 8)
                    {
                        response.Code = -1;
                        response.Message = "该小票已经被扫过了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                    }
                    else if (bonusRel.Code == 7)
                    {
                        response.Code = 0;
                        response.Message = bonusRel.Message;
                    }
                    else
                    {
                        response.Code = 0;
                        response.Message = bonusRel.Message;
                    }
                }
                else
                {
                    response.Code = 0;
                    response.Message = "扫码积分失败，如有疑问请拨打客服电话，或移步客服台进行咨询";
                }
            }
            catch (Exception)
            {
                response.Code = 0;
                response.Message = "很抱歉，服务器开小差了，请稍后再试";
            }
            return response;
        }

        /// <summary>
        /// 深圳万象城扫码积分定制
        /// </summary>
        /// <param name="request"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<PointResponseModel>> SzWxcPosBonus(PointRequest request, MallCardCModel cardInfo)
        {
            request.FN = System.Web.HttpUtility.UrlDecode(request.FN, System.Text.Encoding.UTF8);
            request.FN = request.FN.Replace(" ", "+");
            var err = "";
            var deDatas = EncryptedCode("wanxiang", request.FN, '|', out err);
            if (deDatas.Length != 6 && deDatas.Length != 7)
            {
                return new ContractModel.ResponseModel<PointResponseModel>
                {
                    Code = 0,
                    Message = "二维码格式不正确"
                };
            }
            //消费日期
            string txDate = DateTime.ParseExact(deDatas[0], "yyyyMMdd", System.Globalization.CultureInfo.CurrentCulture).ToString("yyyy-MM-dd");
            //消费时间
            DateTime txTime = DateTime.ParseExact(deDatas[0] + deDatas[1], "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture);
            //店铺编号
            string storeCode = deDatas[2];
            //pos机号
            string posNo = deDatas[3];
            //票据流水号
            string serialNo = deDatas[4];
            //消费金额
            double amount = double.Parse(deDatas[5]);

            if (DateTime.Parse(txDate) < DateTime.Parse(DateTime.Now.AddDays(-7).ToString("yyyy-MM-dd 00:00:00")))
            {
                return new ContractModel.ResponseModel<PointResponseModel>
                {
                    Code = 0,
                    Message = "小票只在七日内有效,无法自助积分"
                };
            }
            var response = new ContractModel.ResponseModel<PointResponseModel>();
            if (deDatas.Length == 7 && deDatas[6].Contains("im"))
            {
                serialNo = serialNo + "#im";
            }
            // 扫码积分（走用户中心）
            try
            {
                var bonusRel = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(new Consume.Service.ContractModel.ConsumeRequest
                {
                    Amount = amount,
                    MallID = request.MallID,
                    OpreateUserID = cardInfo.UID,
                    UserID = cardInfo.UID,
                    TradeTime = txTime,
                    TradeSerialNo = serialNo,
                    //TradeNO = serialNo,
                    ShopCode = storeCode,
                    DeviceID = posNo,
                    //ShopID = shopID,
                    Channel = 4,
                    BonusChannel = ClientUser.Enum.ConsBonusOrigin.BigPos
                });
                if (bonusRel.Code == 1)
                {
                    response.Data = new PointResponseModel
                    {
                        Bonus = bonusRel.Data.Bonus,
                        CurrentBonus = bonusRel.Data.CurBonus
                    };
                }
                else if (bonusRel.Code == 3 || bonusRel.Code == 8)
                {
                    response.Code = -1;
                    response.Message = "该小票已经被扫过了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                }
                else
                {
                    response.Code = 0;
                    response.Message = bonusRel.Message;
                }
            }
            catch (Exception)
            {
                response.Code = 0;
                response.Message = "很抱歉，服务器开小差了，请稍后再试";
            }
            return response;
        }


        /// <summary>
        /// 扫码详情
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        public async Task<TradeBonusResponse> QueryTradeBonus(TradeBonusRequest request, long uID)
        {
            var response = new TradeBonusResponse();
            var record = await tradeRecordRepo.GetAsync(e => e.MallID == request.MallID && e.ID == request.RID && e.UID == uID);
            if (record == null)
            {
                response.Code = 0;
                response.Message = "扫码记录不存在";
                return response;
            }
            if (record.Status == Enum.XC.TradeRecordStatus.Doing)
            {
                response.Message = "我们将在3个工作日内帮您完成积分，在此期间请您保留小票以便核对";
            }
            else if (record.Status == Enum.XC.TradeRecordStatus.Fail)
            {
                response.Message = "扫码积分失败，如有疑问请拨打客服电话，或移步客服台进行咨询";
            }
            response.Data = new QueryTradeModel
            {
                ID = record.ID,
                Amount = record.Amount,
                Status = (int)record.Status,
                Bonus = record.Bonus,
                CreateTime = record.CreateTime,
                ShopCode = record.ShopCode,
                ShopName = record.ShopName,
                TicketNumber = record.TicketNumber,
                TradeTime = record.TradeTime
            };
            return response;
        }

        /// <summary>
        /// 扫码列表
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        public async Task<TradeBonusListResponse> QueryTradeBonusList(TradeBonusListRequest request, long uID)
        {
            var response = new TradeBonusListResponse();
            var records = await tradeRecordRepo.GetListAsync(Builders<TradeRecord>.Filter
                .Where(e => e.MallID == request.MallID && e.UID == uID), sort: Builders<TradeRecord>.Sort.Descending(e => e.ID), limit: request.PageSize, skip: (request.PageIndex - 1) * request.PageSize);

            response.Data = records.Select(e => new QueryTradeModel
            {
                ID = e.ID,
                Amount = e.Amount,
                Status = (int)e.Status,
                Bonus = e.Bonus,
                CreateTime = e.CreateTime,
                ShopCode = e.ShopCode,
                ShopName = e.ShopName,
                TicketNumber = e.TicketNumber,
                TradeTime = e.TradeTime
            }).ToList();
            return response;
        }

        #region 成都大悦城扫码积分
        /// <summary>
        /// 成都大悦城扫码积分
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cardInfo"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<PointResponseModel>> CdDycPosBonus(PointRequest request, MallCardCModel cardInfo)
        {
            //request.FN = System.Web.HttpUtility.UrlDecode(request.FN, System.Text.Encoding.UTF8);
            //request.FN = request.FN.Replace(" ", "+");
            var dedata = Des64Decrypt(request.FN, "20160410");
            if (string.IsNullOrEmpty(dedata))
            {
                request.FN = System.Web.HttpUtility.UrlDecode(request.FN, System.Text.Encoding.UTF8);
                request.FN = request.FN.Replace(" ", "+");
                dedata = Des64Decrypt(request.FN, "20160410");
            }
            if (string.IsNullOrEmpty(dedata) || !dedata.StartsWith("kc"))
            {
                return new ContractModel.ResponseModel<PointResponseModel>
                {
                    Code = 0,
                    Message = "二维码格式不正确"
                };
            }
            string[] deDatas = dedata.Split(',');
            //if (deDatas.Length != 6)
            //{
            //    return new ContractModel.ResponseModel<PointResponseModel>
            //    {
            //        Code = 0,
            //        Message = "二维码格式不正确"
            //    };

            //}
            //if (deDatas[5].StartsWith("1"))
            //{
            //    return new ContractModel.ResponseModel<PointResponseModel>
            //    {
            //        Code = 0,
            //        Message = "该小票已积过分了"
            //    };
            //}
            //消费日期
            string txDate = DateTime.ParseExact(deDatas[3].Substring(0, 8), "yyyyMMdd", System.Globalization.CultureInfo.CurrentCulture).ToString("yyyy-MM-dd");
            //消费时间
            DateTime txTime = DateTime.ParseExact(deDatas[3], "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture);
            //店铺编号
            string storeCode = deDatas[1];
            //pos机号
            string posNo = "";
            //票据流水号
            string serialNo = deDatas[4];
            //消费金额
            double amount = double.Parse(deDatas[2]) / 100;
            var response = new ContractModel.ResponseModel<PointResponseModel>();
            // 扫码积分（走用户中心）
            try
            {
                var bonusRel = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(new Consume.Service.ContractModel.ConsumeRequest
                {
                    Amount = amount,
                    MallID = request.MallID,
                    OpreateUserID = cardInfo.UID,
                    UserID = cardInfo.UID,
                    TradeTime = txTime,
                    TradeSerialNo = serialNo,
                    //TradeNO = serialNo,
                    ShopCode = storeCode,
                    DeviceID = posNo,
                    //ShopID = shopID,
                    Channel = 4,
                    BonusChannel = ClientUser.Enum.ConsBonusOrigin.BigPos
                });
                if (bonusRel.Code == 1)
                {
                    response.Data = new PointResponseModel
                    {
                        Bonus = bonusRel.Data.Bonus,
                        CurrentBonus = bonusRel.Data.CurBonus
                    };
                }
                else if (bonusRel.Code == 3 || bonusRel.Code == 8)
                {
                    response.Code = -1;
                    response.Message = "该小票已经被扫过了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                }
                else
                {
                    response.Code = 0;
                    response.Message = bonusRel.Message;
                }
            }
            catch (Exception)
            {
                response.Code = 0;
                response.Message = "很抱歉，服务器开小差了，请稍后再试";
            }
            return response;
        }
        #endregion

        #region DES解密
        /// <summary>
        /// DES解二维码
        /// </summary>
        /// <param name="key">双方约定的key</param>
        /// <param name="code">加密串</param>
        /// <param name="split">分隔符</param>
        /// <param name="len">二维码数据长度</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public string[] EncryptedCode(string key, string code, char split, out string err, System.Security.Cryptography.PaddingMode mode = System.Security.Cryptography.PaddingMode.Zeros)
        {
            err = "";
            string des64Key = key;
            string decryptedStr = Des64Decrypt(code, des64Key, mode);
            decryptedStr = decryptedStr.Replace("\0", "");

            if (string.IsNullOrEmpty(decryptedStr))
            {
                err = "二维码格式错误,无法自助积分";
            }
            return decryptedStr.Split(split);
        }

        /// <summary>
        /// des64解密
        /// </summary>
        /// <param name="message">密文</param>
        /// <param name="key">密钥(8位长度的字符串)</param>
        /// <returns>明文</returns>
        public string Des64Decrypt(string message, string key, PaddingMode paddingMode = PaddingMode.Zeros)
        {
            try
            {
                byte[] data = Convert.FromBase64String(message);
                byte[] bKey = Encoding.Default.GetBytes(key.Substring(0, 8));
                byte[] bIV = bKey;
                DESCryptoServiceProvider desc = new DESCryptoServiceProvider();
                desc.Mode = CipherMode.ECB;//兼容其他语言的Des加密算法,这两行很重要,不加则会解密出错
                desc.Padding = paddingMode;//自动补0  
                MemoryStream mStream = new MemoryStream();
                CryptoStream cStream = new CryptoStream(mStream, desc.CreateDecryptor(bKey, bIV), CryptoStreamMode.Write);
                cStream.Write(data, 0, data.Length);
                cStream.FlushFinalBlock();
                byte[] result = mStream.ToArray();
                return Encoding.Default.GetString(result, 0, result.Length);
            }
            catch (Exception)
            {
                return "";
            }
        }
        #endregion

        #region 购阿购消费清单
        public async Task<ContractModel.ResponseModel<string>> GAGPosTrade_Url(string base_url, PointRequest request)
        {
            var response = new ContractModel.ResponseModel<string>();
            try
            {
                var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,//
                    Method = "GetGAGMemberTrade",
                    Args = new List<string> { request.FN }
                })).ConfigureAwait(false);
                if (result.Code == -1)
                {
                    // 失败
                    response.Code = 0;
                    response.Message = result.Message;
                    return response;
                }
                if (result.Code != 1)
                {
                    // 失败
                    response.Code = -2;
                    response.Message = "二维码有误，请到服务台进行人工积分";
                    return response;
                }
                // 购阿购
                var resObj = JsonConvert.DeserializeObject<GAGTradeRes>(result.Data);
                if (resObj.rescode == "OPEN_SUCCESS")
                {
                    var tradeTime = DateTime.Now;
                    DateTime.TryParseExact(resObj.saleTime, "yyyyMMddHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out tradeTime);

                    #region 生成猫酷格式二维码链接
                    var keyConfigs = await MallExtentionConfigService.GetMallExtentionConfigList(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest
                    {
                        MallID = request.MallID
                    });
                    if (keyConfigs.Code != 1 || keyConfigs.Data.Count == 0)
                    {
                        return new Service.ContractModel.ResponseModel<string> { Code = 0, Message = "Pos公钥或私钥未配置" };
                    }

                    //获取公钥配置
                    var publicKeyConfig = keyConfigs.Data.FirstOrDefault(cfg => cfg.ConfigKey == "PosPublicKey");
                    //获取私钥配置
                    var privateKeyConfig = keyConfigs.Data.FirstOrDefault(cfg => cfg.ConfigKey == "PosPrivateKey");
                    if (publicKeyConfig == null || privateKeyConfig == null)
                    {
                        return new Service.ContractModel.ResponseModel<string> { Code = 0, Message = "Pos公钥或私钥未配置" };
                    }

                    //公钥(由猫酷分配)
                    string publicKey = publicKeyConfig.ConfigValue;
                    //私钥(由猫酷分配)
                    string privateKey = privateKeyConfig.ConfigValue;
                    //商场ID
                    long a = request.MallID;
                    //商户ID
                    long b = 0;
                    //POSID(Pos盒子唯一ID)
                    string c = string.Empty;
                    //消费金额
                    decimal d = Convert.ToDecimal(resObj.amount);
                    //消费时间 exg:2017-06-02 13:54:10
                    string e = tradeTime.ToString("yyyyMMddHHmmss");
                    //流水号
                    string f = resObj.billserialnumber;
                    //商户编号
                    string g = resObj.merchantCode;
                    //参数
                    string param = string.Format("?a={0}&b={1}&c={2}&d={3}&e={4}&f={5}&g={6}&h={7}", a, b, c, d, e, f, g, publicKey);
                    //加密Key
                    string key1 = string.Empty;
                    //判断POSID是否为空，并生成加密后的Key
                    if (string.IsNullOrWhiteSpace(c))
                    {
                        //POSID为空，对私钥进行32位大写的MD5加密
                        key1 = Mc.Web.Util.EncryptHelper.MD5EncryptTo32(privateKey);
                    }
                    else
                    {
                        //POSID不为空，对私钥进行16位大写的MD5加密，对POSID进行16位大写的MD5加密
                        key1 = Mc.Web.Util.EncryptHelper.MD5EncryptTo16(privateKey) + Mc.Web.Util.EncryptHelper.MD5EncryptTo16(c);
                    }
                    //对数据进行加密
                    string sign = Mc.Web.Util.EncryptHelper.DesEncrypt(param, key1);
                    //生成签名
                    sign = Mc.Web.Util.EncryptHelper.MD5EncryptTo16(sign);
                    var url = string.Format(base_url + "?a={0}&b={1}&c={2}&d={3}&e={4}&f={5}&g={6}&h={7}&s={8}", a, b, c, d, e, f, g, publicKey, sign);
                    return new ContractModel.ResponseModel<string>
                    {
                        Data = url
                    };
                }
                #endregion
                else
                {
                    response.Code = 0;
                    response.Message = "扫码积分失败，如有疑问请拨打客服电话，或移步客服台进行咨询";
                }
            }
            catch (Exception)
            {
                response.Code = 0;
                response.Message = "很抱歉，服务器开小差了，请稍后再试";
            }
            return response;
        }
        #endregion

        #region 购阿购消费
        public async Task<TradeRecordResponse> TradeRecord(QueryTradeRequest request, long uID)
        {

            var response = new TradeRecordResponse();
            // 校验
            var isExist = await tradeRecordRepo.ExistsAsync(e => e.MallID == request.MallID && e.TradeNo == request.TradeNo
                && e.Status != Enum.XC.TradeRecordStatus.Fail && e.Status != Enum.XC.TradeRecordStatus.Timeout);
            if (isExist)
            {
                response.Code = -1;
                response.Message = "该小票已经被扫过了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                return response;
            }

            TradeRecordModel tradeRecord = null;
            // 会员信息数据
            try
            {
                var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "GetGAGMemberTrade",
                    Args = new List<string> { request.TradeNo }
                })).ConfigureAwait(false);
                if (result.Code != 1)
                {
                    // 失败
                    response.Code = -2;
                    response.Message = "二维码有误，请到服务台进行人工积分";
                    return response;
                }
                // 购阿购
                var resObj = JsonConvert.DeserializeObject<GAGTradeRes>(result.Data);
                if (resObj.rescode == "OPEN_SUCCESS")
                {
                    var tradeTime = DateTime.Now;
                    DateTime.TryParseExact(resObj.saleTime, "yyyyMMddHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out tradeTime);
                    //tradeTime = tradeTime.AddHours(8);
                    tradeRecord = new TradeRecordModel
                    {
                        Amount = Convert.ToDouble(resObj.amount),
                        BillType = request.BillType,
                        MallID = request.MallID,
                        ShopCode = resObj.merchantCode,
                        ShopName = resObj.merchantName,
                        TradeNo = request.TradeNo,
                        TicketNumber = resObj.billserialnumber,
                        TradeTime = tradeTime,
                        UID = uID,
                        PosID = resObj.deskno,
                    };
                    response.Data = tradeRecord;
                    return response;
                }
                else
                {
                    response.Code = 0;
                    response.Message = resObj.resmsg;
                    return response;
                }
            }
            catch (Exception)
            {
                response.Code = 0;
                response.Message = "很抱歉，服务器开小差了，请稍后再试";
                return response;
            }

        }
        #endregion

        #region 海鼎扫码积分
        public async Task<ContractModel.ResponseModel<PointResponseModel>> HdPosBonus(PointRequest request, MallCardCModel cardInfo)
        {
            var response = new ContractModel.ResponseModel<PointResponseModel>();
            // 查询附加参数配置
            var configRes = await MallExtentionConfigService.GetMallExtentionConfigList(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                MallID = request.MallID
            });
            try
            {
                var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,//
                    Method = "GetHDMemberTrade",
                    Args = new List<string> { request.FN }
                })).ConfigureAwait(false);
                if (result.Code == -1)
                {
                    // 失败
                    response.Code = 0;
                    response.Message = result.Message;
                    return response;
                }
                if (result.Code != 1)
                {
                    // 失败
                    response.Code = -2;
                    response.Message = "二维码有误，请到服务台进行人工积分";
                    return response;
                }
                var resObj = JsonConvert.DeserializeObject<YDGHDTradeRes>(result.Data);
                if (resObj.result != 0)
                {
                    // 失败
                    response.Code = -2;
                    response.Message = "二维码有误，请到服务台进行人工积分";
                    return response;
                }
                if (resObj.result == 0)
                {
                    var consumeConfig = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeConfigAsync(new GetConsumeConfigRequest()
                    {
                        MallID = request.MallID
                    });
                    if (consumeConfig.Code == 1)
                    {
                        //判断是否在有效期内
                        var day = consumeConfig.Data.ConsumeDay;
                        if (resObj.data.tradeTime.AddDays(day) < DateTime.Now)
                        {
                            response.Code = 0;
                            response.Message = "已过期";
                            return response;
                        }
                    }
                    var customDesc = "";
                    if (configRes.Code == 1)
                    {
                        customDesc = configRes.Data.FirstOrDefault(e => e.ConfigKey == "HD_QrCode_Desc")?.ConfigValue ?? "";
                    }
                    // 扫码积分（走用户中心）
                    var bonusRel = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(new Consume.Service.ContractModel.ConsumeRequest
                    {
                        Amount = Convert.ToDouble(resObj.data.realAmt),
                        MallID = request.MallID,
                        OpreateUserID = cardInfo.UID,
                        UserID = cardInfo.UID,
                        TradeTime = resObj.data.tradeTime,
                        TradeSerialNo = resObj.data.flowNo,
                        //TradeNO = resObj.data.flowNo,
                        ShopCode = resObj.data.tenant,
                        Channel = 4,
                        DeviceID = resObj.data.posNo,
                        BonusChannel = ClientUser.Enum.ConsBonusOrigin.BigPos,
                        Desc = customDesc
                    });
                    if (bonusRel.Code == 1)
                    {
                        response.Data = new PointResponseModel
                        {
                            Bonus = bonusRel.Data.Bonus,
                            CurrentBonus = bonusRel.Data.CurBonus
                        };
                    }
                    else if (bonusRel.Code == 3 || bonusRel.Code == 8)
                    {
                        response.Code = -1;
                        response.Message = "该小票已经被扫过了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                    }
                    else if (bonusRel.Code == 7)
                    {
                        response.Code = 0;
                        response.Message = bonusRel.Message;
                    }
                    else
                    {
                        response.Code = 0;
                        response.Message = bonusRel.Message;
                    }
                }
                else
                {
                    response.Code = 0;
                    response.Message = "扫码积分失败，如有疑问请拨打客服电话，或移步客服台进行咨询";
                }
            }
            catch (Exception)
            {
                response.Code = 0;
                response.Message = "很抱歉，服务器开小差了，请稍后再试";
            }
            // 查询附加参数配置
            if (configRes.Code == 1)
            {
                var callback = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Success_Callback")?.ConfigValue ?? "";
                var errMsg = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Fail_Message")?.ConfigValue ?? response.Message;
                if (response.Code != 1)
                {
                    response.Message = errMsg;
                }
                else
                {
                    response.Data.CallBack = callback;
                }
            }

            return response;
        }
        #endregion

        #region 悦云扫码积分
        /// <summary>
        /// 悦云扫码积分
        /// 昆明大悦城[10911]
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mallCard"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<PointResponseModel>> YYPosBonus(PointRequest request, MallCardCModel mallCard)
        {
            var response = new ContractModel.ResponseModel<PointResponseModel>();
            try
            {
                var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "GetYYMemberTrade",
                    Args = new List<string> { request.FN }
                })).ConfigureAwait(false);
                if (result.Code == -1)
                {
                    // 失败
                    response.Code = 0;
                    response.Message = result.Message;
                    return response;
                }
                if (result.Code != 1)
                {
                    // 失败
                    response.Code = -2;
                    response.Message = "二维码有误，请到服务台进行人工积分";
                    return response;
                }
                var resObj = JsonConvert.DeserializeObject<YYTradeModel>(result.Data);
                if (resObj == null)
                {
                    // 失败
                    response.Code = -2;
                    response.Message = "二维码有误，请到服务台进行人工积分";
                    return response;
                }
                var amt = resObj.settle_fee;
                List<string> codes = new List<string>() { "KMYHQ" };
                var mallExtentionConfig = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                {
                    MallID = request.MallID,
                    ConfigKey = "ScanCodeBonusExtention"
                });
                if (mallExtentionConfig.Code == 1 && mallExtentionConfig.Data != null)
                {
                    codes = mallExtentionConfig.Data.ConfigValue.ToJsonObject<List<string>>();
                }
                if (resObj.payment.Any())
                {
                    var coupon_feesum = resObj.payment.Where(s => codes.Contains(s.code)).Sum(s => s.settle_fee);
                    amt -= coupon_feesum;
                }
                var tradeTime = resObj.order_time;
                // 扫码积分（走用户中心）
                var bonusRel = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(new Consume.Service.ContractModel.ConsumeRequest
                {
                    Amount = amt.ToDouble(),
                    MallID = request.MallID,
                    OpreateUserID = mallCard.UID,
                    UserID = mallCard.UID,
                    TradeTime = tradeTime,
                    TradeSerialNo = resObj.order_no,
                    //TradeNO = resObj.order_no,
                    ShopCode = resObj.store_id,
                    Channel = 4,
                    DeviceID = resObj.device_id,
                    BonusChannel = ClientUser.Enum.ConsBonusOrigin.BigPos
                });
                if (bonusRel.Code == 1)
                {
                    response.Data = new PointResponseModel
                    {
                        Bonus = bonusRel.Data.Bonus,
                        CurrentBonus = bonusRel.Data.CurBonus
                    };
                }
                else if (bonusRel.Code == 3 || bonusRel.Code == 8)
                {
                    response.Code = -1;
                    response.Message = "该小票已经被扫过了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                }
                else if (bonusRel.Code == 7)
                {
                    response.Code = 0;
                    response.Message = bonusRel.Message;
                }
                else
                {
                    response.Code = 0;
                    response.Message = bonusRel.Message;
                }

            }
            catch (Exception)
            {
                response.Code = 0;
                response.Message = "很抱歉，服务器开小差了，请稍后再试";
            }
            // 查询回调地址
            var configRes = await MallExtentionConfigService.GetMallExtentionConfigList(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                MallID = request.MallID
            });
            if (configRes.Code == 1)
            {
                var callback = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Success_Callback")?.ConfigValue ?? "";
                var errMsg = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Fail_Message")?.ConfigValue ?? response.Message;
                if (response.Code != 1)
                {
                    response.Message = errMsg;
                }
                else
                {
                    response.Data.CallBack = callback;
                }
            }
            return response;
        }
        #endregion

        #region 猫酷标准小票二维码解析-校验-积分流程
        /// <summary>
        /// 猫酷标准小票二维码解析-校验-积分流程
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        public static async Task<QueryTradeResponse> McPOSBonusRedeem(QueryTradeRequest request, long uID)
        {
            #region 会员校验
            // 会员信息
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = uID
            });
            if (cardRes.Code != 1)
            {
                return new QueryTradeResponse
                {
                    Code = 0,
                    Message = cardRes.Message
                };
            }
            var card = cardRes.Data;
            #endregion

            #region 解析小票信息及验证合法性(新版本小票)
            var privateKey = string.Empty;
            long shopID = 0;
            string[] datas = request.TradeNo.Split('|');
            if (datas.Length < 10)
            {
                return new QueryTradeResponse
                {
                    Code = 0,
                    Message = "获取小票信息失败"
                };
            }
            var sign16 = datas[0];
            var publicKey = datas[1];
            var shopID64 = datas[2];
            var posID = datas[3];
            var money = datas[4];
            var useTime64 = datas[5];
            var seralNum = datas[6];
            var shopCode = datas[7];
            var remark = datas[8];
            var devShopID = datas[9];
            if (shopID64 == "0")
            {
                shopID = 0;
            }
            else
            {
                shopID = DesUtil.Str64ToLong10(shopID64);
            }

            var amount = Convert.ToDouble(money);
            //消费金额为0时，不调用消费积分接口，消费积分接口对于0金额会返回参数错误
            if (amount <= 0)
            {
                return new QueryTradeResponse
                {
                    Code = 0,
                    Message = $"消费金额小于0"
                };
            }

            #region 扫码校验
            var existTrade = await tradeRecordRepo.GetAsync(e => e.MallID == request.MallID && e.TradeNo == seralNum
                && e.Status != Enum.XC.TradeRecordStatus.Fail);
            if (existTrade != null && (existTrade.Status != Enum.XC.TradeRecordStatus.Timeout || existTrade.UID != uID))
            {
                return new QueryTradeResponse
                {
                    Code = 0,
                    Message = "该小票已经被扫过了哦，有疑问请拨打客服电话，或移步客服台进行咨询"
                };
            }
            #endregion

            var useTime = DesUtil.Str64ToLong10(useTime64).ToString();
            string param;
            string payTypeString = "";
            //支付方式可选
            switch (datas.Length)
            {
                case 10:
                    param = string.Format("?z={0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}", publicKey, shopID, posID, money, useTime, seralNum, shopCode, remark, devShopID);
                    break;
                case 11:
                    payTypeString = datas[10];
                    param = string.Format("?z={0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}|{9}", publicKey, shopID, posID, money, useTime, seralNum, shopCode, remark, devShopID, payTypeString);
                    break;
                default:
                    return new QueryTradeResponse
                    {
                        Code = 0,
                        Message = "小票信息有误"
                    };
            }

            //转换参数
            var tradeTime = DateTime.ParseExact(useTime, "yyyyMMddHHmmss", System.Globalization.CultureInfo.InvariantCulture);
            if (shopID <= 0 && string.IsNullOrEmpty(shopCode) && string.IsNullOrEmpty(devShopID))
            {
                return new QueryTradeResponse
                {
                    Code = 0,
                    Message = "参数不正确,无商户信息"
                };
            }
            //获取商场扩展配置-开放平台密钥
            var configResult = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = request.MallID,
                ConfigKey = "BonusRedeem_QRCode_Key"
            });
            if (configResult.Code == 1)
            {
                var configValue = configResult.Data.ConfigValue;
                try
                {
                    var keys = JsonConvert.DeserializeObject<Dictionary<string, string>>(configValue);

                    if (keys.ContainsKey(publicKey))
                    {
                        privateKey = keys[publicKey];
                    }
                    else
                    {
                        return new QueryTradeResponse
                        {
                            Code = 0,
                            Message = "未配置对应的开放平台应用"
                        };
                    }

                }
                catch (Exception)
                {
                    return new QueryTradeResponse
                    {
                        Code = 0,
                        Message = "扫码积分配置错误"
                    };
                }
            }
            else
            {
                return new QueryTradeResponse
                {
                    Code = 0,
                    Message = "未配置扫码积分"
                };
            }

            //验证签名
            string key = string.Empty;
            //判断POSID是否为空，并生成加密后的Key
            if (string.IsNullOrWhiteSpace(posID))
            {
                //POSID为空，对私钥进行32位大写的MD5加密
                key = DesUtil.MD5EncryptTo32(privateKey);
            }
            else
            {
                //POSID不为空，对私钥进行16位大写的MD5加密，对POSID进行16位大写的MD5加密
                key = DesUtil.MD5EncryptTo16(privateKey) + DesUtil.MD5EncryptTo16(posID);
            }

            string sign = DesUtil.Des64Encrypt(param, key.Substring(0, 8));
            string _sign16 = DesUtil.MD5EncryptTo16(sign);
            if (sign16 != _sign16)
            {
                var errMessage = "签名验证失败";
                if (seralNum.Contains("+") || seralNum.Contains(" "))
                {
                    errMessage = "签名验证失败，流水号存在空格或“+”";
                }
                return new QueryTradeResponse
                {
                    Code = 0,
                    Message = errMessage
                };
            }
            #endregion

            #region 有效期验证
            //判断有效期
            var consumeConfig = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeConfigAsync(new GetConsumeConfigRequest()
            {
                MallID = request.MallID
            });
            if (consumeConfig.Code == 1)
            {
                //判断是否在有效期内
                var day = consumeConfig.Data.ConsumeDay;
                if (tradeTime.AddDays(day) < DateTime.Now)
                {
                    return new QueryTradeResponse
                    {
                        Code = 0,
                        Message = "小票已过期"
                    };
                }
            }
            #endregion

            #region 扫码积分
            var consumeRequest = new Consume.Service.ContractModel.ConsumeRequest()
            {
                MallID = request.MallID,
                UserID = card.UID,
                Amount = amount,
                Desc = remark,
                TradeSerialNo = seralNum,
                TradeTime = tradeTime,
                BonusChannel = ClientUser.Enum.ConsBonusOrigin.BigPos,
                Channel = 4,
                IsComplate = true,
            };

            if (shopID == 0)
            {
                shopID = await ShopService.GetShopID(request.MallID, 0, shopCode, devShopID, publicKey);
                if (shopID <= 0)
                {
                    return new QueryTradeResponse
                    {
                        Code = 0,
                        Message = "找不到商户外部ID配置"
                    };
                }
            }
            else
            {
                consumeRequest.ShopCode = shopCode;
            }

            if (!string.IsNullOrEmpty(posID))
            {
                consumeRequest.DeviceID = posID;
            }
            Mc.ClientUser.Enum.PayType payType;
            if (!System.Enum.TryParse(payTypeString, out payType))
            {
                payType = ClientUser.Enum.PayType.Other;
                consumeRequest.PayType = payType;
            }

            var shopResult = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest()
            {
                MallID = request.MallID,
                ShopID = shopID,
                ShopCode = shopCode
            });
            if (shopResult.Code != 1)
            {
                return new QueryTradeResponse
                {
                    Code = 0,
                    Message = $"{shopResult.Message},ShopID:{shopID},ShopCode:{shopCode}"
                };
            }

            if (shopID > 0)
            {
                consumeRequest.ShopID = shopID;
            }

            var consumeResult = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(consumeRequest);
            var tradeRecord = new TradeRecord
            {
                Amount = consumeRequest.Amount,
                ReceivableAmount = consumeRequest.Amount,
                BillType = request.BillType,
                MallID = request.MallID,
                ShopCode = consumeRequest.ShopCode,
                ShopName = shopResult.Data?.ShopName,
                TradeNo = consumeRequest.TradeSerialNo,
                TicketNumber = consumeRequest.TradeSerialNo,
                TradeTime = consumeRequest.TradeTime.Value,
                UID = card.UID,
                PosID = consumeRequest.DeviceID,
                CardID = card.RefID,
                CardNo = card.CardNo,
                Mobile = card.Mobile,
                UserName = card.UserName,
                Remark = consumeRequest.Desc,
                CreateTime = DateTime.Now,

            };
            if (consumeResult.Code == 1)
            {
                tradeRecord.Bonus = consumeResult.Data.Bonus;
                tradeRecord.Status = Enum.XC.TradeRecordStatus.Success;
            }
            else if (consumeResult.Code == 7)
            {
                tradeRecord.Status = Enum.XC.TradeRecordStatus.Timeout;
                tradeRecord.Remark = "扫码积分超时";
            }
            else if (consumeResult.Code == 3 || consumeResult.Code == 8)
            {
                // 已扫码过的 并且超时的更新扫码记录
                if (existTrade != null && existTrade.Status == Enum.XC.TradeRecordStatus.Timeout)
                {
                    existTrade.Bonus = consumeResult.Data.Bonus;
                    existTrade.Status = Enum.XC.TradeRecordStatus.Success;
                    await tradeRecordRepo.UpdateOneAsync(e => e.ID == existTrade.ID, existTrade);
                    return new QueryTradeResponse
                    {
                        Data = new QueryTradeModel
                        {
                            ID = existTrade.ID,
                            Amount = existTrade.Amount,
                            Bonus = existTrade.Bonus,
                            ShopCode = existTrade.ShopCode,
                            ShopName = existTrade.ShopName,
                            TicketNumber = existTrade.TicketNumber,
                            TradeTime = existTrade.TradeTime,
                            CreateTime = existTrade.CreateTime,
                            Status = (int)existTrade.Status
                        }
                    };
                }
                tradeRecord.Status = Enum.XC.TradeRecordStatus.Fail;
                tradeRecord.Remark = "该小票已经被扫过了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
            }
            else
            {
                tradeRecord.Status = Enum.XC.TradeRecordStatus.Fail;
                tradeRecord.Remark = consumeResult.Message;
            }
            tradeRecord = await tradeRecordRepo.FindOneAndUpdateAsync(Builders<TradeRecord>.Filter.Where(e => e.MallID == request.MallID
                && e.TicketNumber == tradeRecord.TicketNumber), tradeRecord, true);

            if (tradeRecord.Status != Enum.XC.TradeRecordStatus.Success)
            {
                return new QueryTradeResponse
                {
                    Code = 0,
                    Message = tradeRecord.Remark
                };
            }
            #endregion

            return new QueryTradeResponse
            {
                Data = new QueryTradeModel
                {
                    ID = tradeRecord.ID,
                    Amount = tradeRecord.Amount,
                    Bonus = tradeRecord.Bonus,
                    ShopCode = tradeRecord.ShopCode,
                    ShopName = tradeRecord.ShopName,
                    TicketNumber = tradeRecord.TicketNumber,
                    TradeTime = tradeRecord.TradeTime,
                    CreateTime = tradeRecord.CreateTime,
                    Status = (int)tradeRecord.Status
                }
            };
        }
        #endregion

        #region 零售数达
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cardInfo"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<PointResponseModel>> NumberUpConsumeBonus(PointRequest request, MallCardCModel cardInfo)
        {
            var response = new ContractModel.ResponseModel<PointResponseModel>();
            try
            {
                var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = "GetConsumeTradeInfo",
                    Args = new List<string> { request.FN }
                })).ConfigureAwait(false);
                if (result.Code == -1)
                {
                    // 失败
                    response.Code = 0;
                    response.Message = result.Message;
                    return response;
                }
                if (result.Code != 1)
                {
                    // 失败
                    response.Code = -2;
                    response.Message = "二维码有误，请到服务台进行人工积分";
                    return response;
                }
                var resObj = JsonConvert.DeserializeObject<YSTradeModel>(result.Data);
                if (resObj == null)
                {
                    // 失败
                    response.Code = -2;
                    response.Message = "二维码有误，请到服务台进行人工积分";
                    return response;
                }
                else if (resObj.errno != 0)
                {
                    // 失败
                    response.Code = -2;
                    if (resObj.errno == 1)
                        response.Message = "无效小票，请向商户索取有效积分小票（结账单、销售单、财务联）";
                    else if (resObj.errno == 2)
                        response.Message = "网络延时，扫码不成功，请您10分钟后重新扫码获取积分";
                    else
                        response.Message = "未知错误，请联系商场工作人员";
                    return response;
                }

                var amt = resObj.totalprice.Value;
                var tradeTime = resObj.ordertime.Value;
                if (amt == 0)
                {
                    // 失败
                    response.Code = -2;
                    response.Message = "您的消费金额小于1元，不满足积分条件";
                    return response;
                }
                // 校验消费时间的有效期
                var consumeConfig = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeConfigAsync(new GetConsumeConfigRequest()
                {
                    MallID = request.MallID
                });
                if (consumeConfig.Code == 1)
                {
                    //判断是否在有效期内
                    var day = consumeConfig.Data.ConsumeDay;
                    if (tradeTime.AddDays(day) < DateTime.Now)
                    {
                        response.Code = 0;
                        response.Message = "该小票已超过可积分时间了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                        return response;
                    }
                }

                var apiResult = await MallCardOutSideHelper.QRCodeBonusAsync(new MVip.Contract.Param.QrCodeBonusParam
                {
                    MallID = request.MallID,
                    TranslateTime = tradeTime,
                    QueryType = MVip.Code.Enum.QueryType.CardNo,
                    SerialNo = resObj.transaction_id,
                    Type = MVip.Code.Enum.QrBonusType.Photo,
                    Query = cardInfo.RefID,
                    Amount = amt,
                    ShopCode = resObj.shop_uid,
                    QueryMode = new MVip.Contract.Param.QueryMode()
                    {
                        Mobile = cardInfo.Mobile,
                        CardNo = cardInfo.RefID
                    }
                });
                if (apiResult.Code == 1)
                {
                    response.Data = new PointResponseModel
                    {
                        Bonus = apiResult.Data.Bonus,
                        CurrentBonus = apiResult.Data.CurrentBonus
                    };
                }
                else
                {
                    response.Code = 0;
                    response.Message = apiResult.Message;
                }

            }
            catch (Exception)
            {
                response.Code = 0;
                response.Message = "很抱歉，服务器开小差了，请稍后再试";
            }
            // 查询回调地址
            var configRes = await MallExtentionConfigService.GetMallExtentionConfigList(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                MallID = request.MallID
            });
            if (configRes.Code == 1)
            {
                var callback = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Success_Callback")?.ConfigValue ?? "";
                var errMsg = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Fail_Message")?.ConfigValue ?? response.Message;
                if (response.Code != 1)
                {
                    response.Message = errMsg;
                }
                else
                {
                    response.Data.CallBack = callback;
                }
            }
            return response;
        }
        #endregion

        #region 悦商扫码积分
        /// <summary>
        /// 悦商扫码积分
        /// </summary>
        /// <param name="request"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<PointResponseModel>> YSPosBonus(PointRequest request, MallCardCModel cardInfo)
        {
            var response = new ContractModel.ResponseModel<PointResponseModel>();
            try
            {
                var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,
                    Method = request.MallID == 11113 ? "GetConsumeTradeInfoHYC" : "GetConsumeTradeInfo",
                    Args = new List<string> { request.FN }
                })).ConfigureAwait(false);
                if (result.Code == -1)
                {
                    // 失败
                    response.Code = 0;
                    response.Message = result.Message;
                    return response;
                }
                if (result.Code != 1)
                {
                    // 失败
                    response.Code = -2;
                    response.Message = "二维码有误，请到服务台进行人工积分";
                    return response;
                }
                var resObj = JsonConvert.DeserializeObject<YSTradeModel>(result.Data);
                if (resObj == null)
                {
                    // 失败
                    response.Code = -2;
                    response.Message = "二维码有误，请到服务台进行人工积分";
                    return response;
                }
                else if (resObj.errno != 0)
                {
                    // 失败
                    response.Code = -2;
                    if (resObj.errno == 1)
                        response.Message = "无效小票，请向商户索取有效积分小票（结账单、销售单、财务联）";
                    else if (resObj.errno == 2)
                        response.Message = "网络延时，扫码不成功，请您10分钟后重新扫码获取积分";
                    else
                        response.Message = "未知错误，请联系商场工作人员";
                    return response;
                }

                var amt = resObj.totalprice.Value;
                var tradeTime = resObj.ordertime.Value;
                if (amt == 0)
                {
                    // 失败
                    response.Code = -2;
                    response.Message = "您的消费金额小于1元，不满足积分条件";
                    return response;
                }
                // 校验消费时间的有效期
                var consumeConfig = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeConfigAsync(new GetConsumeConfigRequest()
                {
                    MallID = request.MallID
                });
                if (consumeConfig.Code == 1)
                {
                    //判断是否在有效期内
                    var day = consumeConfig.Data.ConsumeDay;
                    if (tradeTime.AddDays(day) < DateTime.Now)
                    {
                        response.Code = 0;
                        response.Message = "该小票已超过可积分时间了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                        return response;
                    }
                }

                // 扫码积分（走用户中心）
                var bonusRel = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(new Consume.Service.ContractModel.ConsumeRequest
                {
                    Amount = amt,
                    MallID = request.MallID,
                    OpreateUserID = cardInfo.UID,
                    UserID = cardInfo.UID,
                    TradeTime = tradeTime,
                    TradeSerialNo = resObj.transaction_id,
                    //TradeNO = resObj.orderno,
                    ShopCode = resObj.shop_uid,
                    Channel = 4,
                    DeviceID = resObj.id,
                    BonusChannel = ClientUser.Enum.ConsBonusOrigin.BigPos
                });
                if (bonusRel.Code == 1)
                {
                    response.Data = new PointResponseModel
                    {
                        Bonus = bonusRel.Data.Bonus,
                        CurrentBonus = bonusRel.Data.CurBonus
                    };
                }
                else if (bonusRel.Code == 3 || bonusRel.Code == 8)
                {
                    response.Code = -1;
                    response.Message = "该小票已经被扫过了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                }
                else if (bonusRel.Code == 7)
                {
                    response.Code = 0;
                    response.Message = bonusRel.Message;
                }
                else
                {
                    response.Code = 0;
                    response.Message = bonusRel.Message;
                }

            }
            catch (Exception)
            {
                response.Code = 0;
                response.Message = "很抱歉，服务器开小差了，请稍后再试";
            }
            // 查询回调地址
            var configRes = await MallExtentionConfigService.GetMallExtentionConfigList(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                MallID = request.MallID
            });
            if (configRes.Code == 1)
            {
                var callback = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Success_Callback")?.ConfigValue ?? "";
                var errMsg = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Fail_Message")?.ConfigValue ?? response.Message;
                if (response.Code != 1)
                {
                    response.Message = errMsg;
                }
                else
                {
                    response.Data.CallBack = callback;
                }
            }
            return response;
        }
        #endregion

        #region 前滩海鼎扫码积分
        public async Task<ContractModel.ResponseModel<PointResponseModel>> HdQTPosBonus(PointRequest request, MallCardCModel cardInfo)
        {
            var response = new ContractModel.ResponseModel<PointResponseModel>();
            try
            {
                var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                {
                    MallID = request.MallID,//
                    Method = "GetHDMemberTrade",
                    Args = new List<string> { request.FN }
                })).ConfigureAwait(false);
                if (result.Code == -1)
                {
                    // 失败
                    response.Code = 0;
                    response.Message = result.Message;
                    return response;
                }
                if (result.Code != 1)
                {
                    // 失败
                    response.Code = -2;
                    response.Message = "二维码有误，请到服务台进行人工积分";
                    return response;
                }
                var resObj = JsonConvert.DeserializeObject<BaseHDTradeRes<QTHDTradeDataModel>>(result.Data);
                if (resObj.result != 0)
                {
                    // 失败
                    response.Code = -2;
                    response.Message = "二维码有误，请到服务台进行人工积分";
                    return response;
                }
                if (resObj.result == 0)
                {
                    var consumeConfig = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeConfigAsync(new GetConsumeConfigRequest()
                    {
                        MallID = request.MallID
                    });
                    if (consumeConfig.Code == 1)
                    {
                        //判断是否在有效期内
                        var day = consumeConfig.Data.ConsumeDay;
                        if (resObj.data.tradeTime.AddDays(day) < DateTime.Now)
                        {
                            response.Code = 0;
                            response.Message = "已过期";
                            return response;
                        }
                    }
                    // 扫码积分（走用户中心）
                    var bonusRel = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(new Consume.Service.ContractModel.ConsumeRequest
                    {
                        Amount = resObj.data.tradeAmount,
                        MallID = request.MallID,
                        OpreateUserID = cardInfo.UID,
                        UserID = cardInfo.UID,
                        TradeTime = resObj.data.tradeTime,
                        TradeSerialNo = resObj.data.tradeNumber,
                        ShopCode = resObj.data.shopCode,
                        Channel = 4,
                        DeviceID = resObj.data.collectionTerminalNo,
                        BonusChannel = ClientUser.Enum.ConsBonusOrigin.BigPos,
                        //BusinessSourceData = "前滩太古里定制扫码积分",
                    });
                    if (bonusRel.Code == 1)
                    {
                        response.Data = new PointResponseModel
                        {
                            Bonus = bonusRel.Data.Bonus,
                            CurrentBonus = bonusRel.Data.CurBonus
                        };
                    }
                    else if (bonusRel.Code == 3 || bonusRel.Code == 8)
                    {
                        response.Code = -1;
                        response.Message = "该小票已经被扫过了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                    }
                    else if (bonusRel.Code == 7)
                    {
                        response.Code = 0;
                        response.Message = bonusRel.Message;
                    }
                    else
                    {
                        response.Code = 0;
                        response.Message = bonusRel.Message;
                    }
                }
                else
                {
                    response.Code = 0;
                    response.Message = "扫码积分失败，如有疑问请拨打客服电话，或移步客服台进行咨询";
                }
            }
            catch (Exception)
            {
                response.Code = 0;
                response.Message = "很抱歉，服务器开小差了，请稍后再试";
            }
            // 查询回调地址
            var configRes = await MallExtentionConfigService.GetMallExtentionConfigList(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                MallID = request.MallID
            });
            if (configRes.Code == 1)
            {
                var callback = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Success_Callback")?.ConfigValue ?? "";
                var errMsg = configRes.Data.FirstOrDefault(e => e.ConfigKey == "QrCode_Fail_Message")?.ConfigValue ?? response.Message;
                if (response.Code != 1)
                {
                    response.Message = errMsg;
                }
                else
                {
                    response.Data.CallBack = callback;
                }
            }

            return response;
        }
        #endregion

        #region 宜家荟聚扫码积分定制
        /// <summary>
        /// 荟聚扫码积分
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cardInfo"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<PointResponseModel>> YJHJPosBonus(PointRequest request,
                MallCardCModel cardInfo)
        {
            var response = new ContractModel.ResponseModel<PointResponseModel>();
            var consume_params = request.FN.Split('|');
            if (consume_params.Length != 5)
            {
                // 失败
                response.Code = 0;
                response.Message = "二维码有误";
                return response;
            }
            // POSID|消费金额|消费时间|流水号|商户编号
            var pos_id = consume_params[0];
            var amt = double.Parse(consume_params[1]);
            // 交易时间
            var tradeTime = consume_params[2].StrToDateTime("yyyyMMddHHmmss");
            var transaction_id = consume_params[3];
            var shopCode = consume_params[4];

            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetSalesInfo",
                Args = new List<string> { shopCode, tradeTime.ToString("yyyy-MM-dd"), transaction_id }
            })).ConfigureAwait(false);
            if (result.Code != 1)
            {
                response.Code = 0;
                response.Message = result.Message;
                return response;
            }
            if (result.Data == "1")
            {
                response.Code = 0;
                response.Message = "已退货，积分失败";
                return response;
            }
            if (result.Data == "-1")
            {
                response.Code = 0;
                response.Message = "订单无效，积分失败";
                return response;
            }


            // 校验消费时间的有效期
            var consumeConfig = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeConfigAsync(new GetConsumeConfigRequest()
            {
                MallID = request.MallID
            });
            if (consumeConfig.Code == 1)
            {
                //判断是否在有效期内
                var day = consumeConfig.Data.ConsumeDay;
                if (tradeTime.AddDays(day) < DateTime.Now)
                {
                    response.Code = 0;
                    response.Message = "该小票已超过可积分时间了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                    return response;
                }
            }

            // 扫码积分（走用户中心）
            var bonusRel = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(new Consume.Service.ContractModel.ConsumeRequest
            {
                Amount = amt,
                MallID = request.MallID,
                OpreateUserID = cardInfo.UID,
                UserID = cardInfo.UID,
                TradeTime = tradeTime,
                TradeSerialNo = transaction_id,
                ShopCode = shopCode,
                Channel = 4,
                IsComplate = true,
                DeviceID = pos_id,
                BonusChannel = ClientUser.Enum.ConsBonusOrigin.BigPos
            });
            if (bonusRel.Code == 1)
            {
                response.Data = new PointResponseModel
                {
                    Bonus = bonusRel.Data.Bonus,
                    CurrentBonus = bonusRel.Data.CurBonus
                };
            }
            else if (bonusRel.Code == 3 || bonusRel.Code == 8)
            {
                response.Code = -1;
                response.Message = "该小票已经被扫过了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
            }
            else if (bonusRel.Code == 7)
            {
                response.Code = 0;
                response.Message = bonusRel.Message;
            }
            else
            {
                response.Code = 0;
                response.Message = bonusRel.Message;
            }
            return response;
        }
        #endregion

        #endregion

        #region 定制积分列表页--接口查询走用户中心
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<List<BonusHistoryCModel>>> queryBonusHistory(QueryBonusHistoryRequest request)
        {
            var response = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<List<BonusHistoryCModel>>();
            var mallCardGetRequest = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UserID, ISRealBonus = true };
            var mallCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardGetRequest);
            if (mallCard.Code != 1)
            {
                response.Code = mallCard.Code;
                response.Message = mallCard.Message;
                return response;
            }
            var bonusHistory = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetBonusHistoryListAsyncV2(new BonusHistoryCModelRequest()
            {
                MallID = request.MallID,
                UserID = request.UserID,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize
            });
            if (bonusHistory.Code != 1)
            {
                response.Code = mallCard.Code;
                response.Message = mallCard.Message;
                return response;
            }
            response.Code = 1;
            response.Data = bonusHistory.Data.BonusHistoryList;
            return response;
        }

        /// <summary>
        /// 查询会员当前积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<double>> queryBonusNew(CommonRequest request)
        {
            var response = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<double>();
            //查询猫酷会员
            var mallCardGetRequest = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID, ISRealBonus = true };
            var mallCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardGetRequest);

            if (mallCard.Code != 1)
            {
                response.Code = mallCard.Code;
                response.Message = mallCard.Message;
                return response;
            }
            response.Data = mallCard.Data.Bonus;
            return response;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<CusQueryCleanupBonusModel>> queryCleanupBonusNew(CommonRequest request)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<CusQueryCleanupBonusModel>();
            //查询猫酷会员
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

            if (mallCardRes.Code != (int)CodeEnum.Success)
            {
                res.Code = mallCardRes.Code;
                res.Message = mallCardRes.Message;
                return res;
            }
            var userExpiredBouns = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserExpiredBounsAsync(new UserExpiredBounsRequest()
            {
                MallID = request.MallID,
                UserID = request.UID
            });

            if (userExpiredBouns.Code != 1)
            {
                res.Code = userExpiredBouns.Code;
                res.Message = userExpiredBouns.Message;
                return res;
            }
            CusQueryCleanupBonusModel model = new CusQueryCleanupBonusModel()
            {
                Bonus = userExpiredBouns.Data.Bonus,
                ExpireDate = userExpiredBouns.Data.ClearTime,
                Desc = userExpiredBouns.Data.ClearTime.ToString("yyyy-MM-dd"),
            };
            res.Data = model;
            return res;
        }

        #endregion

        #region 前置消费校验积分定制
        /// <summary>
        /// 扫码积分前置校验定制
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cardInfo"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<PointResponseModel>> PreCheckPosBonus(PointRequest request,
                MallCardCModel cardInfo)
        {
            var response = new ContractModel.ResponseModel<PointResponseModel>();
            var consume_params = request.FN.Split('|');
            if (consume_params.Length != 5)
            {
                // 失败
                response.Code = 0;
                response.Message = "二维码有误";
                return response;
            }

            // POSID|消费金额|消费时间|单号|商户编号
            var pos_id = consume_params[0];
            var amt = double.Parse(consume_params[1]);
            // 交易时间
            var tradeTime = consume_params[2].StrToDateTime("yyyyMMddHHmmss");
            var transaction_id = consume_params[3];
            var shopCode = consume_params[4];

            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "CheckSalesExist",
                Args = new List<string> { shopCode, transaction_id, amt.ToString("F2"), pos_id, tradeTime.ToString("yyyy-MM-dd HH:mm:ss") }
            })).ConfigureAwait(false);
            if (result.Code != 1)
            {
                response.Code = 0;
                response.Message = result.Message;
                return response;
            }

            // 校验消费时间的有效期
            var consumeConfig = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeConfigAsync(new GetConsumeConfigRequest()
            {
                MallID = request.MallID
            });
            if (consumeConfig.Code == 1)
            {
                //判断是否在有效期内
                var day = consumeConfig.Data.ConsumeDay;
                if (tradeTime.AddDays(day) < DateTime.Now)
                {
                    response.Code = 0;
                    response.Message = "该小票已超过可积分时间了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
                    return response;
                }
            }

            // 扫码积分（走用户中心）
            var bonusRel = await Mc.Consume.Service.Client.APIClient.GetInstance.ConsumeAsync(new Consume.Service.ContractModel.ConsumeRequest
            {
                Amount = amt,
                MallID = request.MallID,
                OpreateUserID = cardInfo.UID,
                UserID = cardInfo.UID,
                TradeTime = tradeTime,
                TradeSerialNo = transaction_id,
                ShopCode = shopCode,
                Channel = 4,
                IsComplate = true,
                DeviceID = pos_id,
                BonusChannel = ClientUser.Enum.ConsBonusOrigin.BigPos
            });
            if (bonusRel.Code == 1)
            {
                response.Data = new PointResponseModel
                {
                    Bonus = bonusRel.Data.Bonus,
                    CurrentBonus = bonusRel.Data.CurBonus
                };
            }
            else if (bonusRel.Code == 3 || bonusRel.Code == 8)
            {
                response.Code = -1;
                response.Message = "该小票已经被扫过了哦，有疑问请拨打客服电话，或移步客服台进行咨询";
            }
            else if (bonusRel.Code == 7)
            {
                response.Code = 0;
                response.Message = bonusRel.Message;
            }
            else
            {
                response.Code = 0;
                response.Message = bonusRel.Message;
            }
            return response;
        }
        #endregion
    }

    #region 新城接口返回的数据实体模型
    public class HDTradeRes
    {
        public int retCode { get; set; }

        public string retMsg { get; set; }

        public HDTradeInfo data { get; set; }
    }

    public class HDTradeInfo
    {
        /// <summary>
        /// 商铺代码
        /// </summary>
        public string shopCode { get; set; }

        /// <summary>
        /// 第三方商户编码
        /// </summary>
        public string thirdSysShopCode { get; set; }

        /// <summary>
        /// 商铺名称
        /// </summary>
        public string shopName { get; set; }

        /// <summary>
        /// 小票流水号
        /// </summary>
        public string ticketNumber { get; set; }
        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime tradeTime { get; set; }
        /// <summary>
        /// 交易金额
        /// </summary>
        public double tradeAmount { get; set; }
        /// <summary>
        /// 优惠额
        /// </summary>
        public double discountAmount { get; set; }

        /// <summary>
        /// pos
        /// </summary>
        public string collectionTerminalNo { get; set; }
    }

    public class GAGTradeRes
    {
        public string rescode { get; set; }
        public string resmsg { get; set; }
        /// <summary>
        /// 金额
        /// </summary>
        public string amount { get; set; }
        /// <summary>
        /// posNo
        /// </summary>
        public string deskno { get; set; }
        /// <summary>
        /// 小票流水号
        /// </summary>
        public string billserialnumber { get; set; }
        /// <summary>
        /// shopcode
        /// </summary>
        public string merchantCode { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string merchantName { get; set; }
        /// <summary>
        /// 销售日期
        /// </summary>
        public string saleTime { get; set; }

        public string uuid { get; set; }

        /// <summary>
        /// 商品详情
        /// </summary>
        public List<GAGGoodsEntityDetails> goodsDetails { get; set; }
    }

    #endregion
    public class YDGHDTradeRes
    {
        public int result { get; set; }

        public string message { get; set; }

        public YDGHDTradeInfo data { get; set; }
    }
    public class YDGHDTradeInfo
    {
        /// <summary>
        /// 订单时间
        /// </summary>
        public DateTime tradeTime { get; set; }
        /// <summary>
        /// 实际付款金额
        /// </summary>
        public string realAmt { get; set; }
        /// <summary>
        /// 商品代码
        /// </summary>
        public string goods { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string shortNo { get; set; }
        /// <summary>
        /// 项目代码
        /// </summary>
        public string store { get; set; }
        /// <summary>
        /// 商户流水号；商户内唯一，非项目内唯一
        /// </summary>
        public string flowNo { get; set; }
        /// <summary>
        /// 商户代码
        /// </summary>
        public string tenant { get; set; }
        /// <summary>
        ///  pos
        /// </summary>
        public string posNo { get; set; }
    }
    #region 
    /// <summary>
    /// 悦云消费Model
    /// </summary>
    public class YYTradeModel
    {
        public string store_id { get; set; }
        public string order_no { get; set; }
        public string device_id { get; set; }
        public int order_count { get; set; }
        public string casher_id { get; set; }
        public DateTime order_time { get; set; }
        public decimal settle_fee { get; set; }
        public List<PaymentModel> payment { get; set; }
        public YYTradeModel()
        {
            payment = new List<PaymentModel>();
        }
    }
    public class PaymentModel
    {
        /// <summary>
        /// 结算金额 退款时为负
        /// </summary>
        public decimal settle_fee { get; set; }
        /// <summary>
        /// 支付代码
        /// </summary>
        public string code { get; set; }
        /// <summary>
        /// 优惠金额，退款时为0
        /// </summary>
        public string coupon_fee { get; set; }
        /// <summary>
        /// 支付金额退款时为负
        /// </summary>
        public decimal total_fee { get; set; }
        public string count { get; set; }
        public string channel { get; set; }
        public string trade_no { get; set; }
        public string terminal { get; set; }
        public string type { get; set; }
        public string buyer { get; set; }
    }
    #endregion

    /// <summary>
    /// 悦商消费Model
    /// </summary>
    public class YSTradeModel
    {
        public bool success { get; set; }
        public string shop_uid { get; set; }
        public string orderno { get; set; }
        public string transaction_id { get; set; }
        public string id { get; set; }
        public DateTime? ordertime { get; set; }
        public double? totalprice { get; set; }
        public string err { get; set; }
        /// <summary>
        /// 错误码
        /// </summary>
        public int errno { get; set; } = 0;
    }

    public class BaseHDTradeRes<T>
    {
        public int result { get; set; }

        public string message { get; set; }

        public T data { get; set; }
    }

    public class QTHDTradeDataModel
    {
        /// <summary>
        /// 商铺代码
        /// </summary>
        public string shopCode { get; set; }
        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime tradeTime { get; set; }
        /// <summary>
        /// 交易类型
        /// </summary>
        public string tradeType { get; set; }
        /// <summary>
        /// 交易额
        /// </summary>
        public double tradeAmount { get; set; }
        /// <summary>
        /// 优惠额
        /// </summary>
        public double discountAmount { get; set; }
        /// <summary>
        /// 采集点编号
        /// </summary>
        public string collectionTerminalNo { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string tradeNumber { get; set; }
        /// <summary>
        /// 小票流水号
        /// </summary>
        public string ticketNumber { get; set; }
        /// <summary>
        /// 交易来源
        /// </summary>
        public string tradeSource { get; set; }
        /// <summary>
        /// 交易来源编号
        /// </summary>
        public string tradeSourceNumber { get; set; }
    }

}
