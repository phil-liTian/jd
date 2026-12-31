using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.ClientUser.Business;
using Mc.ClientUser.Business.MQPublish;
using Mc.ClientUser.EBService;
using Mc.ClientUser.Entity.Consumes;
using Mc.ClientUser.Entity.Task;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Util;
using Mc.Consume.Service.ContractModel;
using Mc.Mall.Code;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using MongoDB.Repository;
using Nest;
using Org.BouncyCastle.Asn1.Ocsp;

namespace Mc.Consume.Service
{
    /// <summary>
    /// 消费业务
    /// </summary>
    public static class ConsumeService
    {
        #region 仓储
        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        private static ConsumeRepo consumeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeRepo>();
            }
        }

        private static ConsBonusHistoryRepo consBonusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsBonusHistoryRepo>();
            }
        }

        private static ConsumeBusinessRepo consumeBusinessRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeBusinessRepo>();
            }
        }
        private static ConsumeUnfinishedRepo consumeUnfinishedRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeUnfinishedRepo>();
            }
        }

        private static EventBusTaskRepo eventBusTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<EventBusTaskRepo>();
            }
        }
        private static AutoIncrementedRepo autoIncrementedRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AutoIncrementedRepo>();
            }
        }
        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private static ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }

        private static MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }

        private static CsTicketBonusRepo csTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CsTicketBonusRepo>();
            }
        }
        private static ConsumePromotionRepo consumePromotionRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumePromotionRepo>();
            }
        }
        private static ConsumePayRepo consumePayRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumePayRepo>();
            }
        }
        private static ConsumeSkuRepo consumeSkuRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeSkuRepo>();
            }
        }
        private static UserRepo userRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserRepo>();

            }
        }

        private static PosTicketBonusRepo posTicketBonusRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PosTicketBonusRepo>();
            }
        }
        private static UserReceiptDiscernRepo userReceiptDiscernRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserReceiptDiscernRepo>();
            }
        }
        private static ReceiptDiscernResultRepo receiptDiscernResultRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReceiptDiscernResultRepo>();
            }
        }

        private static RVMallRuleConfigRepo rVMallRuleConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RVMallRuleConfigRepo>();
            }
        }
        private static OCRTemplateBusiness _OCRTemplateBusiness = RepositoryContainer.Resolve<OCRTemplateBusiness>();

        private static MallSampleReVerifyStatisticRepo mallSampleReVerifyStatisticRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallSampleReVerifyStatisticRepo>();
            }
        }
        private static ShopSampleReVerifyStatisticRepo shopSampleReVerifyStatisticRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopSampleReVerifyStatisticRepo>();
            }
        }
        private static MallReceiptSampleReVerifyTaskRepo mallReceiptSampleReVerifyTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallReceiptSampleReVerifyTaskRepo>();
            }
        }

        private static AIReceiptVerifyBusiness _aiReceiptVerifyBusiness
        {
            get
            {
                return RepositoryContainer.Resolve<AIReceiptVerifyBusiness>();
            }
        }

        private static AdvanceConfigRepo _advanceConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AdvanceConfigRepo>();
            }
        }

        private static ReturnBonusHistoryRepo returnBonusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReturnBonusHistoryRepo>();
            }
        }
        private static AliPayCRMConfigRepo aliPayCRMConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AliPayCRMConfigRepo>();
            }
        }

        #endregion
        /**

        #region 队列

        //private static IRabbitClient _mqclient;
        //public static IRabbitClient mqclient
        //{
        //    get
        //    {
        //        if (_mqclient == null)
        //        {
        //            var config = new ClientConfiguration
        //            {
        //                Uri = System.Configuration.ConfigurationManager.AppSettings["RabbitMQ_Data"],
        //                Name = "rabbit",
        //                SerializerType = SerializerType.NewtonsoftJson,
        //            };
        //            config.ExchangeConfigurations = new Dictionary<string, ExchangeConfiguration>();
        //            config.ExchangeConfigurations.Add("event_exchange", new ExchangeConfiguration("event_exchange"));
        //            _mqclient = ClientFactory.Create(config, new RBLog());
        //        }
        //        return _mqclient;
        //    }
        //}

        public class RBLog : ILog
        {
            public void LogDebug(string info, object dataObj)
            {
                //throw new NotImplementedException();
            }

            public void LogError(string errorMessage, Exception ex, object dataObj)
            {
                //throw new NotImplementedException();
            }
        }
    #endregion
    **/


        /// <summary>
        /// 消费接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ConsumeResponse> Consume(ConsumeRequest request, List<ContractModel.ConsumePromotion> consumeprolist = null, List<ContractModel.ConsumePay> consumepaylist = null, List<ContractModel.ConsumeSku> consumeSkuList = null)
        {
            ConsumeResponse res = new ConsumeResponse();
            if (request == null
                || request.MallID <= 0
                || (request.ShopID <= 0 && string.IsNullOrEmpty(request.ShopCode))
                || request.Amount < 0
                || !request.TradeTime.HasValue
                || request.TradeTime.Value == DateTime.MinValue
                || request.Channel <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            //消费金额最多支持99999999
            if (request.Amount > 99999999)
            {
                res.Code = Mc.ClientUser.Code.ConsumeCodeEnum.ConsumeAmountExceedMax.GetValue();
                res.Message = Mc.ClientUser.Code.ConsumeCodeEnum.ConsumeAmountExceedMax.GetDesc();
                return res;
            }

            var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == request.MallID);

            var aliPayCRMConfigItem = await aliPayCRMConfigRepo.GetAsync(g => g.MallID == request.MallID && g.CardVersion == AliPayCardVersion.V3_1.GetValue());
            if (aliPayCRMConfigItem == null || aliPayCRMConfigItem.EnableAliPayPointMultiple == false)
            {
                request.Multiplier = null;
            }


            /*//消费时间大于当前时间+2天(2天后的23:59:59)
            if (request.TradeTime.Value > DateTime.Now.Date.AddDays(3).AddMilliseconds(-1))
            {
                res.Code = Mc.ClientUser.Code.ConsumeCodeEnum.ConsumeTimeNotGtCurrentTime.GetValue();
                res.Message = Mc.ClientUser.Code.ConsumeCodeEnum.ConsumeTimeNotGtCurrentTime.GetDesc();
                return res;
            }*/

            #region 消费时间与当前时间的校验判断ConsumeDayAfter
            //默认: 消费时间小于当前时间+2天(日期加2)内的消费可申请
            DateTime tradeEndTime = DateTime.Now.AddDays(2);
            if (mallConfig != null && mallConfig.ConsumeDayAfter.HasValue)
            {
                //消费时间 <= 【当前时间+ConsumeDayAfter】 才可以积分
                tradeEndTime = DateTime.Now.AddDays(mallConfig.ConsumeDayAfter.Value);
            }
            if (request.TradeTime.Value > tradeEndTime)
            {
                res.Code = Mc.ClientUser.Code.ConsumeCodeEnum.ConsumeTimeNotGtCurrentTime.GetValue();
                res.Message = Mc.ClientUser.Code.ConsumeCodeEnum.ConsumeTimeNotGtCurrentTime.GetDesc();
                try
                {
                    Mc.ClientUser.Util.Loger.GetInstance.LogBiz(request.MallID, request.UserID, "消费积分", $"消费积分失败：消费时间超过允许范围，TradeTime={request.TradeTime}, 允许截止时间={tradeEndTime}", "", request.Header.TraceID);
                }
                catch { }
                return res;
            }
            #endregion

            #region 消费后?天内可兑积分(默认7),支持传入submitTime判断
            int day = 7;
            if (mallConfig != null)
            {
                day = mallConfig.ConsumeDay;
            }
            DateTime submitTime = request.SubmitTime != null ? request.SubmitTime.Value : DateTime.Now;
            if (request.TradeTime.Value.AddDays(day) < submitTime)
            {
                res.Code = Mc.ClientUser.Code.ConsumeCodeEnum.ConsumeTimeBeforeConsumeDay.GetValue();
                res.Message = Mc.ClientUser.Code.ConsumeCodeEnum.ConsumeTimeBeforeConsumeDay.GetDesc();
                try
                {
                    Mc.ClientUser.Util.Loger.GetInstance.LogBiz(request.MallID, request.UserID, "消费积分", $"消费积分失败：消费时间超出{day}天限制，TradeTime={request.TradeTime}, SubmitTime={submitTime}", "", request.Header.TraceID);
                }
                catch { }
                return res;
            }

            #endregion

            Mc.ClientUser.Entity.Consumes.Consume consume = null;
            SerialNumberStrong serialNumberStrong = null;
            SerialNumberWeak serialNumberWeak = null;

            //防重复提交
            bool isexist = await ClientUser.Business.UniqueIndexCache.Instance.Exist(4, request.MallID.ToString() + request.ShopID + request.Amount + request.TradeTime.Value + request.DeviceID + request.TradeSerialNo);
            if (isexist)
            {
                res.Code = CodeEnum.TooFrequentSubmit.GetValue();
                res.Message = CodeEnum.TooFrequentSubmit.GetDesc();
                try
                {
                    Mc.ClientUser.Util.Loger.GetInstance.LogBiz(request.MallID, request.UserID, "消费积分", "消费积分失败：防重复提交检测到重复消费记录", "", request.Header.TraceID);
                }
                catch { }
                return res;
            }

            //判重需要
            if (request.ShopID != 0)
            {
                var shop = await shopRepo.GetAsync(t => t.ID == request.ShopID && t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal);
                if (shop == null)
                {
                    res.Code = CodeEnum.ShopNotNormal.GetValue();
                    res.Message = CodeEnum.ShopNotNormal.GetDesc();
                    try
                    {
                        Mc.ClientUser.Util.Loger.GetInstance.LogBiz(request.MallID, request.UserID, "消费积分", $"消费积分失败：商户不存在或状态异常，ShopID={request.ShopID}", "", request.Header.TraceID);
                    }
                    catch { }
                    return res;
                }
                request.ShopCode = shop.ShopCode;
            }
            else if (!string.IsNullOrEmpty(request.ShopCode))
            {
                var shop = await shopRepo.GetAsync(t => t.ShopCode == request.ShopCode && t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal);
                if (shop == null)
                {
                    res.Code = CodeEnum.ShopNotNormal.GetValue();
                    res.Message = CodeEnum.ShopNotNormal.GetDesc();
                    try
                    {
                        Mc.ClientUser.Util.Loger.GetInstance.LogBiz(request.MallID, request.UserID, "消费积分", $"消费积分失败：商户不存在或状态异常，ShopCode={request.ShopCode}", "", request.Header.TraceID);
                    }
                    catch { }
                    return res;
                }
                request.ShopID = shop.ID;
            }

            //防重复提交-MallID+UserID+ShopID+Amount，只在三要素判重下生效
            if (string.IsNullOrEmpty(request.TradeNO))
            {
                bool isExistByUser = await ClientUser.Business.UniqueIndexCache.Instance.ExistByTens(1, string.Format("{0}{1}{2}{3}{4}{5}", request.MallID, request.UserID, request.ShopID, request.Amount, request.DeviceID, request.TradeSerialNo));
                if (isExistByUser)
                {
                    res.Code = CodeEnum.TooFrequentSubmit.GetValue();
                    res.Message = CodeEnum.TooFrequentSubmit.GetDesc();
                    try
                    {
                        Mc.ClientUser.Util.Loger.GetInstance.LogBiz(request.MallID, request.UserID, "消费积分", "消费积分失败：提交数据过于频繁", "", request.Header.TraceID);
                    }
                    catch { }
                    return res;
                }
            }

            if (!string.IsNullOrEmpty(request.RefID))
            {
                consume = await consumeRepo.GetAsync(t => t.MallID == request.MallID && t.RefID == request.RefID && t.ConsBonusOrigin == request.BonusChannel && t.DataStatus != DataStatus.Invalid);
            }
            if (consume == null)
            {
                //是否多用户积分判重商户
                bool isUsersJudgedRepeat = false;

                if (mallConfig != null
                    && request.ShopID > 0)
                {
                    //判断商户是否开启强单号模式
                    //交易单号为空&&交易流水号有值
                    if (mallConfig.StrongSerialNumberShopList?.Count > 0
                    && mallConfig.StrongSerialNumberShopList.Contains(request.ShopID)
                    && string.IsNullOrEmpty(request.TradeNO)
                    && !string.IsNullOrEmpty(request.TradeSerialNo))
                    {
                        //交易流水号赋值到交易单号
                        request.TradeNO = request.TradeSerialNo;
                    }

                    if (mallConfig.UsersJudgedRepeatShopList?.Count > 0
                        && mallConfig.UsersJudgedRepeatShopList.Contains(request.ShopID))
                    {
                        isUsersJudgedRepeat = true;
                    }
                }

                if (!string.IsNullOrEmpty(request.TradeNO))
                {
                    serialNumberStrong = new SerialNumberStrong()
                    {
                        MallID = request.MallID,
                        ShopID = request.ShopID,
                        ShopCode = request.ShopCode,
                        TradeNo = request.TradeNO
                    };
                }
                else
                {
                    serialNumberWeak = new SerialNumberWeak()
                    {
                        MallID = request.MallID,
                        ShopID = request.ShopID,
                        ShopCode = request.ShopCode,
                        Amount = request.Amount,
                        TradeTime = request.TradeTime.Value,
                        DeviceID = request.DeviceID,
                        TradeSerialNo = request.TradeSerialNo
                    };
                }

                consume = await Mc.Consume.Business.ConsumeBusiness.GetConsumeHistory(serialNumberStrong, serialNumberWeak, request.UserID, request.Channel, request.BonusChannel, request.AppChannelID, isUsersJudgedRepeat: isUsersJudgedRepeat);
            }

            if (consume != null)
            {
                var ebt = await eventBusTaskRepo.GetAsync(t => t.MallID == consume.MallID && t.RefID == consume.ID);
                if (ebt != null)
                {
                    if (ebt.ProcessState == ProcessState.Processing || ebt.ProcessState == ProcessState.NotProcess)
                    {
                        res.Code = CodeEnum.OrderIsProcess.GetValue();
                        res.Message = CodeEnum.OrderIsProcess.GetDesc();
                        try
                        {
                            Mc.ClientUser.Util.Loger.GetInstance.LogBiz(request.MallID, request.UserID, "消费积分", "消费积分失败：单据执行中", "", request.Header.TraceID);
                        }
                        catch { }
                        return res;
                    }
                    else if (ebt.ProcessState == ProcessState.Success)
                    {
                        return res;
                    }
                }
                bool isUseNewPara = true;

                //验证消费是否完成
                if (consume != null && consume.IsComplate)
                {
                    var consBus = await consumeBusinessRepo.GetAsync(t => t.ConsumeID == consume.ID && t.BusinessStatus == true && t.BusinessType == 1, readPreference: ReadPreference.PrimaryPreferred);
                    if (consBus != null)
                    {
                        if (request.UserID == consBus.UserID)
                        {
                            if (!string.IsNullOrEmpty(request.RefID) && request.RefID == consume.RefID)
                            {
                                //进入积分任务执行幂等积分
                                //不使用新提交的参数
                                isUseNewPara = false;
                            }
                            else
                            {
                                res.Code = CodeEnum.RepeatSubmit.GetValue();
                                res.Message = CodeEnum.RepeatSubmit.GetDesc();
                                try
                                {
                                    Mc.ClientUser.Util.Loger.GetInstance.LogBiz(request.MallID, request.UserID, "消费积分", $"消费积分失败：消费记录已被其他用户绑定,占用RefID={consume.RefID}", "", request.Header.TraceID);
                                }
                                catch { }
                                return res;
                            }
                        }
                        else
                        {
                            res.Code = CodeEnum.OrderIsUsedByOtherUsers.GetValue();
                            res.Message = CodeEnum.OrderIsUsedByOtherUsers.GetDesc();
                            try
                            {
                                Mc.ClientUser.Util.Loger.GetInstance.LogBiz(request.MallID, request.UserID, "消费积分", $"消费积分失败：消费记录已被其他用户使用,占用UserID={consBus.UserID}", "", request.Header.TraceID);
                            }
                            catch { }
                            return res;
                        }
                    }
                }

                if (consume.UserID != 0 && request.UserID != 0 && consume.UserID != request.UserID)
                {
                    res.Code = CodeEnum.OrderIsUsedByOtherUsers.GetValue();
                    res.Message = CodeEnum.OrderIsUsedByOtherUsers.GetDesc();
                    try
                    {
                        Mc.ClientUser.Util.Loger.GetInstance.LogBiz(request.MallID, request.UserID, "消费积分", $"消费积分失败：消费记录已被其他用户使用,占用UserID={consume.UserID}", "", request.Header.TraceID);
                    }
                    catch { }
                    return res;
                }
                else
                {
                    if (!string.IsNullOrEmpty(request.RefID) && !string.IsNullOrEmpty(consume.RefID))
                    {
                        if (request.RefID == consume.RefID)
                        {
                            //进入积分任务执行幂等积分
                        }
                        //else
                        //{
                        //    res.Code = CodeEnum.RepeatSubmit.GetValue();
                        //    res.Message = CodeEnum.RepeatSubmit.GetDesc();
                        //    return res;
                        //}
                    }
                }


                if (consume != null && !consume.IsComplate && (consume.Channel == 1 || consume.Channel == 5 || consume.Channel == 7))
                {
                    isUseNewPara = false;
                }

                if (isUseNewPara)
                {
                    if (!string.IsNullOrEmpty(request.TradeSerialNo))
                    {
                        consume.TradeSerialNo = request.TradeSerialNo;
                    }
                    if (!string.IsNullOrEmpty(request.TradeNO))
                    {
                        consume.TradeNO = request.TradeNO;
                    }
                    if (!string.IsNullOrEmpty(request.DeviceID))
                    {
                        consume.DeviceID = request.DeviceID;
                    }
                    if (request.Amount != 0)
                    {
                        consume.Amount = request.Amount;
                    }
                    if (!string.IsNullOrEmpty(request.Desc))
                    {
                        consume.Desc = request.Desc;
                    }
                    if (request.ShopID != 0)
                    {
                        consume.ShopID = request.ShopID;
                    }
                    if (!string.IsNullOrEmpty(request.ShopCode))
                    {
                        consume.ShopCode = request.ShopCode;
                    }
                    if (request.TradeTime.HasValue)
                    {
                        consume.TradeTime = request.TradeTime;
                    }
                    if (request.SubmitTime.HasValue)
                    {
                        consume.SubmitTime = request.SubmitTime;
                    }
                    if (request.ConsumePhotoList?.Count > 0)
                    {
                        consume.ConsumePhotoList = request.ConsumePhotoList;
                    }
                }
            }

            //将支付方式Paytype冗余到consumepay表中
            if (request.PayType > 0)
            {
                if (consumepaylist == null)
                {
                    consumepaylist = new List<ContractModel.ConsumePay>();
                    var consumepay = new ContractModel.ConsumePay()
                    {
                        Amount = request.Amount,
                        PayNo = "",
                        PayType = request.PayType,
                    };
                    consumepaylist.Add(consumepay);
                }
                else if (consumepaylist.Any(x => x.PayType.Equals(request.PayType)) == false)
                {
                    var consumepay = new ContractModel.ConsumePay()
                    {
                        Amount = request.Amount,
                        PayNo = "",
                        PayType = request.PayType,
                    };
                    consumepaylist.Add(consumepay);
                }
            }


            //2021-10-26 积分来源根据渠道转换
            ConsBonusOrigin consBonusOriginlocal = Mc.Consume.Business.ConsumeBusiness.GetConsBonusOriginByChannel(request.Channel, request.BonusChannel);
            //根据渠道执行
            switch (request.Channel)
            {
                case 1://平安付线上支付
                case 5://口碑线上支付
                case 7://新美大（美团）
                case 8://支付宝云Mall
                case 9://微信
                case 12://云闪付
                case 16://美团
                case 17://点评
                case 21://抖音来客

                    if (request.UserID <= 0)
                    {
                        res.Code = CodeEnum.ParamsError.GetValue();
                        res.Message = CodeEnum.ParamsError.GetDesc();
                        return res;
                    }

                    if (consume != null)
                    {
                        if (consume.IsComplate)
                        {
                            break;
                        }

                        consume.UserID = request.UserID;
                        consume.Channel = request.Channel;
                        consume.ConsBonusOrigin = consBonusOriginlocal;// (request.Channel == 1 ? ConsBonusOrigin.PaPay : request.Channel == 5 ? ConsBonusOrigin.AliPay : request.Channel == 7 ? ConsBonusOrigin.MeiTuan : request.Channel == 8 ? ConsBonusOrigin.TMallCloudMall : request.Channel == 9 ? ConsBonusOrigin.WeiXinMall : request.Channel == 10 ? ConsBonusOrigin.BonusMall : 0);
                        if (consume.PayType == 0)
                        {
                            consume.PayType = (request.PayType > 0 ? request.PayType : (request.Channel == 1 ? PayType.PaPay : request.Channel == 5 || request.Channel == 8 ? PayType.AliPay : request.Channel == 7 ? PayType.MeiTuan : request.Channel == 9 ? PayType.WeiXin : request.Channel == 12 ? PayType.Yunshanfu : 0));
                        }

                        consume.IsComplate = true;
                        break;
                    }

                    if (request.IsComplate)
                    {
                        consume = new Mc.ClientUser.Entity.Consumes.Consume()
                        {
                            MallID = request.MallID,
                            ShopID = request.ShopID,
                            ShopCode = request.ShopCode,
                            UserID = request.UserID,
                            Amount = request.Amount,
                            TradeNO = request.TradeNO,
                            TradeSerialNo = request.TradeSerialNo,
                            RefID = request.RefID,
                            TradeTime = request.TradeTime,
                            SubmitTime = request.SubmitTime,
                            DeviceID = request.DeviceID,
                            Channel = request.Channel,
                            Desc = request.Desc,
                            IsComplate = true,
                            Other = request.Other,
                            AppChannelID = request.AppChannelID,
                            AppChannelName = request.AppChannelName,
                            BusinessSourceID = request.BusinessSourceID,
                            BusinessSourceData = request.BusinessSourceData,
                            ConsBonusOrigin = consBonusOriginlocal,// (request.Channel == 1 ? ConsBonusOrigin.PaPay : request.Channel == 5 ? ConsBonusOrigin.AliPay : request.Channel == 7 ? ConsBonusOrigin.MeiTuan : request.Channel == 8 ? ConsBonusOrigin.TMallCloudMall : request.Channel == 9 ? ConsBonusOrigin.WeiXinMall : request.Channel == 10 ? ConsBonusOrigin.BonusMall : 0),
                            CreatorID = request.OpreateUserID,
                            Creator = request.OpreateUserName,
                            UpdatorID = request.OpreateUserID,
                            Updator = request.OpreateUserName,
                            PayType = (request.PayType > 0 ? request.PayType : (request.Channel == 1 ? PayType.PaPay : request.Channel == 5 || request.Channel == 8 ? PayType.AliPay : request.Channel == 7 ? PayType.MeiTuan : request.Channel == 9 ? PayType.WeiXin : request.Channel == 12 ? PayType.Yunshanfu : 0)),
                            ConsumePhotoList = request.ConsumePhotoList
                        };
                    }
                    else
                    {
                        consume = null;
                        if (!string.IsNullOrWhiteSpace(request.TradeNO))
                        {
                            var consUnfinished = await consumeUnfinishedRepo.GetAsync(t => t.MallID == request.MallID && t.TradeNO == request.TradeNO && t.UserID == request.UserID);
                            if (consUnfinished != null)
                            {
                                res.Code = CodeEnum.RepeatSubmit.GetValue();
                                res.Message = CodeEnum.RepeatSubmit.GetDesc();
                                return res;
                            }
                            ConsumeUnfinished consUfd = new ConsumeUnfinished()
                            {
                                MallID = request.MallID,
                                UserID = request.UserID,
                                TradeNO = request.TradeNO,
                                PayType = (request.PayType > 0 ? request.PayType : (request.Channel == 1 ? PayType.PaPay : request.Channel == 5 || request.Channel == 8 ? PayType.AliPay : request.Channel == 7 ? PayType.MeiTuan : request.Channel == 9 ? PayType.WeiXin : request.Channel == 12 ? PayType.Yunshanfu : 0))
                            };

                            await consumeUnfinishedRepo.InsertAsync(consUfd);
                        }
                    }

                    break;
                case 6://线下CRM
                case 2://Pos渠道
                    //if (string.IsNullOrEmpty(request.TradeNO))
                    //{
                    //    res.Code = CodeEnum.ParamsError.GetValue();
                    //    res.Message = CodeEnum.ParamsError.GetDesc();
                    //    return res;
                    //}

                    if (consume != null)
                    {
                        if (consume.IsComplate)
                        {
                            break;
                        }
                    }
                    else
                    {
                        consume = new Mc.ClientUser.Entity.Consumes.Consume()
                        {
                            MallID = request.MallID,
                            ShopID = request.ShopID,
                            ShopCode = request.ShopCode,
                            UserID = request.UserID,
                            Amount = request.Amount,
                            TradeNO = request.TradeNO,
                            TradeSerialNo = request.TradeSerialNo,
                            RefID = request.RefID,
                            TradeTime = request.TradeTime,
                            SubmitTime = request.SubmitTime,
                            DeviceID = request.DeviceID,
                            Channel = request.Channel,
                            Desc = request.Desc,
                            Other = request.Other,
                            AppChannelID = request.AppChannelID,
                            AppChannelName = request.AppChannelName,
                            BusinessSourceID = request.BusinessSourceID,
                            BusinessSourceData = request.BusinessSourceData,
                            ConsBonusOrigin = consBonusOriginlocal,//(request.Channel == 2 ? ConsBonusOrigin.Pos : request.Channel == 6 ? ConsBonusOrigin.CRM : 0),
                            PayType = request.PayType,
                            IsComplate = request.IsComplate,
                            CreatorID = request.OpreateUserID,
                            Creator = request.OpreateUserName,
                            UpdatorID = request.OpreateUserID,
                            Updator = request.OpreateUserName,
                            ConsumePhotoList = request.ConsumePhotoList
                        };
                    }
                    if (!string.IsNullOrWhiteSpace(request.TradeNO))
                    {
                        var consUnfinished2 = await consumeUnfinishedRepo.GetAsync(t => t.MallID == request.MallID && t.TradeNO == request.TradeNO);

                        if (consUnfinished2 != null)
                        {
                            consume.UserID = consUnfinished2.UserID;
                            consume.Channel = request.Channel;
                            consume.ConsBonusOrigin = consBonusOriginlocal;// (request.Channel == 2 ? ConsBonusOrigin.Pos : request.Channel == 6 ? ConsBonusOrigin.CRM : 0);
                            consume.IsComplate = true;
                            if (consume.PayType <= 0 && consUnfinished2.PayType > 0)
                            {
                                consume.PayType = consUnfinished2.PayType;
                            }
                        }
                    }

                    break;
                case 3://猫酷pos盒子渠道
                case 4://CRM后台渠道
                case 10://积分商城
                case 11://买单系统
                    if (request.UserID <= 0)
                    {
                        res.Code = CodeEnum.ParamsError.GetValue();
                        res.Message = CodeEnum.ParamsError.GetDesc();
                        return res;
                    }
                    if (consume != null)
                    {
                        if (request.Channel == 4 && (request.BonusChannel == ConsBonusOrigin.PhotoBonus || request.BonusChannel == ConsBonusOrigin.CRMRecord || request.BonusChannel == ConsBonusOrigin.AIPhotoBonus || request.BonusChannel == ConsBonusOrigin.BigPos))
                        {
                            if (!string.IsNullOrEmpty(request.RefID))
                            {
                                consume.RefID = request.RefID;
                            }
                            consume.Channel = request.Channel;
                            consume.ConsBonusOrigin = request.BonusChannel;
                        }
                        if (consume.IsComplate)
                        {
                            break;
                        }

                        consume.UserID = request.UserID;
                        consume.Channel = request.Channel;
                        consume.ConsBonusOrigin = consBonusOriginlocal;// (request.Channel == 3 ? ConsBonusOrigin.PosBox : request.Channel == 4 ? request.BonusChannel : request.Channel == 10 ? ConsBonusOrigin.BonusMall : request.Channel == 11 ? ConsBonusOrigin.PayBill : 0);
                        consume.IsComplate = true;
                        break;
                    }

                    consume = new Mc.ClientUser.Entity.Consumes.Consume()
                    {
                        MallID = request.MallID,
                        ShopID = request.ShopID,
                        ShopCode = request.ShopCode,
                        UserID = request.UserID,
                        Amount = request.Amount,
                        TradeNO = request.TradeNO,
                        TradeSerialNo = request.TradeSerialNo,
                        RefID = request.RefID,
                        TradeTime = request.TradeTime,
                        SubmitTime = request.SubmitTime,
                        DeviceID = request.DeviceID,
                        Channel = request.Channel,
                        Desc = request.Desc,
                        IsComplate = true,
                        Other = request.Other,
                        AppChannelID = request.AppChannelID,
                        AppChannelName = request.AppChannelName,
                        BusinessSourceID = request.BusinessSourceID,
                        BusinessSourceData = request.BusinessSourceData,
                        ConsBonusOrigin = consBonusOriginlocal,//(request.Channel == 3 ? ConsBonusOrigin.PosBox : request.Channel == 4 ? request.BonusChannel : request.Channel == 10 ? ConsBonusOrigin.BonusMall : request.Channel == 11 ? ConsBonusOrigin.PayBill : 0),
                        PayType = request.PayType,
                        CreatorID = request.OpreateUserID,
                        Creator = request.OpreateUserName,
                        UpdatorID = request.OpreateUserID,
                        Updator = request.OpreateUserName,
                        ConsumePhotoList = request.ConsumePhotoList
                    };
                    break;
                default:
                    break;
            }

            if (consume == null)
            {
                return res;
            }

            if (consume.ID > 0)
            {
                //consume.ConsBonusOrigin = request.BonusChannel;
                consume.UpdateTime = DateTime.Now;
                if (request.SubmitTime.HasValue)
                {
                    consume.SubmitTime = request.SubmitTime;
                }
                await consumeRepo.UpdateOneAsync(t => t.ID == consume.ID, consume);
            }
            else
            {
                string tradeid = "comsume_";
                tradeid += (await autoIncrementedRepo.GetIncValue(request.MallID, "Consume", "TradeID", 1, 1)).ToString();
                consume.TradeID = tradeid;
                consume.Creator = request.OpreateUserName;
                consume.CreatorID = request.OpreateUserID;
                consume.UpdatorID = request.OpreateUserID;
                consume.Updator = request.OpreateUserName;
                consume.TotalAmount = request.TotalAmount;
                consume.PromotionAmount = request.PromotionAmount;
                consume.ConsumePhotoList = request.ConsumePhotoList;
                //外币(当传入外币时，且外币不为人民币时，则传入的Amount即为外币金额，需要根据汇率进行转换为人民币)
                consume.Currency = request.Currency;
                consume.Multiplier = request.Multiplier;
                consume.NotBonus = request.NotBonus;

                var advanceConfig = await _advanceConfigRepo.GetAsync(x => x.MallID == request.MallID);
                if (advanceConfig != null && advanceConfig.AmountSupportForeign)
                {
                    //如果入参没有录入外币汇率，则取数据库配置
                    var _exchangeRateItemList = new List<Mc.ClientUser.Entity.Bonus.ExchangeRateItem>();
                    if (request.ExchangeRateItems == null || request.ExchangeRateItems.Count() <= 0)
                    {
                        if (advanceConfig.ExchangeRateItems != null && advanceConfig.ExchangeRateItems.Count > 0)
                        {
                            _exchangeRateItemList = advanceConfig.ExchangeRateItems;

                            request.ExchangeRateItems = ModelConverter.ConvertObject<List<Mc.ClientUser.Entity.Bonus.ExchangeRateItem>, List<ExchangeRateItem>>(_exchangeRateItemList);
                        }
                    }
                    else
                    {
                        _exchangeRateItemList = ModelConverter.ConvertObject<List<ExchangeRateItem>, List<Mc.ClientUser.Entity.Bonus.ExchangeRateItem>>(request.ExchangeRateItems);
                    }

                    request.CurrencyAmount = request.CurrencyAmount == 0 ? request.Amount : request.CurrencyAmount;
                    if (request.Currency == null || request.Currency == Currency.CNY)
                    {
                        consume.Currency = Currency.CNY;
                        consume.Amount = request.Amount;
                        consume.CurrencyAmount = request.CurrencyAmount;
                        consume.ExchangeRate = 1;
                        consume.ExchangeRateItems = _exchangeRateItemList;
                    }
                    else
                    {
                        if (_exchangeRateItemList == null || _exchangeRateItemList.Count() <= 0)
                        {
                            res.Code = CodeEnum.ConfigIsError.GetValue();
                            res.Message = "当录入外币时，需开启配置，并配置有效的汇率";
                            return res;
                        }
                        var _exchangeRateItem = _exchangeRateItemList.Where(x => x.SourceCurrency == Currency.CNY && x.TargetCurrency == request.Currency && x.RevExchangeRate.CompareTo(decimal.Zero) > 0).FirstOrDefault();
                        if (_exchangeRateItem == null)
                        {
                            res.Code = CodeEnum.ConfigIsError.GetValue();
                            res.Message = "当前外币未匹配到合适汇率";
                            return res;
                        }

                        //根据外币币种和汇率重新计算Amount
                        var cnyAmount = ((double)Math.Round(new decimal(request.CurrencyAmount) * _exchangeRateItem.RevExchangeRate, 2, MidpointRounding.AwayFromZero));
                        consume.Amount = request.Amount = cnyAmount;
                        consume.CurrencyAmount = request.CurrencyAmount;
                        consume.ExchangeRate = _exchangeRateItem.ExchangeRate;
                        consume.ExchangeRateItems = _exchangeRateItemList;
                    }
                }

                await consumeRepo.InsertAsync(consume);
                //生成支付单
                if (consumeprolist != null && consumeprolist.Count() > 0)
                {
                    foreach (var pro in consumeprolist)
                    {
                        var consumepro = new ClientUser.Entity.Consumes.ConsumePromotion()
                        {
                            MallID = consume.MallID,
                            ConsumeID = consume.ID,
                            TradeID = consume.TradeID,
                            TradeNO = consume.TradeNO,
                            TradeSerialNo = consume.TradeSerialNo,
                            Amount = pro.Amount,
                            No = pro.No,
                            PromotionType = pro.PromotionType,
                            RuleNo = pro.RuleNo,
                            Desc = pro.Desc,
                        };
                        await consumePromotionRepo.InsertAsync(consumepro);
                    }
                }
                //生成优惠单
                if (consumepaylist != null && consumepaylist.Count() > 0)
                {
                    foreach (var pay in consumepaylist)
                    {
                        var consumepay = new ClientUser.Entity.Consumes.ConsumePay()
                        {
                            MallID = consume.MallID,
                            ConsumeID = consume.ID,
                            TradeID = consume.TradeID,
                            TradeNO = consume.TradeNO,
                            TradeSerialNo = consume.TradeSerialNo,
                            Amount = pay.Amount,
                            PayNo = pay.PayNo,
                            PayType = pay.PayType,
                        };
                        await consumePayRepo.InsertAsync(consumepay);
                    }

                }

                //生成Sku
                if (consumeSkuList != null && consumeSkuList.Count > 0)
                {
                    foreach (var sku in consumeSkuList)
                    {
                        var consumeSku = new ClientUser.Entity.Consumes.ConsumeSku()
                        {
                            MallID = consume.MallID,
                            ConsumeID = consume.ID,
                            TradeID = consume.TradeID,
                            ShopName = sku.ShopName,
                            ShopType = sku.ShopType,
                            ShopNumber = sku.ShopNumber,
                            SkuNumber = sku.SkuNumber,
                            ShopUnitCost = sku.ShopUnitCost,
                            ShopTotalPrice = sku.ShopTotalPrice,
                            DiscountsAmount = sku.DiscountsAmount,
                            DealWithAmount = sku.DealWithAmount,
                            Remark = sku.Remark
                        };

                        await consumeSkuRepo.InsertAsync(consumeSku);
                    }
                }

            }

            res.Data = new ConsumeBonus()
            {
                TradeID = consume.TradeID
            };

            #region 消费事件

            if (consume.IsComplate)
            {
                //数据写入消费队列
                if (!consume.IsMQ)
                {
                    ClientUser.MQ.Model.MQConsume mqconsume = new ClientUser.MQ.Model.MQConsume()
                    {
                        MallID = consume.MallID,
                        Amount = consume.Amount,
                        AppChannelID = consume.AppChannelID,
                        AppChannelName = consume.AppChannelName,
                        Channel = consume.Channel,
                        ConsBonusOrigin = consume.ConsBonusOrigin,
                        PayType = consume.PayType,
                        Desc = consume.Desc,
                        DeviceID = consume.DeviceID,
                        IsComplate = consume.IsComplate,
                        Other = consume.Other,
                        RefID = consume.RefID,
                        ShopCode = consume.ShopCode,
                        ShopID = consume.ShopID,
                        TradeID = consume.TradeID,
                        TradeNO = consume.TradeNO,
                        TradeSerialNo = consume.TradeSerialNo,
                        TradeTime = consume.TradeTime,
                        UserID = consume.UserID,
                        BusinessSourceID = consume.BusinessSourceID,
                        BusinessSourceData = consume.BusinessSourceData,
                    };
                    try
                    {
                        ConsumePub.Pub(mqconsume);
                        //Mc.ClientUser.MQ.MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqconsume), "userconsume", "event_exchange");
                        consume.IsMQ = true;
                    }
                    catch (Exception ex)
                    {
                        consume.IsMQ = false;
                        consume.MQErr = ex.Message;
                    }
                    await consumeRepo.UpdateOneAsync(t => t.ID == consume.ID, ConsumeRepo.Update.Set("IsMQ", consume.IsMQ).Set("MQErr", consume.MQErr));
                }
            }

            #endregion

            //积分操作
            if (consume.IsComplate == true && consume.Amount >= 0 && consume.TradeTime.HasValue && consume.UserID > 0 && (consume.ShopID > 0 || !string.IsNullOrEmpty(consume.ShopCode)))
            {
                if (request.UserID > 0 && request.UserID != consume.UserID)
                {
                    res.Code = CodeEnum.OrderIsUsedByOtherUsers.GetValue();
                    res.Message = CodeEnum.OrderIsUsedByOtherUsers.GetDesc();
                    try
                    {
                        Mc.ClientUser.Util.Loger.GetInstance.LogBiz(request.MallID, request.UserID, "消费积分", $"消费积分失败：消费记录已被其他用户使用，占用UserID={consume.UserID}", "", request.Header.TraceID);
                    }
                    catch { }
                    return res;
                }
                if (request.BonusChannel == ConsBonusOrigin.BigPos || !string.IsNullOrEmpty(request.AppChannelID) || request.BonusChannel == ConsBonusOrigin.AIPhotoBonus)
                {
                    ClientUser.Service.ContractModel.GetConsumeBonusRequest consRequest = new ClientUser.Service.ContractModel.GetConsumeBonusRequest()
                    {
                        MallID = consume.MallID,
                        ShopID = consume.ShopID,
                        ShopCode = consume.ShopCode,
                        UserID = consume.UserID,
                        Amount = consume.Amount,
                        TradeID = consume.TradeID,
                        TradeNo = consume.TradeNO,
                        TradeSerialNo = consume.TradeSerialNo,
                        DeviceID = consume.DeviceID,
                        TradeTime = consume.TradeTime.Value,
                        SubmitTime = consume.SubmitTime,
                        Desc = consume.Desc,
                        Other = consume.Other,
                        ConsBonusOrigin = consume.ConsBonusOrigin,
                        PayType = consume.PayType,
                        AppChannelID = consume.AppChannelID,
                        AppChannelName = consume.AppChannelName,
                        BusinessSourceID = consume.BusinessSourceID,
                        BusinessSourceData = consume.BusinessSourceData,
                        OpreateUserID = request.OpreateUserID,
                        OpreateUserName = request.OpreateUserName,
                        TotalAmount = consume.TotalAmount,
                        PromotionAmount = consume.PromotionAmount,
                        ConsumePromotionList = (consumeprolist != null && consumeprolist.Count > 0 ? ModelConverter.ConvertObject<List<ContractModel.ConsumePromotion>, List<ClientUser.Service.ContractModel.ConsumePromotion>>(consumeprolist) : null),
                        ConsumePayList = (consumepaylist != null && consumepaylist.Count > 0 ? ModelConverter.ConvertObject<List<ContractModel.ConsumePay>, List<ClientUser.Service.ContractModel.ConsumePay>>(consumepaylist) : null),
                        ConsumeSkuList = (consumeSkuList != null && consumeSkuList.Count > 0 ? ModelConverter.ConvertObject<List<ContractModel.ConsumeSku>, List<ClientUser.Service.ContractModel.ConsumeSku>>(consumeSkuList) : null),
                        ConsumePhotoList = consume.ConsumePhotoList,

                        Currency = consume.Currency,
                        CurrencyAmount = consume.CurrencyAmount,
                        ExchangeRate = consume.ExchangeRate,
                        ExchangeRateItems = (consume.ExchangeRateItems != null && consume.ExchangeRateItems.Count > 0 ? ModelConverter.ConvertObject<List<Mc.ClientUser.Entity.Bonus.ExchangeRateItem>, List<ClientUser.Service.ContractModel.ExchangeRateItem>>(consume.ExchangeRateItems) : null),
                        Multiplier = consume.Multiplier,
                        NotBonus = consume.NotBonus,
                    };
                    var consBonusRes = await Mc.ClientUser.Service.ConsumeService.GetConsumeBonus(consRequest); // Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeBonus(consRequest);

                    var consBus = await consumeBusinessRepo.GetAsync(t => t.ConsumeID == consume.ID);
                    if (consBus == null)
                    {
                        consBus = new ConsumeBusiness()
                        {
                            ConsumeID = consume.ID,
                            MallID = consume.MallID,
                            UserID = consume.UserID,
                            BusinessType = 1,
                        };
                    }

                    if (consBonusRes.Code == CodeEnum.Success.GetValue())
                    {
                        consBus.BusinessStatus = true;
                        res.Data = ModelConverter.ConvertObject<ClientUser.Service.ContractModel.ConsumeBonus, ConsumeBonus>(consBonusRes.Data);
                        try
                        {
                            Mc.ClientUser.Util.Loger.GetInstance.LogBiz(request.MallID, request.UserID, "消费积分", "消费积分成功：直接发放积分成功", "", request.Header.TraceID);
                        }
                        catch { }
                    }
                    else
                    {
                        if (consBonusRes.Code == 2101 && consBonusRes.Data != null)
                        {
                            res.Data = ModelConverter.ConvertObject<ClientUser.Service.ContractModel.ConsumeBonus, ConsumeBonus>(consBonusRes.Data);
                        }
                        consBus.BusinessStatus = false;
                        consBus.ErrMessage = consBonusRes.Message;

                        res.Code = consBonusRes.Code;
                        res.Message = consBonusRes.Message;
                        try
                        {
                            Mc.ClientUser.Util.Loger.GetInstance.LogBiz(request.MallID, request.UserID, "消费积分", $"消费积分失败：直接发放积分失败，Code={consBonusRes.Code}，Message={consBonusRes.Message}", "", request.Header.TraceID);
                        }
                        catch { }
                    }

                    if (consBus.ID > 0)
                    {
                        consBus.UpdateTime = DateTime.Now;
                        await consumeBusinessRepo.FindOneAndUpdateAsync(t => t.ID == consBus.ID, consBus);
                    }
                    else
                    {
                        await consumeBusinessRepo.InsertAsync(consBus);
                    }
                }
                else
                {
                    ConsumeBonusCallBackTacticContext context = new ConsumeBonusCallBackTacticContext(consume.MallID, consume.ConsBonusOrigin);
                    var callbackres = await context.PreTactic(consume);

                    var eventbt = await eventBusTaskRepo.GetAsync(t => t.MallID == consume.MallID && t.RefID == consume.ID);
                    if (eventbt == null)
                    {
                        //加入任务列表
                        EventBusTask ebtEntity = new EventBusTask()
                        {
                            RefID = consume.ID,
                            ExternalRefID = consume.RefID,
                            ProcessState = ProcessState.NotProcess,
                            BusinessType = 1,
                            BusinessChannel = consume.ConsBonusOrigin.GetValue(),
                            MallID = consume.MallID,
                        };

                        await eventBusTaskRepo.InsertAsync(ebtEntity);
                        try
                        {
                            Mc.ClientUser.Util.Loger.GetInstance.LogBiz(request.MallID, request.UserID, "消费积分", "消费积分进入异步处理：创建EventBusTask任务", "", request.Header.TraceID);
                        }
                        catch { }
                    }
                    else if (eventbt.ProcessState == ProcessState.Fail)
                    {
                        await eventBusTaskRepo.UpdateOneAsync(t => t.ID == eventbt.ID, EventBusTaskRepo.Update.Set("ProcessState", ProcessState.NotProcess).Set("UpdateTime", DateTime.Now).Set("ErrMessage", "").Set("RunNumber", 0).Set("RunTime", DateTime.Now).Set(t => t.IsLocked, false));
                        try
                        {
                            Mc.ClientUser.Util.Loger.GetInstance.LogBiz(request.MallID, request.UserID, "消费积分", "消费积分异步处理：重新激活失败的任务", "", request.Header.TraceID);
                        }
                        catch { }
                    }
                }
            }

            return res;
        }

        /// <summary>
        /// /消费接库v2，支持多种支付方式，多种优惠方式
        /// </summary>
        /// <param name="requestV2"></param>
        /// <returns></returns>
        public static async Task<ConsumeResponse> ConsumeV2(ConsumeRequestV2 requestV2)
        {
            ConsumeResponse res = new ConsumeResponse();
            if (requestV2 != null)
            {
                ConsumeRequest request = ModelConverter.ConvertObject<ConsumeRequestV2, ConsumeRequest>(requestV2);
                request.Amount = requestV2.PayAmount;
                if (request.PayType == 0 && requestV2.ConsumePayList?.Count > 0)
                {
                    request.PayType = requestV2.ConsumePayList.FirstOrDefault().PayType;
                }
                //if (requestV2.ConsumePayList != null && requestV2.ConsumePayList.Count > 0)
                //{
                //    request.PayType = requestV2.ConsumePayList.FirstOrDefault().PayType;
                //}
                res = await Consume(request, requestV2.ConsumePromotionList, requestV2.ConsumePayList, requestV2.ConsumeSkuList);
            }
            else
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
            }
            return res;
        }

        /// <summary>
        /// 消费接口ForOpen
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        //public static async Task<ConsumeResponse> ConsumeForOpen(ConsumeRequest request)
        //{
        //    ConsumeResponse res = new ConsumeResponse();
        //    if (request == null ||  request.Channel <= 0)
        //    {
        //        res.Code = CodeEnum.ParamsError.GetValue();
        //        res.Message = CodeEnum.ParamsError.GetDesc();
        //        return res;
        //    }

        //    //判断渠道为CRM后台
        //    if (request.Channel == 4)
        //    {
        //        if (request.MallID <= 0 || request.Amount <= 0 || !request.TradeTime.HasValue || request.UserID <= 0 || (request.ShopID <= 0 && string.IsNullOrEmpty(request.ShopCode)))
        //        {
        //            res.Code = CodeEnum.ParamsError.GetValue();
        //            res.Message = CodeEnum.ParamsError.GetDesc();
        //            return res;
        //        }

        //        var cons=await consumeRepo.GetAsync(t => t.MallID==request.MallID&&(t.ShopID==request.ShopID||t.ShopCode==request.ShopCode)&&t.Amount==request.Amount&&t.TradeTime==t.TradeTime);

        //        if (cons == null)
        //        {
        //            Mc.ClientUser.Entity.Consumes.Consume entity = new Mc.ClientUser.Entity.Consumes.Consume()
        //            {
        //                MallID = request.MallID,
        //                ShopID = request.ShopID,
        //                ShopCode = request.ShopCode,
        //                UserID = request.UserID,
        //                Amount = request.Amount,
        //                TradeNO = request.TradeNO,
        //                TradeSerialNo = request.TradeSerialNo,
        //                TradeTime = request.TradeTime,
        //                DeviceID = request.DeviceID,
        //                Channel = request.Channel,
        //                IsComplate = true
        //            };

        //            await consumeRepo.InsertAsync(entity);

        //            ClientUser.Service.ContractModel.GetConsumeBonusRequest consRequest = new ClientUser.Service.ContractModel.GetConsumeBonusRequest()
        //            {
        //                MallID = request.MallID,
        //                ShopID = request.ShopID,
        //                ShopCode = request.ShopCode,
        //                UserID = request.UserID,
        //                Amount = request.Amount,
        //                TradeSerialNo = request.TradeSerialNo,
        //                DeviceID = request.DeviceID,
        //                TradeTime = request.TradeTime.Value,
        //                ConsBonusOrigin =request.BonusChannel
        //            };
        //            var consBonusRes = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeBonus(consRequest);

        //            ConsumeBusiness cbEntity = new ConsumeBusiness()
        //            {
        //                ConsumeID = entity.ID,
        //                MallID = request.MallID,
        //                UserID = request.UserID,
        //                BusinessType = 1,
        //            };

        //            if (consBonusRes.Code == CodeEnum.Success.GetValue())
        //            {
        //                cbEntity.BusinessStatus = true;
        //                res.Data = ModelConverter.ConvertObject<ClientUser.Service.ContractModel.ConsumeBonus, ConsumeBonus>(consBonusRes.Data);
        //            }
        //            else
        //            {
        //                cbEntity.BusinessStatus = false;
        //                cbEntity.ErrMessage = consBonusRes.Message;
        //            }

        //            await consumeBusinessRepo.InsertAsync(cbEntity);
        //        }
        //        else
        //        {
        //            if (cons.IsComplate)
        //                return res;

        //            cons.UserID = request.UserID;
        //            cons.UpdateTime = DateTime.Now;

        //            await consumeRepo.FindOneAndUpdateAsync(t=>t.ID==cons.ID,cons);

        //            if (cons != null)
        //            {
        //                ClientUser.Service.ContractModel.GetConsumeBonusRequest consRequest = new ClientUser.Service.ContractModel.GetConsumeBonusRequest()
        //                {
        //                    MallID = cons.MallID,
        //                    ShopID = cons.ShopID,
        //                    ShopCode = cons.ShopCode,
        //                    UserID = cons.UserID,
        //                    Amount = cons.Amount,
        //                    TradeSerialNo = cons.TradeSerialNo,
        //                    DeviceID = cons.DeviceID,
        //                    TradeTime = cons.TradeTime.Value,
        //                    ConsBonusOrigin = ConsBonusOrigin.Pos
        //                };
        //                var consBonusRes = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeBonus(consRequest);

        //                ConsumeBusiness cbEntity = new ConsumeBusiness()
        //                {
        //                    ConsumeID = cons.ID,
        //                    MallID = request.MallID,
        //                    UserID = request.UserID,
        //                    BusinessType = 1,
        //                };

        //                if (consBonusRes.Code == CodeEnum.Success.GetValue())
        //                {
        //                    cbEntity.BusinessStatus = true;
        //                    res.Data = ModelConverter.ConvertObject<ClientUser.Service.ContractModel.ConsumeBonus, ConsumeBonus>(consBonusRes.Data);
        //                }
        //                else
        //                {
        //                    cbEntity.BusinessStatus = false;
        //                    cbEntity.ErrMessage = consBonusRes.Message;
        //                }

        //                await consumeBusinessRepo.InsertAsync(cbEntity);
        //            }
        //        }
        //    }

        //    if (request == null || request.MallID <= 0 || string.IsNullOrEmpty(request.TradeNO) || (request.ShopID <= 0 && string.IsNullOrEmpty(request.ShopCode)) || request.Channel == 0)
        //    {
        //        res.Code = CodeEnum.ParamsError.GetValue();
        //        res.Message = CodeEnum.ParamsError.GetDesc();
        //        return res;
        //    }
        //    var shopValue = request.ShopID > 0 ? request.ShopID.ToString() : !string.IsNullOrEmpty(request.ShopCode) ? request.ShopCode : "";
        //    var uniqueIdentify = string.Format("{0}{1}{2}", request.MallID, shopValue, request.TradeNO);

        //    var consume = await consumeRepo.GetAsync(t => t.UniqueIdentify == uniqueIdentify);
        //    if (consume == null)
        //    {
        //        Mc.ClientUser.Entity.Consumes.Consume entity = new Mc.ClientUser.Entity.Consumes.Consume()
        //        {
        //            UniqueIdentify = uniqueIdentify,
        //            MallID = request.MallID,
        //            ShopID = request.ShopID,
        //            ShopCode = request.ShopCode,
        //            UserID = request.UserID,
        //            Amount = request.Amount,
        //            TradeNO = request.TradeNO,
        //            TradeSerialNo = request.TradeSerialNo,
        //            TradeTime = request.TradeTime,
        //            DeviceID = request.DeviceID,
        //            Channel = request.Channel,
        //            IsComplate = request.IsComplate
        //        };

        //        switch (request.Channel)
        //        {
        //            case 1:
        //                entity.PayChannelIsOk = true;
        //                break;
        //            case 2:
        //                entity.PosChannelIsOk = true;
        //                break;
        //            default:
        //                break;
        //        }

        //        await consumeRepo.InsertAsync(entity);

        //        if (request.IsComplate)
        //        {
        //            if (request.UserID <= 0 || request.Amount <= 0 || !request.TradeTime.HasValue)
        //            {
        //                res.Code = CodeEnum.ParamsError.GetValue();
        //                res.Message = CodeEnum.ParamsError.GetDesc();
        //                return res;
        //            }

        //            ClientUser.Service.ContractModel.GetConsumeBonusRequest consRequest = new ClientUser.Service.ContractModel.GetConsumeBonusRequest()
        //            {
        //                MallID = request.MallID,
        //                ShopID = request.ShopID,
        //                ShopCode = request.ShopCode,
        //                UserID = request.UserID,
        //                Amount = request.Amount,
        //                TradeSerialNo = request.TradeSerialNo,
        //                DeviceID = request.DeviceID,
        //                TradeTime = request.TradeTime.Value,
        //                ConsBonusOrigin = ConsBonusOrigin.Pos
        //            };
        //            var consBonusRes = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeBonus(consRequest);

        //            ConsumeBusiness cbEntity = new ConsumeBusiness()
        //            {
        //                ConsumeID = entity.ID,
        //                MallID = request.MallID,
        //                UserID = request.UserID,
        //                BusinessType = 1,
        //            };

        //            if (consBonusRes.Code == CodeEnum.Success.GetValue())
        //            {
        //                cbEntity.BusinessStatus = true;
        //                res.Data = ModelConverter.ConvertObject<ClientUser.Service.ContractModel.ConsumeBonus, ConsumeBonus>(consBonusRes.Data);
        //            }
        //            else
        //            {
        //                cbEntity.BusinessStatus = false;
        //                cbEntity.ErrMessage = consBonusRes.Message;
        //            }

        //            await consumeBusinessRepo.InsertAsync(cbEntity);
        //        }
        //    }
        //    else
        //    {
        //        if (consume.IsComplate)
        //        {
        //            return res;
        //        }

        //        switch (request.Channel)
        //        {
        //            case 1:
        //                if (request.UserID <= 0 || !request.TradeTime.HasValue)
        //                {
        //                    res.Code = CodeEnum.ParamsError.GetValue();
        //                    res.Message = CodeEnum.ParamsError.GetDesc();
        //                    return res;
        //                }
        //                consume.UserID = request.UserID;
        //                consume.PayChannelIsOk = true;
        //                consume.UpdateTime = DateTime.Now;
        //                break;
        //            case 2:
        //                if (request.Amount <= 0 || !request.TradeTime.HasValue)
        //                {
        //                    res.Code = CodeEnum.ParamsError.GetValue();
        //                    res.Message = CodeEnum.ParamsError.GetDesc();
        //                    return res;
        //                }
        //                consume.Amount = request.Amount;
        //                consume.TradeSerialNo = request.TradeSerialNo;
        //                consume.TradeTime = request.TradeTime;
        //                consume.PosChannelIsOk = true;
        //                consume.UpdateTime = DateTime.Now;
        //                break;
        //            default:
        //                break;
        //        }

        //        if (consume.PayChannelIsOk && consume.PosChannelIsOk)
        //            consume.IsComplate = true;

        //        var cons = await consumeRepo.FindOneAndUpdateAsync(t => t.ID == consume.ID, consume);

        //        if (cons != null && cons.PayChannelIsOk && cons.PosChannelIsOk)
        //        {
        //            ClientUser.Service.ContractModel.GetConsumeBonusRequest consRequest = new ClientUser.Service.ContractModel.GetConsumeBonusRequest()
        //            {
        //                MallID = cons.MallID,
        //                ShopID = cons.ShopID,
        //                ShopCode = cons.ShopCode,
        //                UserID = cons.UserID,
        //                Amount = cons.Amount,
        //                TradeSerialNo = cons.TradeSerialNo,
        //                DeviceID = cons.DeviceID,
        //                TradeTime = cons.TradeTime.Value,
        //                ConsBonusOrigin = ConsBonusOrigin.Pos
        //            };
        //            var consBonusRes = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeBonus(consRequest);

        //            ConsumeBusiness cbEntity = new ConsumeBusiness()
        //            {
        //                ConsumeID = cons.ID,
        //                MallID = request.MallID,
        //                UserID = request.UserID,
        //                BusinessType = 1,
        //            };

        //            if (consBonusRes.Code == CodeEnum.Success.GetValue())
        //            {
        //                cbEntity.BusinessStatus = true;
        //                res.Data = ModelConverter.ConvertObject<ClientUser.Service.ContractModel.ConsumeBonus, ConsumeBonus>(consBonusRes.Data);
        //            }
        //            else
        //            {
        //                cbEntity.BusinessStatus = false;
        //                cbEntity.ErrMessage = consBonusRes.Message;
        //            }

        //            await consumeBusinessRepo.InsertAsync(cbEntity);
        //        }
        //    }

        //    return res;
        //}

        /// <summary>
        /// 获取消费列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetConsumeListResponse> GetConsumeList(GetConsumeListRequest request)
        {
            GetConsumeListResponse res = new GetConsumeListResponse();
            res.Data = new ConsumeCModel();
            res.Data.consumeHistoryList = new List<ConsumeHistoryModel>();
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var list = await consBonusHistoryRepo.GetListWeb(request.MallID, request.ShopID, request.UserID, request.ConsumeStartTime, request.ConsumeEndTime, request.TradeSerialNo, request.CreateStartTime, request.CreateEndTime, request.ConsBonusOrigin,request.BonusVerifyStatus,request.PayType, request.PageIndex, request.PageSize);
            res.Data.Count = await consBonusHistoryRepo.GetCountWeb(request.MallID, request.ShopID, request.UserID, request.ConsumeStartTime, request.ConsumeEndTime, request.TradeSerialNo, request.CreateStartTime, request.CreateEndTime, request.ConsBonusOrigin,request.BonusVerifyStatus,request.PayType);
            if (list == null || list.Count == 0)
            {
                return res;
            }

            var tradeIDList = list.Select(t => t.TradeID).Distinct().ToList();
            var consumeList = await consumeRepo.GetListAsync(t => t.MallID == request.MallID && tradeIDList.Contains(t.TradeID));
            List<ClientUser.Entity.Consumes.ConsumeSku> consumeSkus = null;
            List<ClientUser.Entity.Consumes.ConsumePay> consumePays = null;
            List<ClientUser.Entity.Consumes.ConsumePromotion> consumePromotions = null;
            if (consumeList?.Count > 0)
            {
                var consumeIDList = consumeList.Select(t => t.ID).ToList();
                consumeSkus = await consumeSkuRepo.GetListAsync(t => consumeIDList.Contains(t.ConsumeID) && t.Status == Mc.Mall.Enum.Status.Normal);
                consumePays = await consumePayRepo.GetListAsync(t => consumeIDList.Contains(t.ConsumeID));
                consumePromotions = await consumePromotionRepo.GetListAsync(t => consumeIDList.Contains(t.ConsumeID));
            }
            if (consumeList == null)
            {
                consumeList = new List<ClientUser.Entity.Consumes.Consume>();
            }
            if (consumeSkus == null)
            {
                consumeSkus = new List<ClientUser.Entity.Consumes.ConsumeSku>();
            }
            if (consumePays == null)
            {
                consumePays = new List<ClientUser.Entity.Consumes.ConsumePay>();
            }
            if (consumePromotions == null)
            {
                consumePromotions = new List<ClientUser.Entity.Consumes.ConsumePromotion>();
            }
            foreach (var item in list)
            {
                List<ClientUser.Entity.Consumes.ConsumeSku> consumeSkuList = null;
                List<ClientUser.Entity.Consumes.ConsumePay> consumePayList = null;
                List<ClientUser.Entity.Consumes.ConsumePromotion> consumePromotionList = null;
                var consume = consumeList.FirstOrDefault(t => t.MallID == item.MallID && t.TradeID == item.TradeID);
                if (consume != null)
                {
                    consumeSkuList = consumeSkus.Where(t => t.ConsumeID == consume.ID).ToList();
                    consumePayList = consumePays.Where(t => t.ConsumeID == consume.ID).ToList();
                    consumePromotionList = consumePromotions.Where(t => t.ConsumeID == consume.ID).ToList();
                }

                //var consume = await consumeRepo.GetAsync(t => t.MallID == item.MallID && t.TradeID == item.TradeID);
                //var consumeSkuList = await consumeSkuRepo.GetListAsync(t => t.MallID == item.MallID && t.TradeID == item.TradeID && t.Status == Mc.Mall.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                //var consumePayList = await consumePayRepo.GetListAsync(t => t.TradeID == item.TradeID, readPreference: ReadPreference.PrimaryPreferred);
                //var consumePromotionList = await consumePromotionRepo.GetListAsync(t => t.TradeID == item.TradeID, readPreference: ReadPreference.PrimaryPreferred);
                res.Data.consumeHistoryList.Add(new ConsumeHistoryModel()
                {
                    ID = item.ID,
                    ShopID = item.ShopID.HasValue ? item.ShopID.Value : 0,
                    ShopCode = item.ShopCode,
                    ShopName = item.ShopName,
                    Amount = item.Amount,
                    RealAmount=item.RealAmount,
                    ReturnAmount=item.ReturnAmount,
                    TradeNO = item.TradeNo,
                    TradeID = item.TradeID,
                    TradeSerialNo = item.TradeSerialNo,
                    TradeTime = item.TradeTime,
                    DeviceID = item.DeviceID,
                    CreateTime = item.CreateTime,
                    MallID = item.MallID,
                    UserID = item.UserID,
                    CardNo = item.CardNo,
                    Mobile = item.Mobile,
                    Bonus = item.Bonus,
                    TotalAmount = consume != null ? consume.TotalAmount : 0,
                    PromotionAmount = consume != null ? consume.PromotionAmount : 0,
                    Other = consume != null ? consume.Other : "",
                    ConsumeSkuList = (consumeSkuList != null && consumeSkuList.Count > 0 ? ModelConverter.ConvertObject<List<Mc.ClientUser.Entity.Consumes.ConsumeSku>, List<ConsumeSkuCModel>>(consumeSkuList) : null),
                    ConsumePayList = (consumePayList != null && consumePayList.Count > 0 ? ModelConverter.ConvertObject<List<Mc.ClientUser.Entity.Consumes.ConsumePay>, List<ConsumePayCModel>>(consumePayList) : null),
                    ConsumePromotionList = (consumePromotionList != null && consumePromotionList.Count > 0 ? ModelConverter.ConvertObject<List<Mc.ClientUser.Entity.Consumes.ConsumePromotion>, List<ConsumePromotionCModel>>(consumePromotionList) : null),
                    AuditStatus = item.AuditStatus,
                    DataStatus = item.DataStatus,
                    PayType = consume != null ? consume.PayType : 0,
                    Desc=item.Desc
                });
            }

            return res;
        }

        public static async Task<GetConsumeListResponseForOpen> GetConsumeListForOpen(GetConsumeListRequestForOpen request)
        {
            GetConsumeListResponseForOpen res = new GetConsumeListResponseForOpen();
            res.Data = new ConsumeCModelForOpen();
            res.Data.consumeHistoryList = new List<ConsumeHistoryModelForOpen>();
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            request.PageSize = request.PageSize == 0 ? 10 : request.PageSize;//默认十条

            //分页数据单页获取最大量不超过50条
            if (request.PageSize > 50)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = "单页获取最大量不超过50条";
                return res;
            }

            if(request.ShopID==0 && string.IsNullOrEmpty(request.ShopCode) == false)
            {
                var shop = await shopRepo.GetAsync(x => x.MallID == request.MallID && x.ShopCode == request.ShopCode && x.Status == Mall.Enum.Status.Normal);
                if (shop == null)
                {
                    //优先查正常状态的商户，如果查不到时，其它状态的商户也支持查询
                    shop = await shopRepo.GetAsync(x => x.MallID == request.MallID && x.ShopCode == request.ShopCode);
                }

                request.ShopID = shop.ID;
            }

            //会员与商户至少有一个入参值（即接口满足的场景为：查个人消费、查商户消费、查个人在指定商户下的消费）
            if (request.UserID == 0 && string.IsNullOrEmpty(request.Mobile) && request.ShopID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = "请指定会员或商户";
                return res;
            }
            long? id = null;
            if (request.PagingID > 0)
                id = request.PagingID;

            var list = await consBonusHistoryRepo.GetListWebForOpen(request.MallID, request.ShopID, request.UserID, request.Mobile, request.ConsumeStartTime, request.ConsumeEndTime, request.TradeSerialNo, request.CreateStartTime, request.CreateEndTime, request.ConsBonusOrigin, request.BonusVerifyStatusList, id, request.PageSize);
            res.Data.Count = await consBonusHistoryRepo.GetCountWebForOpen(request.MallID, request.ShopID, request.UserID, request.Mobile, request.ConsumeStartTime, request.ConsumeEndTime, request.TradeSerialNo, request.CreateStartTime, request.CreateEndTime, request.ConsBonusOrigin, request.BonusVerifyStatusList, id);
            if (list == null || list.Count == 0)
            {
                return res;
            }
            res.Data.PagingID = list[list.Count - 1].ID;

            var tradeIDList = list.Select(t => t.TradeID).Distinct().ToList();
            var consumeList = await consumeRepo.GetListAsync(t => t.MallID == request.MallID && tradeIDList.Contains(t.TradeID));
            foreach (var item in list)
            {
                var consume = consumeList.FirstOrDefault(t => t.MallID == item.MallID && t.TradeID == item.TradeID);
               
                res.Data.consumeHistoryList.Add(new ConsumeHistoryModelForOpen()
                {
                    ID = item.ID,
                    ShopID = item.ShopID.HasValue ? item.ShopID.Value : 0,
                    ShopCode = item.ShopCode,
                    ShopName = item.ShopName,
                    Amount = item.Amount,
                    RealAmount = item.RealAmount,
                    ReturnAmount = item.ReturnAmount,
                    TradeNO = item.TradeNo,
                    TradeID = item.TradeID,
                    TradeSerialNo = item.TradeSerialNo,
                    TradeTime = item.TradeTime,
                    DeviceID = item.DeviceID,
                    CreateTime = item.CreateTime,
                    MallID = item.MallID,
                    UserID = item.UserID,
                    CardNo = item.CardNo,
                    Mobile = item.Mobile,
                    Bonus = item.Bonus,
                    TotalAmount = consume != null ? consume.TotalAmount : 0,
                    PromotionAmount = consume != null ? consume.PromotionAmount : 0,
                    Other = consume != null ? consume.Other : "",
                    AuditStatus = item.AuditStatus,
                    DataStatus = item.DataStatus
                });
            }

            return res;

        }

        /// <summary>
        /// 获取消费数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetConsumeResponse> GetConsume(GetConsumeRequest request)
        {
            GetConsumeResponse res = new GetConsumeResponse();
            //res.Data = new ConsumeHistoryModel();

            if (request.SerialNumberStrong == null && request.SerialNumberWeak == null)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            long mallid = 0;
            if (request.SerialNumberStrong != null)
            {
                mallid = request.SerialNumberStrong.MallID;
            }
            else if (request.SerialNumberWeak != null)
            {
                mallid = request.SerialNumberWeak.MallID;
            }

            var mall = await mallRepo.GetAsync(t => t.ID == mallid);
            if (mall != null && mall.Status != Mall.Enum.Status.Normal)
            {
                res.Code = CodeEnum.MallNotNormal.GetValue();
                res.Message = CodeEnum.MallNotNormal.GetDesc();
                return res;
            }

            var cons = await Mc.Consume.Business.ConsumeBusiness.GetConsumeHistory(request.SerialNumberStrong, request.SerialNumberWeak);
            if (cons == null)
            {
                return res;
            }

            var consBonus = await consBonusHistoryRepo.GetAsync(t => t.MallID == mallid && t.TradeID == cons.TradeID, readPreference: ReadPreference.PrimaryPreferred);
            if (consBonus == null)
            {
                return res;
            }

            var consumeSkuList = await consumeSkuRepo.GetListAsync(t => t.ConsumeID == cons.ID && t.Status == Mc.Mall.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            var consumePayList = await consumePayRepo.GetListAsync(t => t.ConsumeID == cons.ID, readPreference: ReadPreference.PrimaryPreferred);
            var consumePromotionList = await consumePromotionRepo.GetListAsync(t => t.ConsumeID == cons.ID, readPreference: ReadPreference.PrimaryPreferred);
            res.Data = new ConsumeHistoryModel();
            res.Data.Amount = consBonus.Amount;
            res.Data.ReturnAmount = consBonus.ReturnAmount;
            res.Data.RealAmount = consBonus.RealAmount;
            res.Data.CreateTime = consBonus.CreateTime;
            res.Data.DeviceID = consBonus.DeviceID;
            res.Data.ID = consBonus.ID;
            res.Data.ShopCode = consBonus.ShopCode;
            res.Data.ShopID = consBonus.ShopID.HasValue ? consBonus.ShopID.Value : 0;
            res.Data.ShopName = consBonus.ShopName;
            res.Data.TradeNO = consBonus.TradeNo;
            res.Data.TradeSerialNo = consBonus.TradeSerialNo;
            res.Data.TradeTime = consBonus.TradeTime;
            res.Data.TradeID = consBonus.TradeID;
            res.Data.MallID = consBonus.MallID;
            res.Data.UserID = consBonus.UserID;
            res.Data.CardNo = consBonus.CardNo;
            res.Data.Mobile = consBonus.Mobile;
            res.Data.Bonus = consBonus.Bonus;
            res.Data.TotalAmount = cons.TotalAmount;
            res.Data.PromotionAmount = cons.PromotionAmount;
            res.Data.Other = cons.Other;
            res.Data.ConsumeSkuList = (consumeSkuList != null && consumeSkuList.Count > 0 ? ModelConverter.ConvertObject<List<Mc.ClientUser.Entity.Consumes.ConsumeSku>, List<ConsumeSkuCModel>>(consumeSkuList) : null);
            res.Data.ConsumePayList = (consumePayList != null && consumePayList.Count > 0 ? ModelConverter.ConvertObject<List<Mc.ClientUser.Entity.Consumes.ConsumePay>, List<ConsumePayCModel>>(consumePayList) : null);
            res.Data.ConsumePromotionList = (consumePromotionList != null && consumePromotionList.Count > 0 ? ModelConverter.ConvertObject<List<Mc.ClientUser.Entity.Consumes.ConsumePromotion>, List<ConsumePromotionCModel>>(consumePromotionList) : null);

            return res;
        }

        /// <summary>
        /// 客服台积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ConsumeResponse> ModifyCsTicketBonus(ModifyCsTicketBonusRequest request)
        {
            ConsumeResponse res = new ConsumeResponse();
            if (request == null || request.MallID <= 0 || request.UserID <= 0 || request.ShopID <= 0 || request.Amount < 0 || request.TradeTime <= DateTime.MinValue)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var mall = await mallRepo.GetAsync(t => t.ID == request.MallID && t.Status != Mall.Enum.Status.Deleted);
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExist.GetValue();
                res.Message = CodeEnum.MallNotExist.GetDesc();
                return res;
            }
            if (mall.Status == Mall.Enum.Status.Freezed)
            {
                res.Code = CodeEnum.MallNotNormal.GetValue();
                res.Message = CodeEnum.MallNotNormal.GetDesc();
                return res;
            }

            var mallconfig = await mallConfigRepo.GetAsync(t => t.MallID == request.MallID);
            int day = 7;
            if (mallconfig != null)
            {
                day = mallconfig.ConsumeDay;
            }

            if (DateTime.Now < request.TradeTime)
            {
                res.Code = -1;
                res.Message = "消费时间不能大于当前时间";
                return res;
            }

            if (request.TradeTime.AddDays(day) < DateTime.Now)
            {
                res.Code = -1;
                res.Message = "消费时间超出有效期" + day + "天";
                return res;
            }

            var userContext = await Mc.ClientUser.ThirdPartAgent.ThirdPartContext.GetUserHelper(request.MallID);
            var mallcard = await userContext.GetMallCard(request.MallID, userID: request.UserID);
            if (mallcard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }

            var shop = await shopRepo.GetAsync(t => t.ID == request.ShopID && t.Status == Mall.Enum.Status.Normal);
            if (shop == null)
            {
                res.Code = CodeEnum.ShopNotNormal.GetValue();
                res.Message = CodeEnum.ShopNotNormal.GetDesc();
                return res;
            }

            ClientUser.Entity.CsTicketBonus csBonus = new ClientUser.Entity.CsTicketBonus()
            {
                MallID = mall.ID,
                MallName = mall.Name,
                UID = mallcard.UID,
                UserName = mallcard.UserName,
                CardNo = mallcard.CardNo,
                Mobile = mallcard.Mobile,
                ShopID = shop.ID,
                ShopName = shop.Name,
                Amount = request.Amount,
                TradeTime = request.TradeTime,
                SerialNo = request.SerialNo,
                DeviceID = request.DeviceID,
                Desc = request.Desc,
                PayType = request.PayType,
                ApprovedTime = DateTime.Now,
                ApproverID = request.ApproverID,
                Approver = request.Approver,
                BonusAction = BonusAction.Cost,
                //CsTicketBonusSource = CsTicketBonusSource.MallHousekeeper,
                CsTicketBonusSource = request.CsTicketBonusSource,
                CsTicketPhoto = request.CsTicketPhoto,
                CsTicketPhotoList = request.CsTicketPhotoList,
                OrderTotalAmount = request.OrderTotalAmount,
                PromotionTotalAmount = request.PromotionTotalAmount,
                ConsumePayList = ModelConverter.ConvertObject<List<ConsumePayDModel>, List<ClientUser.Entity.ConsumePayModel>>(request.ConsumePayList),
                ConsumePromotionList = ModelConverter.ConvertObject<List<ConsumePromotionDModel>, List<ClientUser.Entity.ConsumePromotionModel>>(request.ConsumePromotionList),

                Currency = request.Currency,
                CurrencyAmount = request.CurrencyAmount,
            };

            //录入外币
            var advanceConfig = await _advanceConfigRepo.GetAsync(x => x.MallID == request.MallID);
            if (advanceConfig != null && advanceConfig.AmountSupportForeign)
            {
                //如果入参没有录入外币汇率，则取数据库配置
                var _exchangeRateItemList = new List<Mc.ClientUser.Entity.Bonus.ExchangeRateItem>();
                if (request.ExchangeRateItems == null || request.ExchangeRateItems.Count() <= 0)
                {
                    if (advanceConfig.ExchangeRateItems != null && advanceConfig.ExchangeRateItems.Count > 0)
                    {
                        _exchangeRateItemList = advanceConfig.ExchangeRateItems;

                        request.ExchangeRateItems = ModelConverter.ConvertObject<List<Mc.ClientUser.Entity.Bonus.ExchangeRateItem>, List<ExchangeRateItem>>(_exchangeRateItemList);
                    }
                }
                else
                {
                    _exchangeRateItemList = ModelConverter.ConvertObject<List<ExchangeRateItem>, List<Mc.ClientUser.Entity.Bonus.ExchangeRateItem>>(request.ExchangeRateItems);
                }

                request.CurrencyAmount = request.CurrencyAmount == 0 ? request.Amount : request.CurrencyAmount;
                if (request.Currency == null || request.Currency == Currency.CNY)
                {
                    csBonus.Currency = Currency.CNY;
                    csBonus.Amount = request.Amount;
                    csBonus.CurrencyAmount = request.CurrencyAmount;
                    csBonus.ExchangeRateItems = _exchangeRateItemList;
                    request.ExchangeRateItems = ModelConverter.ConvertObject<List<Mc.ClientUser.Entity.Bonus.ExchangeRateItem>, List<ExchangeRateItem>>(_exchangeRateItemList);
                }
                else
                {
                    if (_exchangeRateItemList == null || _exchangeRateItemList.Count() <= 0)
                    {
                        res.Code = CodeEnum.ConfigIsError.GetValue();
                        res.Message = "当录入外币时，需开启配置，并配置有效的汇率";
                        return res;
                    }
                    var _exchangeRateItem = _exchangeRateItemList.Where(x => x.SourceCurrency == Currency.CNY && x.TargetCurrency == request.Currency && x.RevExchangeRate.CompareTo(decimal.Zero) > 0).FirstOrDefault();
                    if (_exchangeRateItem == null)
                    {
                        res.Code = CodeEnum.ConfigIsError.GetValue();
                        res.Message = "当前外币未匹配到合适汇率";
                        return res;
                    }

                    //根据外币币种和汇率重新计算Amount
                    var cnyAmount = ((double)Math.Round(new decimal(request.CurrencyAmount) * _exchangeRateItem.RevExchangeRate, 2, MidpointRounding.AwayFromZero));
                    csBonus.Amount = request.Amount = cnyAmount;
                    csBonus.CurrencyAmount = request.CurrencyAmount;
                    //csBonus.ExchangeRate = _exchangeRateItem.ExchangeRate;
                    csBonus.ExchangeRateItems = _exchangeRateItemList;
                    request.ExchangeRateItems = ModelConverter.ConvertObject<List<Mc.ClientUser.Entity.Bonus.ExchangeRateItem>, List<ExchangeRateItem>>(_exchangeRateItemList);
                }
            }

            var csTicketBonusIncNo = await autoIncrementedRepo.GetIncValue(mall.ID, "CsTicketBonus", nameof(ClientUser.Entity.CsTicketBonus.CsTicketBonusIncNo));
            csBonus.CsTicketBonusIncNo = csTicketBonusIncNo;

            ConsumeRequestV2 consumeRequest = new ConsumeRequestV2()
            {
                MallID = mall.ID,
                ShopID = shop.ID,
                PayAmount = request.Amount,
                TradeSerialNo = request.SerialNo,
                TradeTime = request.TradeTime,
                UserID = mallcard.UID,
                DeviceID = request.DeviceID,
                Channel = 4,
                BonusChannel = ConsBonusOrigin.CRMRecord,
                IsComplate = true,
                OpreateUserID = request.ApproverID,
                OpreateUserName = request.Approver,
                RefID = csBonus.CsTicketBonusIncNo.ToString(),
                Desc = request.Desc,
                PayType = request.PayType,
                TotalAmount = request.OrderTotalAmount,
                PromotionAmount = request.PromotionTotalAmount,
                ConsumePayList = ModelConverter.ConvertObject<List<ConsumePayDModel>, List<Mc.Consume.Service.ContractModel.ConsumePay>>(request.ConsumePayList),
                ConsumePromotionList = ModelConverter.ConvertObject<List<ConsumePromotionDModel>, List<Mc.Consume.Service.ContractModel.ConsumePromotion>>(request.ConsumePromotionList),
                ConsumePhotoList = request.CsTicketPhotoList,

                Currency=request.Currency,
                CurrencyAmount=request.CurrencyAmount,
                ExchangeRateItems= request.ExchangeRateItems,
            };

            res = await ConsumeV2(consumeRequest);
            if (res.Code == CodeEnum.Success.GetValue())
            {
                await csTicketBonusRepo.InsertAsync(csBonus);
            }

            return res;
        }


        /// <summary>
        /// 获取消费数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetConsumeResponse> GetConsumeByTradeID(GetConsumeByTradeIDRequest request)
        {
            GetConsumeResponse res = new GetConsumeResponse();
            res.Data = new ConsumeHistoryModel();
            res.Data.ReturnHistoryList = new List<ContractModel.ReturnBonusHistoryCModel>();

            if (request == null || request.MallID == 0 || string.IsNullOrWhiteSpace(request.TradeID))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var mall = await mallRepo.GetAsync(t => t.ID == request.MallID);
            if (mall != null && mall.Status != Mall.Enum.Status.Normal)
            {
                res.Code = CodeEnum.MallNotNormal.GetValue();
                res.Message = CodeEnum.MallNotNormal.GetDesc();
                return res;
            }

            var cons = await consumeRepo.GetAsync(t => t.MallID == request.MallID && t.TradeID == request.TradeID, readPreference: ReadPreference.PrimaryPreferred);
            if (cons == null)
            {
                return res;
            }
            var consBonus = await consBonusHistoryRepo.GetAsync(t => t.MallID == request.MallID && t.TradeID == cons.TradeID, readPreference: ReadPreference.PrimaryPreferred);
            if (consBonus == null)
            {
                return res;
            }

            var consumeSkuList = await consumeSkuRepo.GetListAsync(t => t.ConsumeID == cons.ID && t.Status == Mc.Mall.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            var consumePayList = await consumePayRepo.GetListAsync(t => t.ConsumeID == cons.ID, readPreference: ReadPreference.PrimaryPreferred);
            var consumePromotionList = await consumePromotionRepo.GetListAsync(t => t.ConsumeID == cons.ID, readPreference: ReadPreference.PrimaryPreferred);
            res.Data.Amount = consBonus.Amount;
            res.Data.RealAmount=consBonus.RealAmount;
            res.Data.ReturnAmount=consBonus.ReturnAmount;
            res.Data.CreateTime = consBonus.CreateTime;
            res.Data.DeviceID = consBonus.DeviceID;
            res.Data.ID = consBonus.ID;
            res.Data.ShopCode = consBonus.ShopCode;
            res.Data.ShopID = consBonus.ShopID.HasValue ? consBonus.ShopID.Value : 0;
            res.Data.ShopName = consBonus.ShopName;
            res.Data.TradeNO = consBonus.TradeNo;
            res.Data.TradeSerialNo = consBonus.TradeSerialNo;
            res.Data.TradeTime = consBonus.TradeTime;
            res.Data.TradeID = consBonus.TradeID;
            res.Data.ConsBonusOrigin = consBonus.ConsBonusOrigin;
            res.Data.MallID = consBonus.MallID;
            res.Data.UserID = consBonus.UserID;
            res.Data.CardNo = consBonus.CardNo;
            res.Data.Mobile = consBonus.Mobile;
            res.Data.Bonus = consBonus.Bonus;
            res.Data.TotalAmount = cons.TotalAmount;
            res.Data.PromotionAmount = cons.PromotionAmount;
            res.Data.Other = cons.Other;
            res.Data.ConsumeSkuList = (consumeSkuList != null && consumeSkuList.Count > 0 ? ModelConverter.ConvertObject<List<Mc.ClientUser.Entity.Consumes.ConsumeSku>, List<ConsumeSkuCModel>>(consumeSkuList) : null);
            res.Data.ConsumePayList = (consumePayList != null && consumePayList.Count > 0 ? ModelConverter.ConvertObject<List<Mc.ClientUser.Entity.Consumes.ConsumePay>, List<ConsumePayCModel>>(consumePayList) : null);
            res.Data.ConsumePromotionList = (consumePromotionList != null && consumePromotionList.Count > 0 ? ModelConverter.ConvertObject<List<Mc.ClientUser.Entity.Consumes.ConsumePromotion>, List<ConsumePromotionCModel>>(consumePromotionList) : null);
            res.Data.ConsumePhotoList = cons.ConsumePhotoList;
            res.Data.Desc=cons.Desc;
            res.Data.PayType= cons.PayType;

            //退货退积分历史记录
            var returnBonus = await returnBonusHistoryRepo.GetListAsync(t => t.MallID == cons.MallID && t.ConsBonusHistoryID == consBonus.ID);
            if (returnBonus != null && returnBonus.Count>0)
            {
                returnBonus.ForEach(t => res.Data.ReturnHistoryList.Add(new ContractModel.ReturnBonusHistoryCModel()
                {
                    ID = t.ID,
                    ReturnSerialNo = t.ReturnSerialNo,
                    ReturnTime = t.CreateTime,
                    ReturnAmount = t.ReturnAmount,
                    ComsumeBonus = t.ComsumeBonus,
                    RealBonus = t.RealBonus,
                    BonusAmountDifference = t.BonusAmountDifference,
                    Remarks = t.Remarks
                }));

            }

            return res;
        }


        /// <summary>
        /// 测试环境生成10057消费数据
        /// </summary>
        /// <returns></returns>
        public static async Task<string> Refresh10057Consume()
        {
            string res = "";
            var mclist = await mallCardRepo.GetListAsync(t => t.MallID == 10057 && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, includeFieldExp: t => new { t.UID }, limit: 500);
            if (mclist != null)
            {
                int num = 0;
                Random random = new Random();
                foreach (var m in mclist)
                {
                    await ConsumeService.Consume(new ConsumeRequest()
                    {
                        Amount = random.Next(201, 1000),
                        MallID = 10057,
                        ShopID = 1000465,
                        TradeTime = DateTime.Now,
                        UserID = m.UID,
                        Desc = "接口刷进去的mis压测数据",
                        IsComplate = true,
                        Channel = 4
                    });
                    num++;
                    if (num >= mclist.Count - 1)
                    {
                        res = m.UID.ToString();
                    }
                }
            }
            return res;
        }

        /// <summary>
        /// 测试环境生成10057消费数据
        /// </summary>
        /// <returns></returns>
        public static async Task<string> Refresh10057Consume2()
        {
            string res = "";
            var mclist = await mallCardRepo.GetListAsync(t => t.MallID == 10057 && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, includeFieldExp: t => new { t.UID }, limit: 2);
            if (mclist != null)
            {
                int num = 0;
                Random random = new Random();
                foreach (var m in mclist)
                {
                    int usernum = 0;
                    do
                    {
                        await ConsumeService.Consume(new ConsumeRequest()
                        {
                            Amount = random.Next(201, 1000),
                            MallID = 10057,
                            ShopID = 1000465,
                            TradeTime = DateTime.Now,
                            UserID = m.UID,
                            Desc = "接口刷进去的mis压测数据",
                            IsComplate = true,
                            Channel = 4
                        });
                        usernum++;
                    }
                    while (usernum < 500 && num == 0);
                    num++;
                    if (num >= mclist.Count)
                    {
                        res = m.UID.ToString();
                    }
                }
            }
            return res;
        }

        /// <summary>
        /// 拍照积分登记
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<AddPosTicketResponse> AddPosTicket(AddPosTicketRequest request)
        {
            AddPosTicketResponse res = new AddPosTicketResponse();

            if (request.MallID == 0 || request.UID == 0 || request.PosTicketPhotoList == null || request.PosTicketPhotoList.Count == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var mall = await mallRepo.GetAsync(t => t.ID == request.MallID && t.Status != Mall.Enum.Status.Deleted);
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExist.GetValue();
                res.Message = CodeEnum.MallNotExist.GetDesc();
                return res;
            }
            if (mall.Status == Mall.Enum.Status.Freezed)
            {
                res.Code = CodeEnum.MallNotNormal.GetValue();
                res.Message = CodeEnum.MallNotNormal.GetDesc();
                return res;
            }

            var user = await userRepo.GetAsync(t => t.ID == request.UID && t.Status == Mall.Enum.Status.Normal);
            if (user == null)
            {
                res.Code = CodeEnum.UserIsNull.GetValue();
                res.Message = CodeEnum.UserIsNull.GetDesc();
                return res;
            }

            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true);
            if (mallcard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }
            res.Data = new AddPosTicketCModel();
            ClientUser.Entity.PosTicketBonus ptbEntity = new ClientUser.Entity.PosTicketBonus()
            {
                MallID = request.MallID,
                MallName = mall.Name,
                CardNo = mallcard != null ? mallcard.CardNo : "",
                UID = request.UID,
                //UserName = user.Name,
                Mobile = user.Mobile,
                PosTicketPhoto = request.PosTicketPhoto,
                Amount = request.Amount,
                DeviceID = request.DeviceID,
                SerialNo = request.SerialNo,
                ShopID = request.ShopID,
                ShopName = request.ShopName,
                TradeTime = request.TradeTime,
                PosTicketPhotoList = request.PosTicketPhotoList,
                Additional1 = request.Additional1,
                Additional2 = request.Additional2,
                PayType = request.PayType,
                DataSource = request.DataSource
            };

            //var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == request.MallID);
            var rvConfig = await _aiReceiptVerifyBusiness.GetReceiptVerifyConfig(request.MallID);
            var mallruleconfig = await rVMallRuleConfigRepo.GetAsync(t => t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal);

            //是否开启 支持小票识别开关
            if (rvConfig != null && rvConfig.IsOpenInvoiceDiscern)
            {
                ptbEntity.ReceiptSerialNo = Guid.NewGuid().ToString();
                //是否开始猫酷众包审核
                if (rvConfig.IsMallcooOutSource)
                {
                    ptbEntity.IsMcOutSource = true;
                    ptbEntity.IsApportion = true;
                }
            }
            //小票是否自动审核通过
            if (request.IsInvoiceAutomaticPass)
            {
                ptbEntity.IsInvoiceAutomaticPass = true;
                ptbEntity.ApprovedTime = DateTime.Now;
            }

            await posTicketBonusRepo.InsertAsync(ptbEntity);

            //用户小票识别结果
            if (!string.IsNullOrWhiteSpace(request.CheckCode))
            {
                var userRD = await userReceiptDiscernRepo.GetAsync(t => t.MallID == request.MallID && t.CheckCode == request.CheckCode && t.Status == Mall.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                if (userRD != null)
                {
                    ClientUser.Entity.ReceiptDiscernResult rdrEntity = ModelConverter.ConvertObject<ClientUser.Entity.UserReceiptDiscern, ClientUser.Entity.ReceiptDiscernResult>(userRD);
                    rdrEntity.RefID = ptbEntity.ID;
                    await receiptDiscernResultRepo.InsertAsync(rdrEntity);
                    if (!string.IsNullOrWhiteSpace(userRD.ReceiptSerialNo))
                    {
                        await posTicketBonusRepo.FindOneAndUpdateAsync(t => t.ID == ptbEntity.ID, PosTicketBonusRepo.Update.Set(t => t.ReceiptSerialNo, userRD.ReceiptSerialNo));
                    }
                }
            }

            //小票是否自动审核通过
            if (request.IsInvoiceAutomaticPass)
            {
                //ConsumeRequest consumeRequest = new ConsumeRequest()
                //{
                //    MallID = ptbEntity.MallID,
                //    ShopID = ptbEntity.ShopID ?? 0,
                //    Amount = ptbEntity.Amount,
                //    TradeSerialNo = ptbEntity.SerialNo,
                //    TradeTime = ptbEntity.TradeTime.Value,
                //    UserID = ptbEntity.UID,
                //    DeviceID = ptbEntity.DeviceID,
                //    Channel = 4,
                //    BonusChannel = ConsBonusOrigin.PhotoBonus,
                //    IsComplate = true,
                //    //OpreateUserID = Identity.CMSUser.ID,
                //    //OpreateUserName = Identity.CMSUser.Name,
                //    RefID = ptbEntity.ID.ToString(),
                //    Desc = ptbEntity.Desc,
                //    PayType = ptbEntity.PayType
                //};

                Mc.Consume.Service.ContractModel.ConsumeRequestV2 consumeRequest = new Consume.Service.ContractModel.ConsumeRequestV2()
                {
                    MallID = ptbEntity.MallID,
                    //ShopID = ptbEntity.ShopID ?? ptbEntity.ShopID.Value,
                    ShopID = ptbEntity.ShopID ?? 0,
                    PayAmount = ptbEntity.Amount,
                    TradeSerialNo = ptbEntity.SerialNo,
                    TradeTime = ptbEntity.TradeTime.Value,
                    UserID = ptbEntity.UID,
                    DeviceID = ptbEntity.DeviceID,
                    Channel = 4,
                    BonusChannel = ConsBonusOrigin.PhotoBonus,
                    IsComplate = true,
                    RefID = ptbEntity.ID.ToString(),
                    Desc = ptbEntity.Desc,
                    PayType = ptbEntity.PayType,
                    TotalAmount = ptbEntity.OrderTotalAmount,
                    PromotionAmount = ptbEntity.PromotionTotalAmount,
                    ConsumePayList = ModelConverter.ConvertObject<List<ClientUser.Entity.ConsumePayModel>, List<Mc.Consume.Service.ContractModel.ConsumePay>>(ptbEntity.ConsumePayList),
                    ConsumePromotionList = ModelConverter.ConvertObject<List<ClientUser.Entity.ConsumePromotionModel>, List<Mc.Consume.Service.ContractModel.ConsumePromotion>>(ptbEntity.ConsumePromotionList),
                    BusinessSourceID = 204
                };

                if (ptbEntity.PosTicketPhotoList?.Count > 0)
                {
                    consumeRequest.ConsumePhotoList = new List<string>();
                    foreach (var posPhoto in ptbEntity.PosTicketPhotoList)
                    {
                        consumeRequest.ConsumePhotoList.Add("sp_mall/" + posPhoto);
                    }
                }

                //var consumeRes = await Consume(consumeRequest);
                var consumeRes = await ConsumeV2(consumeRequest);
                if (consumeRes.Code != CodeEnum.Success.GetValue())
                {
                    await posTicketBonusRepo.FindOneAndDeleteAsync(t => t.ID == ptbEntity.ID);
                    res.Code = consumeRes.Code;
                    res.Message = consumeRes.Message;
                    return res;
                }

                #region 自动审核抽样复审(商场&&商户)
                if (mallruleconfig != null)
                {
                    //抽样复审金额未配置 或者 小票金额超过抽样复审金额配置
                    if (mallruleconfig.SampleReVerifyMinAmount == 0 || ptbEntity.Amount > mallruleconfig.SampleReVerifyMinAmount)
                    {
                        //是否执行商场抽样复审计数
                        var isExeMallSampleCount = true;
                        //商户抽样复审，商户抽样复审配置有值&&商户ID有值
                        if (mallruleconfig.ShopSampleReVerifyConfigList?.Count > 0 && request.ShopID.HasValue && request.ShopID.Value > 0)
                        {
                            //获取当前商户的抽样复审配置
                            var shopSample = mallruleconfig.ShopSampleReVerifyConfigList.FirstOrDefault(t => t.ShopID == request.ShopID.Value);
                            //商户抽样配置存在&&配置了抽样复审比例
                            if (shopSample != null && shopSample.ShopSampleProprotion > 0)
                            {
                                //存在当前商户特殊抽样，不同时增加整体计数(不执行商场抽样计数)
                                isExeMallSampleCount = false;
                                //当前商户抽样复审统计
                                var shopStatistic = await shopSampleReVerifyStatisticRepo.GetAsync(t => t.MallID == request.MallID && t.ShopID == request.ShopID.Value);
                                if (shopStatistic != null)
                                {
                                    if (shopStatistic.Count + 1 >= shopSample.ShopSampleProprotion)
                                    {
                                        //GOTO 写入抽样复审任务表
                                        var mallSampleTask = new ClientUser.Entity.MallReceiptSampleReVerifyTask()
                                        {
                                            MallID = request.MallID,
                                            RefID = ptbEntity.ID
                                        };

                                        await mallReceiptSampleReVerifyTaskRepo.InsertAsync(mallSampleTask);
                                        //重置商场商户抽样复审统计次数
                                        await shopSampleReVerifyStatisticRepo.FindOneAndUpdateAsync(t => t.ID == shopStatistic.ID,
                                            ShopSampleReVerifyStatisticRepo.Update.Set(t => t.Count, 0)
                                            .Set(t => t.UpdateTime, DateTime.Now));
                                    }
                                    else
                                    {
                                        //追加商场商户抽样复审统计次数
                                        await shopSampleReVerifyStatisticRepo.FindOneAndUpdateAsync(t => t.ID == shopStatistic.ID,
                                            ShopSampleReVerifyStatisticRepo.Update.Inc(t => t.Count, 1)
                                            .Set(t => t.UpdateTime, DateTime.Now));
                                    }
                                }
                                else
                                {
                                    //新增商场商户抽样复审统计
                                    var shopSampleEntity = new ClientUser.Entity.ShopSampleReVerifyStatistic()
                                    {
                                        MallID = request.MallID,
                                        Count = 1,
                                        ShopID = request.ShopID.Value,
                                        ShopSampleProprotion = shopSample.ShopSampleProprotion
                                    };

                                    await shopSampleReVerifyStatisticRepo.InsertAsync(shopSampleEntity);
                                }
                            }
                        }

                        //商场抽样复审比例 && 执行商场抽样复审计数
                        if (mallruleconfig.PassSampleReVerifyProprotion > 0 && isExeMallSampleCount)
                        {
                            //获取商场抽样复审统计
                            var mallSampleStatistic = await mallSampleReVerifyStatisticRepo.GetAsync(t => t.MallID == request.MallID);
                            if (mallSampleStatistic != null)
                            {
                                if (mallSampleStatistic.Count + 1 >= mallruleconfig.PassSampleReVerifyProprotion)
                                {
                                    //GOTO 写入抽样复审任务表
                                    var mallSampleTask = new ClientUser.Entity.MallReceiptSampleReVerifyTask()
                                    {
                                        MallID = request.MallID,
                                        RefID = ptbEntity.ID
                                    };

                                    await mallReceiptSampleReVerifyTaskRepo.InsertAsync(mallSampleTask);
                                    //重置商场抽样复审统计次数
                                    await mallSampleReVerifyStatisticRepo.FindOneAndUpdateAsync(t => t.ID == mallSampleStatistic.ID,
                                        MallSampleReVerifyStatisticRepo.Update.Set(t => t.Count, 0)
                                        .Set(t => t.UpdateTime, DateTime.Now));
                                }
                                else
                                {
                                    //追加商场抽样复审统计次数
                                    await mallSampleReVerifyStatisticRepo.FindOneAndUpdateAsync(t => t.ID == mallSampleStatistic.ID,
                                        MallSampleReVerifyStatisticRepo.Update.Inc(t => t.Count, 1)
                                        .Set(t => t.UpdateTime, DateTime.Now));
                                }
                            }
                            else
                            {
                                //新增商场抽样复审统计
                                var mallSampleEntity = new ClientUser.Entity.MallSampleReVerifyStatistic()
                                {
                                    MallID = request.MallID,
                                    Count = 1,
                                    PassSampleReVerifyProprotion = mallruleconfig.PassSampleReVerifyProprotion
                                };

                                await mallSampleReVerifyStatisticRepo.InsertAsync(mallSampleEntity);
                            }
                        }
                    }

                }
                #endregion

                #region 小票识别人工审核结果回传任务
                var eventbt = await eventBusTaskRepo.GetAsync(t => t.MallID == ptbEntity.MallID && t.RefID == ptbEntity.ID && t.BusinessType == 5);
                if (eventbt == null)
                {
                    var mallRule = await rVMallRuleConfigRepo.GetAsync(x => x.MallID == ptbEntity.MallID);
                    if (mallRule == null || (mallRule != null && mallRule.DiscernServiceType != DiscernServiceType.SelfDevelopAI))
                    {
                        //Dictionary<string, string> dict = new Dictionary<string, string>();
                        //dict.Add("FinalVerifyType", "1");
                        //dict.Add("UserIsCheckedResult", "true");
                        //dict.Add("RejectType", "");
                        //写入异步任务 (小票识别人工审核结果回传任务)
                        await eventBusTaskRepo.InsertAsync(new EventBusTask()
                        {
                            RefID = ptbEntity.ID,
                            MallID = ptbEntity.MallID,
                            BusinessType = 5,
                            BusinessChannel = 1
                        });
                    }
                    //写入自研小票识别明细任务
                    if (mallRule != null && (mallRule.DiscernServiceType == DiscernServiceType.SelfDevelopAI || mallRule.DiscernServiceType == DiscernServiceType.ThirdPartAndSelfDevelopAI))
                    {
                        await _OCRTemplateBusiness.InsertOcrDiscernResultDetail(ptbEntity.ID);
                    }
                }
                else if (eventbt.ProcessState == ProcessState.Fail)
                {
                    await eventBusTaskRepo.UpdateOneAsync(t => t.ID == eventbt.ID, EventBusTaskRepo.Update.Set("ProcessState", ProcessState.NotProcess).Set("UpdateTime", DateTime.Now).Set("ErrMessage", "").Set("RunNumber", 0).Set("RunTime", DateTime.Now));
                }
                #endregion
            }

            //是否开启 支持小票识别开关&& 没有开启小票识别结果自动通过
            //if (mallConfig != null && mallConfig.IsOpenInvoiceDiscern && !mallConfig.IsInvoiceAutomaticPass)
            if (rvConfig != null && rvConfig.IsOpenInvoiceDiscern && (mallruleconfig == null || !mallruleconfig.IsInvoiceAutomaticPass))
            {
                //写入异步任务 (小票识别任务)
                await eventBusTaskRepo.InsertAsync(new ClientUser.Entity.Task.EventBusTask()
                {
                    RefID = ptbEntity.ID,
                    MallID = ptbEntity.MallID,
                    BusinessType = 4,
                    BusinessChannel = 1
                });
            }

            //消息队列发布订阅
            var mq = new ClientUser.MQ.Model.MQPosTicketBonus()
            {
                MallID = ptbEntity.MallID,
                MallName = mall.Name,
                CardNo = mallcard != null ? mallcard.CardNo : "",
                UID = ptbEntity.UID,
                //UserName = user.Name,
                Mobile = user.Mobile,
                PosTicketPhoto = ptbEntity.PosTicketPhoto,
                Amount = ptbEntity.Amount,
                DeviceID = ptbEntity.DeviceID,
                SerialNo = ptbEntity.SerialNo,
                ShopID = ptbEntity.ShopID,
                ShopName = ptbEntity.ShopName,
                TradeTime = ptbEntity.TradeTime,
                PosTicketPhotoList = ptbEntity.PosTicketPhotoList,
                Additional1 = ptbEntity.Additional1,
                Additional2 = ptbEntity.Additional2,
                PayType = ptbEntity.PayType,
                DataSource = ptbEntity.DataSource
            };
            try
            {
                PosTicketUpPub.Pub(mq);
                //Mc.ClientUser.MQ.MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mq), "user.posticketbonus", "user");
            }
            catch (Exception ex)
            {
            }

            res.Data.PosTicketBonusID = ptbEntity.ID;
            return res;
        }
    }
}
