using Mc.ClientUser.Code;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.ClientUser.ThirdPartAgent.Interface;
using MongoDB.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Business;
using System.Linq.Expressions;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Util;
using Mc.ClientUser.MQ;
using Mc.ClientUser.Business.BonusTacticCenter;
using Mc.ClientUser.Business.MQPublish;

namespace Mc.ClientUser.Service
{
    /// <summary>
    /// 消费服务
    /// </summary>
    public static class ConsumeService
    {
        private static ConsBonusHistoryRepo consBonusHistoryRepo
        {

            get
            {
                return RepositoryContainer.Resolve<ConsBonusHistoryRepo>();
            }
        }
        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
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

        private static MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }
        private static ConsBonusHistoryUniqueIndexRepo consBonusHistoryUniqueIndexRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsBonusHistoryUniqueIndexRepo>();
            }
        }
        private static ReturnBonusHistoryRepo returnBonusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReturnBonusHistoryRepo>();
            }
        }
        private static ReturnCouponHistoryRepo returnCouponHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReturnCouponHistoryRepo>();
            }
        }
        public static ReturnBonusRuleRepo returnBonusRuleRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReturnBonusRuleRepo>();
            }
        }
        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }
        private static MallCardUpDeTaskRepo mallCardUpDeTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardUpDeTaskRepo>();
            }
        }

        private static EventBusTaskRepo eventBusTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<EventBusTaskRepo>();
            }
        }

        private static GradeRecordRepo gradeRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GradeRecordRepo>();
            }
        }
        private static AIReceiptVerifyBusiness _aiReceiptVerifyBusiness
        {
            get
            {
                return RepositoryContainer.Resolve<AIReceiptVerifyBusiness>();
            }
        }
        private static ReturnFullGiftBusTaskRepo returnFullGiftBusTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ReturnFullGiftBusTaskRepo>();
            }
        }

        private static AdvanceConfigRepo _advanceConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AdvanceConfigRepo>();
            }
        }
        /// <summary>
        /// 消费积分预计算
        /// </summary>
        public static async Task<ConsumeBonusCheckResponse> ConsumeBonusCheck(ConsumeBonusCheckResquest request)
        {
            ConsumeBonusCheckResponse res = new ConsumeBonusCheckResponse();
            res.Data = new ConsumeBonus();
            res.Data.MallID = request.MallID;
            res.Data.ShopID = request.ShopID;

            if (request.MallID == 0 || (request.UserID == 0 && string.IsNullOrEmpty(request.RefID)) || request.TradeTime == null || (request.ShopID == 0 && string.IsNullOrEmpty(request.ShopCode)))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            var mall = await mallRepo.GetAsync(t => t.ID == request.MallID);
            if (mall != null && mall.Status != Mall.Enum.Status.Normal)
            {
                res.Code = CodeEnum.MallNotNormal.GetValue();
                res.Message = CodeEnum.MallNotNormal.GetDesc();
                return res;
            }
            //var shop = await shopRepo.GetAsync(x => x.ID == request.ShopID);
            //if (shop == null || shop.Status != Mall.Enum.Status.Normal)
            //{
            //    res.Code = CodeEnum.ShopNotNormal.GetValue();
            //    res.Message = CodeEnum.ShopNotNormal.GetDesc();
            //    return res;
            //}
            User user = null;
            MallCard mallcard = null;
            if (request.UserID != 0)
            {
                user = await userRepo.GetAsync(t => t.ID == request.UserID && t.Status == Mall.Enum.Status.Normal);
                if (user == null || user.Status != Mall.Enum.Status.Normal)
                {
                    res.Code = CodeEnum.UserIsNull.GetValue();
                    res.Message = CodeEnum.UserIsNull.GetDesc();
                    return res;
                }
            }
            if (user == null)
            {
                if (!string.IsNullOrEmpty(request.RefID))
                {
                    if (string.IsNullOrEmpty(request.ShopCode))
                    {
                        res.Code = CodeEnum.ParamsError.GetValue();
                        res.Message = CodeEnum.ParamsError.GetDesc();
                        return res;
                    }
                    else
                    {
                        var shop = await shopRepo.GetAsync(t => t.MallID == request.MallID && t.ShopCode == request.ShopCode && t.Status == Mc.Mall.Enum.Status.Normal);
                        if (shop == null)
                        {
                            res.Code = CodeEnum.ShopNotNormal.GetValue();
                            res.Message = CodeEnum.ShopNotNormal.GetDesc();
                            return res;
                        }
                        else
                        {
                            request.ShopID = shop.ID;
                        }
                    }
                    mallcard = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.RefID == request.RefID && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal);
                }
            }
            else
            {
                mallcard = await userContext.GetMallCard(request.MallID, userID: request.UserID);
                //mallcard = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UserID && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal);
            }
            if (mallcard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }
            else
            {
                request.UserID = mallcard.UID;
            }

            //重复积分判断
            var repeatConsumeID = await ConsumeBonusBusiness.ConsumeValidate(request.MallID, request.ShopID, request.ShopCode, request.Amount, request.TradeTime, request.DeviceID, request.TradeSerialNo);

            if (repeatConsumeID != 0)
            {
                var con = await consBonusHistoryRepo.GetAsync(t => t.ID == repeatConsumeID);
                if (con != null)
                {
                    res.Data.CreateTime = con.CreateTime;
                }
                res.Code = ConsumeCodeEnum.ConsumeHasBonus.GetValue();
                res.Message = ConsumeCodeEnum.ConsumeHasBonus.GetDesc();
                return res;
            }
            //交易编号
            string tradeid = "mallcoo_";
            tradeid += (await autoIncrementedRepo.GetIncValue(request.MallID, "ConsBonusHistory", "TradeID", 1, 1)).ToString();
            if (string.IsNullOrEmpty(request.TradeSerialNo))
            {
                request.TradeSerialNo = tradeid; //= (await autoIncrementedRepo.GetIncValue(request.MallID, "ConsBonusHistory", "TradeID", 1, 1)).ToString();
            }
            //积分计算

            Mc.ClientUser.Service.ContractModel.BonusPostRequest requestBonus = new Mc.ClientUser.Service.ContractModel.BonusPostRequest()
            {
                Cost = request.Amount,
                BonusAction = Enum.BonusAction.Cost,
                Reason = request.Desc,
                UserID = request.UserID,
                MallID = request.MallID,
                ShopID = request.ShopID,
                ShopCode = request.ShopCode,
                DeviceID = request.DeviceID,
                BonusTime = request.TradeTime,
                RefID = tradeid.ToString(),
                TradeSerialNo = request.TradeSerialNo,
                isOnlyCheck = true,
                Remark1 = request.TradeSerialNo,
                Remark3 = request.Amount.ToString(),
                Remark4 = request.TradeTime.ToString(),
                CreatorID = request.OpreateUserID,
                Creator = request.OpreateUserName,
                PayType = request.PayType,
                BusinessSourceID = request.BusinessSourceID,
                BusinessSourceData = request.BusinessSourceData,

            };
            //var response = await BonusService.ModifyVipBonus(requestBonus);
            var super = await Business.BonusTacticCenter.BonusTacticFactary.HandlerFactory(request.MallID, Enum.BonusAction.Cost, true);
            BonusTacticContext context = new BonusTacticContext(super);
            var response = await context.BonusTactic(requestBonus.MallID, requestBonus.ShopID, requestBonus.UserID, requestBonus.BonusAction, requestBonus.RefID, requestBonus.Bonus, requestBonus.Cost, requestBonus.TradeSerialNo, requestBonus.BonusTime, requestBonus.Reason, requestBonus.CreatorID, requestBonus.Creator, requestBonus.isOnlyCheck, requestBonus.ShopCode, requestBonus.DeviceID, requestBonus.BonusChannel, requestBonus.BonusChannelName
                , requestBonus.Remark1
                , requestBonus.Remark2
                , requestBonus.Remark3
                , requestBonus.Remark4
                , requestBonus.Other
                , requestBonus.AppChannelID
                , requestBonus.AppChannelName
                , requestBonus.PayType
                , requestBonus.BusinessSourceID
                , requestBonus.BusinessSourceData
                , request.TotalAmount
                , request.PromotionAmount
                , request.ConsumePromotionList
                , request.ConsumePayList,
                isBatch: false,
                isAsynchronous: requestBonus.IsAsynchronous);

            res.Data.IsThirdCRM = response.Data.IsThirdCRM;
            if (response.Code == 1)
            {
                res.Data.Bonus = response.Data.GetBonus;
            }
            else
            {
                res.Code = response.Code;
                res.Message = response.Message;
            }

            return res;
        }

        /// <summary>
        /// 消费判重检查，判断当前项目下有无积分成功的记录
        /// </summary>
        public static async Task<GetConsumeHistoryCheckResponse> GetConsumeHistoryCheck(GetConsumeHistoryCheckRequest request)
        {
            GetConsumeHistoryCheckResponse res = new GetConsumeHistoryCheckResponse();
            if (request == null || request.MallID <= 0 || request.UserID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            res = await userContext.GetConsumeHistoryCheck(request);
            return res;
        }

        /// <summary>
        /// 消费积分
        /// </summary>
        public static async Task<GetConsumeBonusResponse> GetConsumeBonus(GetConsumeBonusRequest request)
        {
            GetConsumeBonusResponse res = new GetConsumeBonusResponse();
            res = await ConsumeBonusBusiness.GetConsumeBonus(request);
            return res;
        }
        /// <summary>
        /// 拍照积分登记
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> RegisterPosTicket(RegisterPosTicketRequest request)
        {
            ResponseModel res = new ResponseModel();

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

            PosTicketBonus ptbEntity = new PosTicketBonus()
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
                DataSource = Enum.PosTicketDataSource.MiniWeixin
            };

            //var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == request.MallID);
            var rvConfig = await _aiReceiptVerifyBusiness.GetReceiptVerifyConfig(request.MallID);
            //是否开启 支持小票识别开关
            if (rvConfig != null && rvConfig.IsOpenInvoiceDiscern)
            {
                ptbEntity.ReceiptSerialNo = Guid.NewGuid().ToString();
                //是否开始猫酷众包审核
                if (rvConfig.IsMallcooOutSource)
                {
                    ptbEntity.IsMcOutSource = true;
                }
            }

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
                    ptbEntity.Amount = request.Amount;
                    ptbEntity.Currency = Currency.CNY;
                    ptbEntity.CurrencyAmount = request.CurrencyAmount;
                    ptbEntity.ExchangeRateItems = _exchangeRateItemList;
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
                    ptbEntity.Amount = request.Amount = cnyAmount;
                    ptbEntity.Currency = request.Currency;
                    ptbEntity.CurrencyAmount = request.CurrencyAmount;
                    ptbEntity.ExchangeRateItems = _exchangeRateItemList;
                }
            }

            await posTicketBonusRepo.InsertAsync(ptbEntity);

            //是否开启 支持小票识别开关
            if (rvConfig != null && rvConfig.IsOpenInvoiceDiscern)
            {
                //写入异步任务 (小票识别任务)
                await eventBusTaskRepo.InsertAsync(new Entity.Task.EventBusTask()
                {
                    RefID = ptbEntity.ID,
                    MallID = ptbEntity.MallID,
                    BusinessType = 4,
                    BusinessChannel = 1
                });
            }

            //消息队列发布订阅
            var mq = new MQ.Model.MQPosTicketBonus()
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
                DataSource = ptbEntity.DataSource
            };
            try
            {
                PosTicketUpPub.Pub(mq);
                //MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mq), "user.posticketbonus", "user");
            }
            catch (Exception ex)
            {
            }

            return res;
        }
        /// <summary>
        /// 消费配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetConsumeConfigResponse> GetConsumeConfig(GetConsumeConfigRequest request)
        {
            GetConsumeConfigResponse res = new GetConsumeConfigResponse();
            if (request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var mallconfig = await mallConfigRepo.GetAsync(x => x.MallID == request.MallID);
            res.Data = new ContractModel.MallConfig();
            if (mallconfig != null)
            {
                res.Data.MallID = request.MallID;
                res.Data.ConsumeDay = mallconfig.ConsumeDay;
                res.Data.ConsumeDesc = mallconfig.ConsumeDesc;
                res.Data.ConsumeCenterDesc = mallconfig.ConsumeCenterDesc;
                res.Data.ConsumeCenterDescURL = mallconfig.ConsumeCenterDescURL;
            }
            else
            {
                res.Data.MallID = request.MallID;
                res.Data.ConsumeDay = 7;
                res.Data.ConsumeDesc = "";
                res.Data.ConsumeCenterDesc = "";
                res.Data.ConsumeCenterDescURL = "";
            }
            return res;
        }

        /// <summary>
        /// 消费退积分接口（提供给开放平台）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ReturnConsumeResponse> ReturnConsumeForOpen(ReturnConsumeForOpenRequest request)
        {
            ReturnConsumeResponse res = new ReturnConsumeResponse();
            #region 参数验证
            if (request.SerialNumberStrong == null && request.SerialNumberWeak == null)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            if (request.SerialNumberStrong != null)
            {
                if (request.SerialNumberStrong.MallID <= 0
                || string.IsNullOrWhiteSpace(request.SerialNumberStrong.TradeNo)
                || (request.SerialNumberStrong.ShopID <= 0 && string.IsNullOrWhiteSpace(request.SerialNumberStrong.ShopCode)))
                {
                    res.Code = CodeEnum.ParamsError.GetValue();
                    res.Message = CodeEnum.ParamsError.GetDesc();
                    return res;
                }
            }
            else if (request.SerialNumberWeak != null)
            {
                //if(request.SerialNumberWeak.Amount <= 0)
                //{
                //    res.Code = ConsumeCodeEnum.ConsumeOrderIsSuccess.GetValue();
                //    res.Message = ConsumeCodeEnum.ConsumeOrderIsSuccess.GetDesc();
                //    return res;
                //}
                if (request.SerialNumberWeak.MallID <= 0
                || (request.SerialNumberWeak.ShopID <= 0 && string.IsNullOrWhiteSpace(request.SerialNumberWeak.ShopCode))
                || request.SerialNumberWeak.Amount < 0
                || request.SerialNumberWeak.TradeTime == DateTime.MinValue)
                {
                    res.Code = CodeEnum.ParamsError.GetValue();
                    res.Message = CodeEnum.ParamsError.GetDesc();
                    return res;
                }
            }
            #endregion

            //ConsBonusHistory cbh = await ConsumeBonusBusiness.GetConsBonusHistory(request.SerialNumberStrong, request.SerialNumberWeak);
            ConsBonusHistory cbh = await ConsumeBonusBusiness.GetConsBonusByNumberStrongWeak(request.SerialNumberStrong, request.SerialNumberWeak);
            if (cbh == null)
            {
                res.Code = ConsumeCodeEnum.ConsumeIsNo.GetValue();
                res.Message = ConsumeCodeEnum.ConsumeIsNo.GetDesc();
                return res;
            }

            if (cbh.IsJoinReturn)
            {
                res.Code = ConsumeCodeEnum.ConBonusExistFullGift.GetValue();
                res.Message = ConsumeCodeEnum.ConBonusExistFullGift.GetDesc();
                return res;
            }

            if (request.IsCheckFullGift)
            {
                try
                {
                    //TODO 调用IMS接口查询是否参入IMS营销奖励
                    //TODO 查询IMS营销信息
                    var imsRes = await IMS.Client.ServiceClient.GetInstance.GetOrderSendRes(new IMS.Service.ContractModel.GetOrderSendRequest()
                    {
                        mallID = cbh.MallID,
                        userID = cbh.UserID,
                        tradeID = cbh.TradeID
                    });

                    if (imsRes.Code == CodeEnum.Success.GetValue() && imsRes.result?.Count > 0)
                    {
                        res.Code = ConsumeCodeEnum.ConBonusExistFullGift.GetValue();
                        res.Message = ConsumeCodeEnum.ConBonusExistFullGift.GetDesc();
                        return res;
                    }
                }
                catch (Exception)
                {

                }
            }

            request.UID = cbh.UserID;
            request.ConsumeBonusHistoryID = cbh.ID;
            bool isNotReturnMa = false;
            if (request.Channel == ReturnChannelType.AliPay)
            {
                request.Updator = "口碑";
            }
            else if (request.Channel == ReturnChannelType.OpenInterface)
            {
                request.Updator = "开放平台";
            }
            else if (request.Channel == ReturnChannelType.BonusMall)
            {
                request.Updator = "积分商城";
                isNotReturnMa = true;
            }
            else if (request.Channel == ReturnChannelType.TMallCloudMall)
            {
                request.Updator = "天猫云Mall";
                isNotReturnMa = true;
            }
            else if (request.Channel == ReturnChannelType.WeiXinMall)
            {
                request.Updator = "微信商圈";
                isNotReturnMa = true;
            }
            else if (request.Channel == ReturnChannelType.PayBill)
            {
                request.Updator = "买单";
            }
            else if (request.Channel == ReturnChannelType.Yunshanfu)
            {
                request.Updator = "云闪付商圈";
            }
            else if (request.Channel == ReturnChannelType.AliPay)//支付宝口碑
            {
                isNotReturnMa = true;
            } 
            else if (request.Channel == ReturnChannelType.MeiTuanByDP)//点评支付即积分
            {
                isNotReturnMa = true;
            }
            else if (request.Channel == ReturnChannelType.MeiTuanByMT)//美团支付即积分
            {
                isNotReturnMa = true;
            }
            else if (request.Channel == ReturnChannelType.DouYinTuan)//抖音团单
            {
                isNotReturnMa = true;
            }
            else if (request.Channel == ReturnChannelType.DouYinLaiKe)//抖音来客
            {
                isNotReturnMa = true;
            }
            //request.Updator = "第三方";
            ReturnConsumeRequest returnconreq = new ReturnConsumeRequest();
            returnconreq = ModelConverter.ConvertObject<ReturnConsumeForOpenRequest, ReturnConsumeRequest>(request);
            returnconreq.TradeID = cbh.TradeID;
            if (request.SerialNumberStrong != null)
            {
                returnconreq.MallID = request.SerialNumberStrong.MallID;
            }
            else if (request.SerialNumberWeak != null)
            {
                returnconreq.MallID = request.SerialNumberWeak.MallID;
            }

            var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == returnconreq.MallID);
            if (mallcardsetting == null)
            {
                res.Code = CodeEnum.Error.GetValue();
                res.Message = "配置不正确";
                return res;
            }

            var isOpenThirdCRMReturn = false;
            var returnBonusRule = await returnBonusRuleRepo.GetAsync(t => t.MallID == returnconreq.MallID && t.Status == Mall.Enum.Status.Normal);
            if (returnBonusRule != null)
            {
                isOpenThirdCRMReturn = returnBonusRule.IsOpenThirdCRMReturn;
            }

            //if (mallcardsetting.IsThirdCRM)
            if (mallcardsetting.CRMType == 2 && !isOpenThirdCRMReturn)
            {
                var mallcard = await mallCardRepo.GetAsync(t => t.MallID == returnconreq.MallID && t.UID == returnconreq.UID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true);
                if (mallcard == null)
                {
                    res.Code = CodeEnum.MallCardIsNull.GetValue();
                    res.Message = CodeEnum.MallCardIsNull.GetDesc();
                    return res;
                }
                long shopID = 0;
                string shopCode = cbh.ShopCode;
                if (cbh.ShopID.HasValue)
                {
                    var shop = await shopRepo.GetAsync(t => t.ID == cbh.ShopID.Value && t.Status == Mall.Enum.Status.Normal);
                    if (shop != null && long.TryParse(shop.ShopCode, out shopID))
                    {

                    }
                    //商户Code有值取商户上的ShopCode
                    if (shop != null && !string.IsNullOrWhiteSpace(shop.ShopCode))
                    {
                        shopCode = shop.ShopCode;
                    }
                }
                if (shopID == 0)
                {
                    shopID = cbh.ShopID.HasValue ? cbh.ShopID.Value : 0;
                }

                List<MVip.Contract.Param.ConsumePayCModel> consumePayCModels = null;
                if (request.ConsumePayList?.Count > 0)
                {
                    consumePayCModels = new List<MVip.Contract.Param.ConsumePayCModel>();
                    request.ConsumePayList.ForEach(t =>
                    {
                        consumePayCModels.Add(new MVip.Contract.Param.ConsumePayCModel()
                        {
                            PayType = (MVip.Code.Enum.PayType)t.PayType,
                            Amount = t.Amount,
                            PayNo = t.PayNo
                        });
                    });
                }

                MVip.Contract.Model.ApiResult<MVip.Contract.Model.ReturnConsumeModel> response = new MVip.Contract.Model.ApiResult<MVip.Contract.Model.ReturnConsumeModel>();
                try
                {
                    //调用第三方接口
                    response = MallCardHelper.MallCardOutSideHelper.ReturnConsume(new MVip.Contract.Param.ReturnConsumeParam()
                    {
                        MallID = returnconreq.MallID,
                        Channel = (int)request.Channel,
                        Amount = cbh.Amount,
                        TranslateTime = cbh.TradeTime,
                        ShopID = shopID,
                        ShopCode = shopCode,
                        SerialNo = cbh.TradeSerialNo,
                        ReturnAmount = request.ReturnAmount,
                        //QueryMode = new MVip.Contract.Param.QueryMode() { CardNo = (mallcard != null ? mallcard.RefID : "") },
                        QueryMode = new MVip.Contract.Param.QueryMode() { CardNo = mallcard.RefID, Mobile = mallcard.Mobile, DisplayCardNo = mallcard.CardNo },
                        PosNo = cbh.DeviceID,
                        IsAmountDifference = request.IsAmountDifference,
                        BonusAmountDifference = request.BonusAmountDifference,
                        CurrentReturnID = request.CurrentReturnID,
                        ReturnSerialNo = request.ReturnSerialNo,
                        RefID = cbh.TradeID,
                        IsOnlyCheck = request.IsOnlyCheck,
                        ConsumePay = consumePayCModels
                    });
                }
                catch (Exception ex)
                {
                    res.Code = CodeEnum.TimeOut.GetValue();
                    res.Message = CodeEnum.TimeOut.GetDesc() + ex.ToString();
                    return res;
                }
                if (response.Code == 1)
                {
                    res.Data = new ContractModel.ReturnConsume();
                    res.Code = response.Data.Code;
                    res.Message = response.Data.ErrMsg;
                    ///成功或者重试成功
                    if (response.Data.Code == 1 || response.Data.Code == 3105)
                    {
                        if (response.Data.result != null)
                        {
                            double bonusDifference;
                            if (double.TryParse(response.Data.result.BonusDifference, out bonusDifference))
                            {
                                res.Data.BonusDifference = bonusDifference;
                            }
                            long currentReturnID;
                            if (long.TryParse(response.Data.result.CurrentReturnID, out currentReturnID))
                            {
                                res.Data.CurrentReturnID = currentReturnID;
                            }
                            double realBonus;
                            if (double.TryParse(response.Data.result.RealBonus, out realBonus))
                            {
                                res.Data.RealBonus = realBonus;
                            }

                            res.Data.ErrMsg = response.Data.ErrMsg;
                            res.Data.BonusErrMsg = response.Data.result.BonusErrMsg;
                            res.Data.BonusSyncState = (SyncState)response.Data.result.BonusSyncState;
                            res.Data.SyncState = (SyncState)response.Data.result.SyncState;
                            res.Data.ComsumeBonus = response.Data.result.ComsumeBonus;

                            //不为检查，直接执行退
                            if (!request.IsOnlyCheck)
                            {
                                #region 退货退积分发布订阅
                                ClientUser.MQ.Model.MQReturnBonusHistory mqReturnBonusHistory = new MQ.Model.MQReturnBonusHistory()
                                {
                                    ID = 0,
                                    UID = returnconreq.UID,
                                    UserName = cbh.UserName,
                                    MallID = returnconreq.MallID,
                                    ReturnAmount = returnconreq.ReturnAmount,
                                    TradeID = cbh.TradeID,
                                    TradeSerialNo = cbh.TradeSerialNo,
                                    MallName = cbh.MallName,
                                    ShopID = cbh.ShopID,
                                    ShopName = cbh.ShopName,
                                    ShopCode = cbh.ShopCode,
                                    CardNo = cbh.CardNo,
                                    Mobile = cbh.Mobile,
                                    ConsumeAmount = cbh.Amount,
                                    TradeTime = cbh.TradeTime,
                                    ConsBonusHistoryID = cbh.ID,
                                    ReturnSerialNo = returnconreq.ReturnSerialNo,
                                    CurrentReturnID = currentReturnID,
                                    ComsumeBonus = realBonus,
                                    RealBonus = realBonus,
                                    CreateTime = DateTime.Now,
                                    Channel = returnconreq.Channel
                                };

                                try
                                {
                                    ReturnBonusHistoryPub.Pub(mqReturnBonusHistory);
                                    //MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqReturnBonusHistory), "usertopic.returnbonushistory." + mqReturnBonusHistory.MallID, "usertopic");
                                }
                                catch { }
                                #endregion
                            }
                        }
                    }
                    else if (response.Data.Code == ConsumeCodeEnum.BonusNeedDifference.GetValue())
                    {
                        if (response.Data.result != null)
                        {
                            double bonusDifference;
                            if (double.TryParse(response.Data.result.BonusDifference, out bonusDifference))
                            {
                                res.Data.BonusDifference = bonusDifference;
                            }
                            long currentReturnID;
                            if (long.TryParse(response.Data.result.CurrentReturnID, out currentReturnID))
                            {
                                res.Data.CurrentReturnID = currentReturnID;
                            }
                            double realBonus;
                            if (double.TryParse(response.Data.result.RealBonus, out realBonus))
                            {
                                res.Data.RealBonus = realBonus;
                            }

                            res.Data.ComsumeBonus = response.Data.result.ComsumeBonus;
                            res.Data.ErrMsg = response.Data.ErrMsg;
                            res.Data.BonusErrMsg = response.Data.result.BonusErrMsg;
                            res.Data.BonusSyncState = (SyncState)response.Data.result.BonusSyncState;
                            res.Data.SyncState = (SyncState)response.Data.result.SyncState;
                        }
                    }
                    else
                    {
                        res.Code = response.Data.Code;
                        res.Message = response.Data.ErrMsg;
                        res.Data.ErrMsg = response.Data.ErrMsg;

                        if (response.Data.result != null)
                        {
                            res.Data.BonusErrMsg = response.Data.result.BonusErrMsg;
                            res.Data.BonusSyncState = (SyncState)response.Data.result.BonusSyncState;
                            res.Data.SyncState = (SyncState)response.Data.result.SyncState;
                        }
                    }
                }
                else
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
                }
            }
            else
            {
                res = await ReturnConsume(returnconreq);
            }

            if (res.Code == CodeEnum.Success.GetValue() && !request.IsOnlyCheck)
            {
                if (!isNotReturnMa)
                {
                    if (request.IsReturnMA == null || request.IsReturnMA == true)
                    {
                        //TODO 异步退满赠处理
                        await returnFullGiftBusTaskRepo.InsertAsync(new Entity.Task.ReturnFullGiftBusTask()
                        {
                            MallID = cbh.MallID,
                            RefID = cbh.ID,
                            CurrentReturnID = res.Data.CurrentReturnID
                        });
                    }

                }
            }

            return res;
        }

        /// <summary>
        /// 消费退积分接口（提供给开放平台）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ReturnConsumeAndDiscardResponse> ReturnConsumeAndDiscard(ReturnConsumeAndDiscardRequest request)
        {
            ReturnConsumeAndDiscardResponse res = new ReturnConsumeAndDiscardResponse();
            ReturnConsumeAndDiscardModel data = new ReturnConsumeAndDiscardModel();

            ReturnConsumeForOpenRequest returnConsumeForOpenRequest = new ReturnConsumeForOpenRequest();
            returnConsumeForOpenRequest = ModelConverter.ConvertObject<ReturnConsumeAndDiscardRequest, ReturnConsumeForOpenRequest>(request);

            //默认
            returnConsumeForOpenRequest.BonusAmountDifference = 0;
            returnConsumeForOpenRequest.IsAmountDifference = true;
            returnConsumeForOpenRequest.IsOnlyCheck = false;
            returnConsumeForOpenRequest.IsCheckFullGift = false;

            long mallId = 0;
            if (request.SerialNumberStrong != null)
            {
                mallId = request.SerialNumberStrong.MallID;
            }
            else if (request.SerialNumberWeak != null)
            {
                mallId = request.SerialNumberWeak.MallID;
            }
            if (mallId <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallId);
            if (mallcardsetting == null)
            {
                res.Code = CodeEnum.Error.GetValue();
                res.Message = "配置不正确";
                return res;
            }

            //1.先进行退货退积分, 除了返回1，还有3107也表示退款完成
            var returnConsumeRes = await ReturnConsumeForOpen(returnConsumeForOpenRequest);
            if (returnConsumeRes.Data != null)
            {
                data = ModelConverter.ConvertObject<ReturnConsume, ReturnConsumeAndDiscardModel>(returnConsumeRes.Data);
            }
            if (returnConsumeRes.Code != CodeEnum.Success.GetValue() && returnConsumeRes.Code != ConsumeCodeEnum.ConsumeOrderIsSuccess.GetValue())
            {
                data.ReturnState = 1;
                data.ReturnMsg = returnConsumeRes.Message;
                data.DiscardState = 2;
                res.Data = data;
                return res;
            }
            //当返回"消费积分记录不存在"时，认为已经操作成功
            if (returnConsumeRes.Code == ConsumeCodeEnum.ConsumeIsNo.GetValue())
            {
                data.ReturnState = 0;
                data.ReturnMsg = returnConsumeRes.Message;
                data.DiscardState = (mallcardsetting.CRMType == 5 || mallcardsetting.CRMType == 6) ? 0 : 2;
                res.Data = data;
                return res;
            }

             //2. 再进行消费作废(仅支持CRM3.0私有化和CRM3.0云版)。 3rd也需要接入，除了正常返回1，还有199表示消费积分已经作废
            if (mallcardsetting.CRMType == 5 || mallcardsetting.CRMType == 6)
            {
                var userContext = await ThirdPartContext.GetUserHelper(mallId);
                var discardRes = await userContext.ConsumeDiscard(mallId, request.UID,request.SerialNumberStrong,request.SerialNumberWeak,request.UpdatorID,request.Updator,request.Remark);
                if (discardRes.Code != CodeEnum.Success.GetValue())
                {
                    data.DiscardState = 1;
                    data.DiscardMsg = discardRes.Message;
                }
            }
            else
            {
                data.DiscardState = 2;
            }

            res.Data = data;
            return res;
        }

        /// <summary>
        /// 消费作废接口（仅作废不退货，成都IFS核查定制用，仅支持CRM3.0私有化/云版）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> ConsumeDiscard(ConsumeDiscardRequest request)
        {
            ResponseModel res = new ResponseModel();
            long mallId = 0;
            if (request.SerialNumberStrong != null) { mallId = request.SerialNumberStrong.MallID; }
            else if (request.SerialNumberWeak != null) { mallId = request.SerialNumberWeak.MallID; }
            if (mallId <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallId);
            if (mallcardsetting == null)
            {
                res.Code = CodeEnum.Error.GetValue();
                res.Message = "配置不正确";
                return res;
            }
            if (mallcardsetting.CRMType != 5 && mallcardsetting.CRMType != 6)
            {
                res.Code = CodeEnum.Error.GetValue();
                res.Message = "当前商场CRM类型不支持消费作废";
                return res;
            }
            var userContext = await ThirdPartContext.GetUserHelper(mallId);
            return await userContext.ConsumeDiscard(mallId, request.UID, request.SerialNumberStrong, request.SerialNumberWeak, request.UpdatorID, request.Updator, request.Remark);
        }

        /// <summary>
        /// 消费退
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ReturnConsumeResponse> ReturnConsume(ReturnConsumeRequest request)
        {
            ReturnConsumeResponse res = new ReturnConsumeResponse();
            res.Data = new ContractModel.ReturnConsume();
            Entity.ReturnBonusHistory returnBonusHistory = new Entity.ReturnBonusHistory();
            bool isLock = false;
            long returnBonusHistoryID = 0;
            //是否支付宝一致的流程
            bool isAliPay = false;

            #region 基础判断
            if (request.MallID == 0 || request.UID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == request.MallID);
            if (mallcardsetting == null)
            {
                res.Code = CodeEnum.Error.GetValue();
                res.Message = "配置不正确";
                return res;
            }

            //if (mallcardsetting.IsThirdCRM)
            //{
            //    if (request.Channel == ReturnChannelType.Backstage)
            //    {
            //        res.Code = CodeEnum.Error.GetValue();
            //        res.Message = "暂不支持第三方CRM";
            //        return res;
            //    }
            //}

            var cbh = await consBonusHistoryRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == request.UID && t.ID == request.ConsumeBonusHistoryID && t.DataStatus != DataStatus.Invalid);
            if (cbh == null)
            {
                res.Code = ConsumeCodeEnum.ConsumeIsNo.GetValue();
                res.Message = ConsumeCodeEnum.ConsumeIsNo.GetDesc();
                return res;
            }

            //积分审核状态为关闭||待审核
            if (cbh.AuditStatus.HasValue
                && (cbh.AuditStatus.Value == BonusVerifyStatus.Closed || cbh.AuditStatus == BonusVerifyStatus.WaitVerify))
            {
                res.Code = ConsumeCodeEnum.ConsumeIsNo.GetValue();
                res.Message = ConsumeCodeEnum.ConsumeIsNo.GetDesc();
                return res;
            }

            if (cbh.ConsRefundType == ConsRefundType.Refunded)
            {
                res.Code = ConsumeCodeEnum.ConsumeOrderIsSuccess.GetValue();
                res.Message = ConsumeCodeEnum.ConsumeOrderIsSuccess.GetDesc();
                return res;
            }

            if ((decimal)cbh.Amount - (decimal)cbh.ReturnAmount < (decimal)request.ReturnAmount)
            {
                res.Code = ConsumeCodeEnum.ReturnAmountNotEnough.GetValue();
                res.Message = ConsumeCodeEnum.ReturnAmountNotEnough.GetDesc();
                return res;
            }
            #endregion

            #region 可退积分有效期判断
            var returnBonusRule = await returnBonusRuleRepo.GetAsync(t => t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal);
            if (returnBonusRule != null)
            {
                //消费有效期判断
                if (cbh.TradeTime.HasValue)
                {
                    if (cbh.TradeTime.Value.Date.AddDays(returnBonusRule.CanByReturnDay - 1) < DateTime.Now.Date)
                    {
                        res.Data.BonusSyncState = Enum.SyncState.Fail;
                        res.Data.BonusErrMsg = "可退积分有效时间" + returnBonusRule.CanByReturnDay + "天，消费单已超出有效时间";
                        res.Code = Enum.SyncState.Fail.GetValue();
                        res.Message = res.Data.BonusErrMsg;
                        return res;
                    }
                }

                if (returnBonusRule.ForceReturnChannelList?.Count > 0)
                {
                    isAliPay = returnBonusRule.ForceReturnChannelList.Exists(t => t == request.Channel);
                }
            }
            else
            {
                if (request.Channel == ReturnChannelType.AliPay
                    || request.Channel == ReturnChannelType.TMallCloudMall
                    || request.Channel == ReturnChannelType.WeiXinMall
                    || request.Channel == ReturnChannelType.PayBill
                    || request.Channel == ReturnChannelType.Yunshanfu
                    || request.Channel == ReturnChannelType.MeiTuanByMT
                    || request.Channel == ReturnChannelType.MeiTuanByDP
                    || request.Channel == ReturnChannelType.DouYinLaiKe
                    || request.Channel == ReturnChannelType.DouYinTuan
                   )
                {
                    isAliPay = true;
                }

                //判断渠道是否是走支付宝一样刘处理流程
            }
            #endregion


            #region returnBonusHistory赋值

            if (request.CurrentReturnID > 0)
            {
                returnBonusHistory.CurrentReturnID = request.CurrentReturnID;
            }
            else
            {
                returnBonusHistory.CurrentReturnID += (await autoIncrementedRepo.GetIncValue(request.MallID, "ConsBonusHistory", "CurrentReturnID", 1, 100000000));
            }

            returnBonusHistoryID = await returnBonusHistoryRepo.CreateIncIDAsync();
            returnBonusHistory.ID = returnBonusHistoryID;
            returnBonusHistory.UID = request.UID;
            returnBonusHistory.UserName = cbh.UserName;
            returnBonusHistory.MallID = request.MallID;
            returnBonusHistory.ReturnAmount = request.ReturnAmount;
            returnBonusHistory.IsAmountDifference = request.IsAmountDifference;
            returnBonusHistory.TradeID = cbh.TradeID;
            returnBonusHistory.TradeSerialNo = cbh.TradeSerialNo;
            returnBonusHistory.MallName = cbh.MallName;
            returnBonusHistory.ShopID = cbh.ShopID;
            returnBonusHistory.ShopName = cbh.ShopName;
            returnBonusHistory.ShopCode = cbh.ShopCode;
            returnBonusHistory.CardNo = cbh.CardNo;
            returnBonusHistory.Mobile = cbh.Mobile;
            returnBonusHistory.CommercialTypeID = cbh.CommercialTypeID;
            returnBonusHistory.CommercialTypeName = cbh.CommercialTypeName;
            returnBonusHistory.ConsumeAmount = cbh.Amount;
            returnBonusHistory.TradeTime = cbh.TradeTime;
            returnBonusHistory.BonusAmountDifference = request.BonusAmountDifference;
            returnBonusHistory.ConsBonusHistoryID = request.ConsumeBonusHistoryID;
            returnBonusHistory.ReturnSerialNo = request.ReturnSerialNo;
            returnBonusHistory.Channel = request.Channel;
            returnBonusHistory.ThirdPartyID = request.ThirdPartyID;
            returnBonusHistory.ThirdPartyName = request.ThirdPartyName;
            returnBonusHistory.Remarks = request.Remarks;
            if (request.ConsumePayList?.Count > 0)
            {
                returnBonusHistory.ConsumePayList = ModelConverter.ConvertObject<List<ConsumePay>, List<Entity.ConsumePayModel>>(request.ConsumePayList);
            }
            #endregion

            //是否预计算
            if (request.IsOnlyCheck)
            {
                if (request.ReturnAmount <0)
                {
                    res.Code = CodeEnum.ParamsError.GetValue();
                    res.Message = CodeEnum.ParamsError.GetDesc();
                    return res;
                }

                isAliPay = false;

                //初始化积分差价与是否已经补差价的值
                request.BonusAmountDifference = 0;
                request.IsAmountDifference = false;
                returnBonusHistory.BonusAmountDifference = 0;
                returnBonusHistory.IsAmountDifference = false;
            }
            else //直接退货退积分相关
            {

                if (request.CurrentReturnID != 0)
                {

                }
                else if (request.ReturnAmount < 0)
                {
                    res.Code = CodeEnum.ParamsError.GetValue();
                    res.Message = CodeEnum.ParamsError.GetDesc();
                    return res;
                }

                if (request.CurrentReturnID != 0)
                {
                    var rbh = await returnBonusHistoryRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UID && t.ConsBonusHistoryID == request.ConsumeBonusHistoryID && t.CurrentReturnID == request.CurrentReturnID);
                    if (rbh != null && rbh.SyncState == Enum.SyncState.Success)
                    {
                        res.Code = ConsumeCodeEnum.ReturnOrderIsSuccess.GetValue();
                        res.Message = ConsumeCodeEnum.ReturnOrderIsSuccess.GetDesc();
                        res.Data.CurrentReturnID = rbh.CurrentReturnID;
                        res.Data.BonusSyncState = rbh.BonusSyncState;
                        res.Data.BonusErrMsg = rbh.BonusErrMsg;
                        res.Data.RealBonus = rbh.RealBonus;
                        res.Data.BonusDifference = rbh.BonusDifference;
                        return res;
                    }
                }

                ////判断渠道是否是走支付宝一样刘处理流程
                //if (request.Channel == ReturnChannelType.AliPay
                //    || request.Channel == ReturnChannelType.TMallCloudMall
                //    || request.Channel == ReturnChannelType.WeiXinMall
                //    || request.Channel == ReturnChannelType.PayBill
                //    || request.Channel == ReturnChannelType.Yunshanfu)
                //{
                //    isAliPay = true;
                //}

                //判断当前消费单是否被锁定
                var cbhlock = await consBonusHistoryRepo.FindOneAndUpdateAsync(t => t.MallID == request.MallID && t.UserID == request.UID && t.ID == request.ConsumeBonusHistoryID && t.ReturnLock != true, ConsBonusHistoryRepo.Update.Set("ReturnLock", true).Set("CurrentReturnID", returnBonusHistory.CurrentReturnID).Set("UpdateTime", DateTime.Now).Set("UpdatorID", request.UpdatorID).Set("Updator", request.Updator).Set(t => t.ConsRefundType, ConsRefundType.Refunding), writeConcern: WriteConcern.Acknowledged);
                if (cbhlock == null)
                {
                    var currentcbh = await consBonusHistoryRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == request.UID && t.ID == request.ConsumeBonusHistoryID);
                    if (request.Channel == ReturnChannelType.Backstage && (currentcbh.CurrentReturnID != request.CurrentReturnID || currentcbh.UpdatorID != request.UpdatorID))
                    {

                        res.Code = ConsumeCodeEnum.HasNoEndReturnOrder.GetValue();
                        res.Message = "当前消费单已经被" + currentcbh.Updator + "锁定";//ConsumeCodeEnum.HasNoEndReturnOrder.GetDesc();
                        return res;
                    }
                    else if (request.Channel != ReturnChannelType.Backstage && currentcbh.CurrentReturnID != request.CurrentReturnID)
                    {
                        res.Code = ConsumeCodeEnum.HasNoEndReturnOrder.GetValue();
                        res.Message = "当前消费单已经存在一个未完成的退单";//ConsumeCodeEnum.HasNoEndReturnOrder.GetDesc();
                        return res;
                    }
                    else
                    {
                        var rbh = await returnBonusHistoryRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UID && t.SyncState != Enum.SyncState.Success && t.ConsBonusHistoryID == request.ConsumeBonusHistoryID && t.CurrentReturnID == request.CurrentReturnID);
                        if (rbh == null)
                        {
                            res.Code = -1;
                            res.Message = "退单异常";
                            return res;
                        }
                        else
                        {
                            isLock = true;
                            returnBonusHistory = rbh;
                            //returnBonusHistoryID = returnBonusHistory.ID;
                            if (request.IsAmountDifference)
                            {
                                returnBonusHistory.BonusAmountDifference = request.BonusAmountDifference;
                                returnBonusHistory.IsAmountDifference = request.IsAmountDifference;
                            }
                        }
                    }
                }
                else
                {
                    cbh = cbhlock;
                    isLock = false;
                }
            }

            //退消费积分
            var super = await Business.ReturnConsumerCenter.ReturnConsumeFactory.HandlerFactory(returnBonusHistory.MallID);
            Business.ReturnConsumerCenter.ReturnConsumeContext context = new Business.ReturnConsumerCenter.ReturnConsumeContext(super);
            var rcbModel = await context.ReturnConsumeTactic(returnBonusHistory.MallID, returnBonusHistory.UID, returnBonusHistory.ReturnAmount, returnBonusHistory.BonusAmountDifference, returnBonusHistory.IsAmountDifference, returnBonusRule, cbh, returnBonusHistory.CurrentReturnID, request.UpdatorID, request.Updator, request.Channel, isAliPay, request.IsOnlyCheck, returnBonusHistory.Remarks, returnBonusHistory.ReturnSerialNo,request.ConsumePayList);
            returnBonusHistory.BonusDifference = rcbModel.BonusDifference;
            returnBonusHistory.BonusSyncState = rcbModel.BonusSyncState;
            returnBonusHistory.ComsumeBonus = rcbModel.ComsumeBonus;
            returnBonusHistory.RealBonus = rcbModel.RealBonus;
            returnBonusHistory.BonusErrCode = rcbModel.DStatus;
            returnBonusHistory.BonusErrMsg = rcbModel.Message;

            if (rcbModel.DStatus == 1)
            {
                if (rcbModel.BonusDifference > 0
                    && isAliPay)
                {
                    returnBonusHistory.IsBonusNeedDifference = true;
                }
                res.Data.ComsumeBonus = rcbModel.ComsumeBonus;
                res.Data.RealBonus = rcbModel.RealBonus;
                res.Data.BonusSyncState = rcbModel.BonusSyncState;
            }
            else if (rcbModel.DStatus == ConsumeCodeEnum.BonusNeedDifference.GetValue())
            {
                if (isAliPay)
                {
                    res.Data.ComsumeBonus = rcbModel.ComsumeBonus;
                    res.Data.RealBonus = rcbModel.RealBonus;
                    res.Data.BonusSyncState = rcbModel.BonusSyncState;
                }
                else
                {
                    res.Code = ConsumeCodeEnum.BonusNeedDifference.GetValue();
                    res.Message = ConsumeCodeEnum.BonusNeedDifference.GetDesc();
                    res.Data.BonusErrMsg = rcbModel.BonusErrMsg;
                    res.Data.BonusDifference = rcbModel.BonusDifference;
                    res.Data.BonusSyncState = rcbModel.BonusSyncState;
                    res.Data.SyncState = res.Data.BonusSyncState;
                    //2021-4-14 需要补消费积分差值也返回应扣与实际扣除积分(主要预计算使用)
                    res.Data.ComsumeBonus = rcbModel.ComsumeBonus;
                    res.Data.RealBonus = rcbModel.RealBonus;
                }
            }
            else
            {
                res.Code = rcbModel.DStatus;
                res.Message = rcbModel.Message;
            }

            //非预计算执行退货退积分数据编辑
            if (!request.IsOnlyCheck)
            {
                //判断整个流程是否完成
                if (returnBonusHistory.BonusSyncState == Enum.SyncState.Success)
                {
                    returnBonusHistory.SyncState = Enum.SyncState.Success;
                    cbh.ReturnLock = false;
                    cbh.CurrentReturnID = 0;
                    if (cbh.RealAmount == 0)
                    {
                        cbh.ConsRefundType = ConsRefundType.Refunded;
                    }
                    else
                    {
                        cbh.ConsRefundType = ConsRefundType.UnRefund;
                    }
                }

                if (!isLock)
                {
                    //returnBonusHistory.ID = returnBonusHistoryID;
                    returnBonusHistory.CreatorID = request.UpdatorID;
                    returnBonusHistory.Creator = request.Updator;
                    returnBonusHistory.UpdatorID = request.UpdatorID;
                    returnBonusHistory.Updator = request.Updator;
                    await returnBonusHistoryRepo.InsertAsync(returnBonusHistory);
                }
                else
                {
                    returnBonusHistory.UpdatorID = request.UpdatorID;
                    returnBonusHistory.Updator = request.Updator;
                    returnBonusHistory.UpdateTime = DateTime.Now;
                    await returnBonusHistoryRepo.UpdateOneAsync(t => t.ID == returnBonusHistory.ID, returnBonusHistory);
                }

                res.Data.CurrentReturnID = returnBonusHistory.CurrentReturnID;
                await consBonusHistoryRepo.UpdateOneAsync(t => t.ID == cbh.ID, cbh);

                //开放平台退货退积分接口处理失败的不需要保留10分钟待处理状态
                if (request.Channel == ReturnChannelType.OpenInterface && rcbModel.DStatus != 1)
                {
                    await SettleOpenFailedReturn(returnBonusHistory, cbh);
                }

                if (returnBonusHistory.BonusSyncState == Enum.SyncState.Success)
                {
                    #region 退货退积分发布订阅
                    ClientUser.MQ.Model.MQReturnBonusHistory mqReturnBonusHistory = new MQ.Model.MQReturnBonusHistory()
                    {
                        ID = returnBonusHistory.ID,
                        UID = returnBonusHistory.UID,
                        UserName = returnBonusHistory.UserName,
                        MallID = returnBonusHistory.MallID,
                        ReturnAmount = returnBonusHistory.ReturnAmount,
                        TradeID = returnBonusHistory.TradeID,
                        TradeSerialNo = returnBonusHistory.TradeSerialNo,
                        MallName = returnBonusHistory.MallName,
                        ShopID = returnBonusHistory.ShopID,
                        ShopName = returnBonusHistory.ShopName,
                        ShopCode = returnBonusHistory.ShopCode,
                        CardNo = returnBonusHistory.CardNo,
                        Mobile = returnBonusHistory.Mobile,
                        ConsumeAmount = returnBonusHistory.ConsumeAmount,
                        TradeTime = returnBonusHistory.TradeTime,
                        ConsBonusHistoryID = returnBonusHistory.ConsBonusHistoryID,
                        ReturnSerialNo = returnBonusHistory.ReturnSerialNo,
                        CurrentReturnID = returnBonusHistory.CurrentReturnID,
                        ComsumeBonus = returnBonusHistory.ComsumeBonus,
                        RealBonus = returnBonusHistory.RealBonus,
                        CreateTime = DateTime.Now,
                        Channel=returnBonusHistory.Channel,

                    };

                    try
                    {
                        ReturnBonusHistoryPub.Pub(mqReturnBonusHistory);
                        //MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqReturnBonusHistory), "usertopic.returnbonushistory." + returnBonusHistory.MallID, "usertopic");
                    }
                    catch { }
                    #endregion
                    //退货退积分重算积分&消费月度数据
                    //await MallCardUPDeService.UserBonusAndConsumeStaticByMonthRecalculate(new UserCAndBMonthRecalculateRequest()
                    //{
                    //    MallID = request.MallID,
                    //    UserID = request.UID,
                    //    ConsumeDateTime = cbh.CreateTime
                    //});
                    //List<int> crmTypeList = new List<int>() { 2, 3, 5 };
                    //if (mallcardsetting != null && !mallcardsetting.IsThirdCRM && mallcardsetting.IsCardAutoUpgrade && !crmTypeList.Contains(mallcardsetting.CRMType))
                    if (mallcardsetting != null && !mallcardsetting.IsThirdCRM && mallcardsetting.IsCardAutoUpgrade && mallcardsetting.CRMType == 1)
                    {
                        var gteDateGradeRecord = await gradeRecordRepo.GetGteDateAfterGradeRecord(request.MallID, request.UID, null, cbh.CreateTime);
                        //如果时间段后没有等级变更记录不进行升降级重算
                        if (gteDateGradeRecord == null)
                        {
                            return res;
                        }

                        //获取手动调整的变更记录
                        var manualGradeRecord = await gradeRecordRepo.GetManualAdjustGradeRecord(request.MallID, request.UID, null, cbh.CreateTime);
                        //不存在手动调整的变更记录再进行升降级重算
                        if (manualGradeRecord == null)
                        {
                            //触发升降级重算
                            await mallCardUpDeTaskRepo.InsertAsync(new Entity.Task.MallCardUpDeTask()
                            {
                                MallID = request.MallID,
                                UserID = request.UID,
                                UpDeTaskType = UpDeTaskType.Recalculate,
                                ConsumeBonusID = cbh.ID,
                                CalculateTime = cbh.TradeTime.Value,
                                OrderTime = cbh.CreateTime
                            });
                        }
                    }
                    if(mallcardsetting != null  && mallcardsetting.CRMType ==2)
                    {
                        if (returnBonusHistory.RealBonus != 0)
                        {
                            #region 触发通知第三方平台积分变更
                            await MallCardSNSTaskBusiness.AddTask(new Entity.Task.MallCardSNSTask() { Act = 2, UserID = returnBonusHistory.UID, MallID = request.MallID, Bonus = returnBonusHistory.RealBonus, RefID = returnBonusHistory.ID.ToString() });
                            #endregion
                        }
                    }


                    //await MallCardUPDeService.MallCardUpDeGradeRecalculate(new MallCardUpDeRequest()
                    //{
                    //    MallID = request.MallID,
                    //    UserID = request.UID,
                    //    ChangeDateTime = cbh.CreateTime
                    //});
                }
            }

            return res;
        }

        private static async Task SettleOpenFailedReturn(Entity.ReturnBonusHistory returnBonusHistory, ConsBonusHistory cbh)
        {
            if (returnBonusHistory.BonusErrCode == ConsumeCodeEnum.BonusNeedDifference.GetValue())
            {
                await returnBonusHistoryRepo.FindOneAndUpdateAsync(t => t.ID == returnBonusHistory.ID && t.CurrentReturnID == returnBonusHistory.CurrentReturnID && t.Channel == ReturnChannelType.OpenInterface && t.Status == Mall.Enum.Status.Normal && t.SyncState == SyncState.Processing && t.BonusErrCode == ConsumeCodeEnum.BonusNeedDifference.GetValue(), ReturnBonusHistoryRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted).Set(t => t.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                await returnCouponHistoryRepo.FindOneAndUpdateAsync(t => t.MallID == returnBonusHistory.MallID && t.ConsBonusHistoryID == returnBonusHistory.ConsBonusHistoryID && t.CurrentReturnID == returnBonusHistory.CurrentReturnID && t.Status == Mall.Enum.Status.Normal, ReturnCouponHistoryRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted).Set(t => t.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
            }
            else if (returnBonusHistory.BonusErrCode != 1)
            {
                await returnBonusHistoryRepo.FindOneAndUpdateAsync(t => t.ID == returnBonusHistory.ID && t.CurrentReturnID == returnBonusHistory.CurrentReturnID && t.Channel == ReturnChannelType.OpenInterface && t.Status == Mall.Enum.Status.Normal && t.SyncState == SyncState.Processing, ReturnBonusHistoryRepo.Update.Set(t => t.SyncState, SyncState.Fail).Set(t => t.BonusSyncState, SyncState.Fail).Set(t => t.BonusErrMsg, returnBonusHistory.BonusErrMsg).Set(t => t.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
            }
            await consBonusHistoryRepo.FindOneAndUpdateAsync(t => t.ID == cbh.ID && t.CurrentReturnID == returnBonusHistory.CurrentReturnID && t.ReturnLock == true, ConsBonusHistoryRepo.Update.Set(t => t.ReturnLock, false).Set(t => t.CurrentReturnID, 0).Set(t => t.ConsRefundType, ConsRefundType.UnRefund).Set(t => t.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
        }

        public static async Task<UpdateConBonusResponse> UpdateConBonus(UpdateConBonusRequest request)
        {
            UpdateConBonusResponse res = new UpdateConBonusResponse();
            res.Data = new List<ConBonusHistoryCModel>();
            if (request.IDList == null)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            if (request.IDList.Count > 0)
            {
                for (int i = 0; i < request.IDList.Count; i++)
                {
                    ConBonusHistoryCModel cbh = new ConBonusHistoryCModel();
                    long id = request.IDList[i];
                    var model = await consBonusHistoryRepo.FindOneAndUpdateAsync(x => x.ID == id && x.ConsRefundType == Enum.ConsRefundType.UnRefund, t => t.Set(x => x.IsJoinReturn, true));
                    cbh.ID = model.ID;
                    cbh.ConsRefundTypeEnum = (ConsRefundTypeEnum)((int)model.ConsRefundType);
                    res.Data.Add(cbh);
                }
            }
            return res;
        }

        /// <summary>
        /// 获取消费订单详情以及退货详情（提供给开放平台）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetConsumeOrderResponse> GetConsumeOrderDetail(GetConsumeOrderRequest request)
        {
            GetConsumeOrderResponse res = new GetConsumeOrderResponse();
            res.Data = new ConsumeOrder();
            res.Data.ReturnHistoryList = new List<ContractModel.ReturnBonusHistoryModel>();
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
            ConsBonusHistory cons = await ConsumeBonusBusiness.GetConsBonusHistory(request.SerialNumberStrong, request.SerialNumberWeak);
            //消费积分历史记录
            if (cons != null)
            {
                res.Data.CardNo = cons.CardNo;
                res.Data.Amount = cons.Amount;
                res.Data.Bonus = cons.Bonus;
                res.Data.TradeTime = cons.TradeTime;
                res.Data.Mobile = cons.Mobile;
                res.Data.ShopID = cons.ShopID;
                res.Data.RealAmount = cons.RealAmount;
                res.Data.RealBonus = cons.RealBonus;
                res.Data.TradeID = cons.TradeID;

                //退货退积分历史记录
                var returnBonus = await returnBonusHistoryRepo.GetListAsync(t => t.MallID == cons.MallID && t.ConsBonusHistoryID == cons.ID);
                if (returnBonus != null)
                {
                    returnBonus.ForEach(t => res.Data.ReturnHistoryList.Add(new ContractModel.ReturnBonusHistoryModel()
                    {
                        ID = t.ID,
                        ReturnSerialNo = t.ReturnSerialNo,
                        ReturnTime = t.CreateTime,
                        ReturnAmount = t.ReturnAmount,
                        ComsumeBonus = t.ComsumeBonus,
                        RealBonus = t.RealBonus,
                        BonusAmountDifference = t.BonusAmountDifference
                    }));
                }
            }

            return res;
        }

        /// <summary>
        /// 获取消费积分记录详情（提供给开放平台）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetConsumeBonusModelResponse> GetConsumeBonusList(GetConsumeBonusModelRequest request)
        {
            GetConsumeBonusModelResponse res = new GetConsumeBonusModelResponse();
            res.Data = new ConsumeBonusModel();
            res.Data.ConsBonusDetailList = new List<ConsumeBonusDetail>();
            if (request == null)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            if ((request.IDList == null || request.IDList.Count == 0) && request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            long? id = null;
            if (request.PagingID > 0)
                id = request.PagingID;

            var consList = await consBonusHistoryRepo.GetListInterface(request.IDList, request.MallID, request.ShopID, request.UserID, request.Mobile, request.ConsumeStartTime, request.ConsumeEndTime, request.DeviceID, request.TradeSerialNo, request.CreateStartTime, request.CreateEndTime, id, request.PageSize);
            res.Data.Count = await consBonusHistoryRepo.GetCountInterface(request.IDList, request.MallID, request.ShopID, request.UserID, request.Mobile, request.ConsumeStartTime, request.ConsumeEndTime, request.DeviceID, request.TradeSerialNo, request.CreateStartTime, request.CreateEndTime, id);
            if (consList != null && consList.Count > 0)
            {
                res.Data.PagingID = consList[consList.Count - 1].ID;
                consList.ForEach(t => res.Data.ConsBonusDetailList.Add(new ConsumeBonusDetail()
                {
                    ID = t.ID,
                    TradeNo = t.TradeNo,
                    TradeID = t.TradeID,
                    MallID = t.MallID,
                    ShopID = t.ShopID,
                    ShopCode = t.ShopCode,
                    Mobile = t.Mobile,
                    DeviceID = t.DeviceID,
                    TradeSerialNo = t.TradeSerialNo,
                    TradeTime = t.TradeTime,
                    Amount = t.Amount,
                    Bonus = t.Bonus,
                    RealAmount = t.RealAmount,
                    CardNo = t.CardNo,
                    ShopName = t.ShopName,
                    CommercialTypeID = t.CommercialTypeID,
                    CommercialTypeName = t.CommercialTypeName,
                    RealBonus = t.RealBonus,
                    ConsRefundType = t.ConsRefundType
                }));
            }
            return res;
        }

        /// <summary>
        /// 获取集团消费积分记录详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetConsumeBonusModelResponse> GetGroupConsumeBonusList(GetGroupConsumeBonusModelRequest request)
        {
            GetConsumeBonusModelResponse res = new GetConsumeBonusModelResponse();
            res.Data = new ConsumeBonusModel();
            res.Data.ConsBonusDetailList = new List<ConsumeBonusDetail>();
            if (request == null)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            if ((request.MallIDList == null || request.MallIDList.Count == 0))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            long? id = null;
            if (request.PagingID > 0)
                id = request.PagingID;

            var consList = await consBonusHistoryRepo.GetListInterfaceV2(request.MallIDList, request.UserID, request.Mobile, request.ConsumeStartTime, request.ConsumeEndTime, request.CreateStartTime, request.CreateEndTime, id, request.PageSize);
            res.Data.Count = await consBonusHistoryRepo.GetCountInterfaceV2(request.MallIDList, request.UserID, request.Mobile, request.ConsumeStartTime, request.ConsumeEndTime, request.CreateStartTime, request.CreateEndTime, id);
            if (consList != null && consList.Count > 0)
            {
                res.Data.PagingID = consList[consList.Count - 1].ID;
                consList.ForEach(t => res.Data.ConsBonusDetailList.Add(new ConsumeBonusDetail()
                {
                    ID = t.ID,
                    TradeNo = t.TradeNo,
                    TradeID = t.TradeID,
                    ShopID = t.ShopID,
                    ShopCode = t.ShopCode,
                    Mobile = t.Mobile,
                    DeviceID = t.DeviceID,
                    TradeSerialNo = t.TradeSerialNo,
                    TradeTime = t.TradeTime,
                    Amount = t.Amount,
                    Bonus = t.Bonus,
                    RealAmount = t.RealAmount,
                    CardNo = t.CardNo,
                    ShopName = t.ShopName,
                    CommercialTypeID = t.CommercialTypeID,
                    CommercialTypeName = t.CommercialTypeName,
                    RealBonus = t.RealBonus,
                    ConsRefundType = t.ConsRefundType,
                    MallID=t.MallID
                }));
            }
            return res;
        }

        /// <summary>
        /// 检查消费数据是否参与消费积分或满赠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ConsBonusFullGiftResponse> CheckIsConsBonusOrFullGift(ConsBonusFullGiftRequest request)
        {
            ConsBonusFullGiftResponse res = new ConsBonusFullGiftResponse();
            res.Data = new ConsBonusFullGiftModel();
            res.Data.ConsumeBonus = new ConsBonus();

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

            ConsBonusHistory cons = await ConsumeBonusBusiness.GetConsBonusHistory(request.SerialNumberStrong, request.SerialNumberWeak);
            if (cons != null)
            {
                res.Data.IsConsBonus = true;
                res.Data.IsFullGift = cons.IsJoinReturn;
                res.Data.ConsumeBonus.CardNo = cons.CardNo;
                res.Data.ConsumeBonus.Amount = cons.Amount;
                res.Data.ConsumeBonus.Bonus = cons.Bonus;
                res.Data.ConsumeBonus.TradeTime = cons.TradeTime;
                res.Data.ConsumeBonus.Mobile = cons.Mobile;
                res.Data.ConsumeBonus.ShopID = cons.ShopID;
                res.Data.ConsumeBonus.ShopCode = cons.ShopCode;
                res.Data.ConsumeBonus.RealAmount = cons.RealAmount;
                res.Data.ConsumeBonus.RealBonus = cons.RealBonus;
                res.Data.ConsumeBonus.TradeID = cons.TradeID;
            }

            return res;
        }

        /// <summary>
        /// 消费奖励退(生成退货单据)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ReturnConsumeResponse> ReturnConsumeReward(ReturnConsumeRequest request)
        {
            ReturnConsumeResponse res = new ReturnConsumeResponse();
            res.Data = new ContractModel.ReturnConsume();
            Entity.ReturnBonusHistory returnBonusHistory = new Entity.ReturnBonusHistory();
            bool isLock = false;
            long returnBonusHistoryID = 0;
            if (request.MallID == 0 || request.UID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == request.MallID);
            if (mallcardsetting == null)
            {
                res.Code = CodeEnum.Error.GetValue();
                res.Message = "配置不正确";
                return res;
            }

            //if (mallcardsetting.IsThirdCRM)
            //{
            //    if (request.Channel == ReturnChannelType.Backstage)
            //    {
            //        res.Code = CodeEnum.Error.GetValue();
            //        res.Message = "暂不支持第三方CRM";
            //        return res;
            //    }
            //}

            var cbh = await consBonusHistoryRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == request.UID && t.ID == request.ConsumeBonusHistoryID && t.DataStatus != DataStatus.Invalid);
            if (cbh == null)
            {
                res.Code = ConsumeCodeEnum.ConsumeIsNo.GetValue();
                res.Message = ConsumeCodeEnum.ConsumeIsNo.GetDesc();
                return res;
            }

            //积分审核状态为关闭||待审核
            if (cbh.AuditStatus.HasValue
                && (cbh.AuditStatus.Value == BonusVerifyStatus.Closed || cbh.AuditStatus == BonusVerifyStatus.WaitVerify))
            {
                res.Code = ConsumeCodeEnum.ConsumeIsNo.GetValue();
                res.Message = ConsumeCodeEnum.ConsumeIsNo.GetDesc();
                return res;
            }

            //生成退单号
            returnBonusHistory.CurrentReturnID += (await autoIncrementedRepo.GetIncValue(request.MallID, "ConsBonusHistory", "CurrentReturnID", 1, 100000000));

            returnBonusHistoryID = await returnBonusHistoryRepo.CreateIncIDAsync();
            returnBonusHistory.ID = returnBonusHistoryID;
            returnBonusHistory.UID = request.UID;
            returnBonusHistory.UserName = cbh.UserName;
            returnBonusHistory.MallID = request.MallID;
            returnBonusHistory.ReturnAmount = request.ReturnAmount;
            returnBonusHistory.IsAmountDifference = request.IsAmountDifference;
            returnBonusHistory.TradeID = cbh.TradeID;
            returnBonusHistory.TradeSerialNo = cbh.TradeSerialNo;
            returnBonusHistory.MallName = cbh.MallName;
            returnBonusHistory.ShopID = cbh.ShopID;
            returnBonusHistory.ShopName = cbh.ShopName;
            returnBonusHistory.ShopCode = cbh.ShopCode;
            returnBonusHistory.CardNo = cbh.CardNo;
            returnBonusHistory.Mobile = cbh.Mobile;
            returnBonusHistory.CommercialTypeID = cbh.CommercialTypeID;
            returnBonusHistory.CommercialTypeName = cbh.CommercialTypeName;
            returnBonusHistory.ConsumeAmount = cbh.Amount;
            returnBonusHistory.TradeTime = cbh.TradeTime;
            returnBonusHistory.BonusAmountDifference = request.BonusAmountDifference;
            returnBonusHistory.ConsBonusHistoryID = request.ConsumeBonusHistoryID;
            returnBonusHistory.ReturnSerialNo = request.ReturnSerialNo;
            returnBonusHistory.Channel = request.Channel;
            returnBonusHistory.ThirdPartyID = request.ThirdPartyID;
            returnBonusHistory.ThirdPartyName = request.ThirdPartyName;
            returnBonusHistory.Remarks = request.Remarks;

            var returnBonusRule = await returnBonusRuleRepo.GetAsync(t => t.MallID == returnBonusHistory.MallID && t.Status == Mall.Enum.Status.Normal);
            if (returnBonusRule != null)
            {
                //消费有效期判断
                if (cbh.TradeTime.HasValue)
                {
                    if (cbh.TradeTime.Value.Date.AddDays(returnBonusRule.CanByReturnDay - 1) < DateTime.Now.Date)
                    {
                        res.Data.BonusSyncState = Enum.SyncState.Fail;
                        res.Data.BonusErrMsg = "可退积分有效时间" + returnBonusRule.CanByReturnDay + "天，消费单已超出有效时间";
                        res.Code = Enum.SyncState.Fail.GetValue();
                        res.Message = res.Data.BonusErrMsg;
                        return res;
                    }
                }
            }

            //判断当前消费单是否被锁定
            var cbhlock = await consBonusHistoryRepo.FindOneAndUpdateAsync(t => t.MallID == request.MallID && t.UserID == request.UID && t.ID == request.ConsumeBonusHistoryID && t.ReturnLock != true, ConsBonusHistoryRepo.Update.Set("ReturnLock", true).Set("CurrentReturnID", returnBonusHistory.CurrentReturnID).Set("UpdateTime", DateTime.Now).Set("UpdatorID", request.UpdatorID).Set("Updator", request.Updator).Set(t => t.ConsRefundType, ConsRefundType.Refunding), writeConcern: WriteConcern.Acknowledged);
            if (cbhlock == null)
            {
                var currentcbh = await consBonusHistoryRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == request.UID && t.ID == request.ConsumeBonusHistoryID);
                if (request.Channel == ReturnChannelType.Backstage && (currentcbh.CurrentReturnID != request.CurrentReturnID || currentcbh.UpdatorID != request.UpdatorID))
                {

                    res.Code = ConsumeCodeEnum.HasNoEndReturnOrder.GetValue();
                    res.Message = "当前消费单已经被" + currentcbh.Updator + "锁定";//ConsumeCodeEnum.HasNoEndReturnOrder.GetDesc();
                    return res;
                }
                else if (request.Channel != ReturnChannelType.Backstage && currentcbh.CurrentReturnID != request.CurrentReturnID)
                {
                    res.Code = ConsumeCodeEnum.HasNoEndReturnOrder.GetValue();
                    res.Message = "当前消费单已经存在一个未完成的退单";//ConsumeCodeEnum.HasNoEndReturnOrder.GetDesc();
                    return res;
                }
            }
            else
            {
                cbh = cbhlock;
                isLock = false;
            }

            //退消费积分
            //var rcbModel = await ReturnConsumeBusiness.ReturnConsumeBonus(returnBonusHistory.MallID, returnBonusHistory.UID, returnBonusHistory.ReturnAmount, returnBonusHistory.BonusAmountDifference, returnBonusHistory.IsAmountDifference, returnBonusRule, cbh, returnBonusHistoryID, request.UpdatorID, request.Updator);
            returnBonusHistory.BonusDifference = 0;
            returnBonusHistory.BonusSyncState = SyncState.Success;
            returnBonusHistory.ComsumeBonus = 0;
            returnBonusHistory.RealBonus = 0;
            returnBonusHistory.BonusErrCode = 1;
            returnBonusHistory.BonusErrMsg = "";

            //判断整个流程是否完成
            if (returnBonusHistory.BonusSyncState == Enum.SyncState.Success)
            {
                returnBonusHistory.SyncState = Enum.SyncState.Success;
                cbh.ReturnLock = false;
                cbh.CurrentReturnID = 0;
                cbh.ConsRefundType = ConsRefundType.UnRefund;
            }

            if (!isLock)
            {
                //returnBonusHistory.ID = returnBonusHistoryID;
                returnBonusHistory.CreatorID = request.UpdatorID;
                returnBonusHistory.Creator = request.Updator;
                returnBonusHistory.UpdatorID = request.UpdatorID;
                returnBonusHistory.Updator = request.Updator;
                await returnBonusHistoryRepo.InsertAsync(returnBonusHistory);
            }
            else
            {
                res.Code = -1;
                res.Message = "退单异常";
                return res;
            }

            res.Data.CurrentReturnID = returnBonusHistory.CurrentReturnID;
            await consBonusHistoryRepo.UpdateOneAsync(t => t.ID == cbh.ID, cbh);

            return res;
        }

        /// <summary>
        /// 拍照积分登记(暂MP后台调用&&返回Dto对象字段ID)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<RegisterPosTicketBonusResponse> RegisterPosTicketBonus(RegisterPosTicketBonusRequest request)
        {
            RegisterPosTicketBonusResponse res = new RegisterPosTicketBonusResponse();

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


            PosTicketBonus ptbEntity = new PosTicketBonus()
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
                Desc = request.Desc,
                OpDesc = request.OpDesc,
                OrderTotalAmount = request.OrderTotalAmount,
                PromotionTotalAmount = request.PromotionTotalAmount,
                DataSource = request.DataSource,
                CreatorID = request.CreatorID,
                Creator = request.Creator
            };

            if (request.ConsumePayList?.Count > 0)
            {
                ptbEntity.ConsumePayList = ModelConverter.ConvertObject<List<Service.ContractModel.ConsumePayDModel>, List<Mc.ClientUser.Entity.ConsumePayModel>>(request.ConsumePayList);
            }

            if (request.ConsumePromotionList?.Count > 0)
            {
                ptbEntity.ConsumePromotionList = ModelConverter.ConvertObject<List<Service.ContractModel.ConsumePromotionDModel>, List<Mc.ClientUser.Entity.ConsumePromotionModel>>(request.ConsumePromotionList);
            }

            var rvConfig = await _aiReceiptVerifyBusiness.GetReceiptVerifyConfig(request.MallID);
            //var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == request.MallID);
            //是否开启 支持小票识别开关
            if (rvConfig != null && rvConfig.IsOpenInvoiceDiscern)
            {
                ptbEntity.ReceiptSerialNo = Guid.NewGuid().ToString();
                //是否开始猫酷众包审核
                if (rvConfig.IsMallcooOutSource)
                {
                    ptbEntity.IsMcOutSource = true;
                }
            }

            //录入外币
            var advanceConfig = await _advanceConfigRepo.GetAsync(x => x.MallID == request.MallID);
            if (advanceConfig != null && advanceConfig.AmountSupportForeign)
            {
                //如果入参没有录入外币汇率，则取数据库配置
                var _exchangeRateItemList = new List<Mc.ClientUser.Entity.Bonus.ExchangeRateItem>();
                if (request.ExchangeRateItems == null || request.ExchangeRateItems.Count() <= 0)
                {
                    if (advanceConfig != null && advanceConfig.ExchangeRateItems != null && advanceConfig.ExchangeRateItems.Count > 0)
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
                    ptbEntity.Amount = request.Amount;
                    ptbEntity.CurrencyAmount = request.CurrencyAmount;
                    ptbEntity.ExchangeRateItems = _exchangeRateItemList;
                    ptbEntity.Currency = Currency.CNY;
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
                    ptbEntity.Amount = request.Amount = cnyAmount;
                    ptbEntity.CurrencyAmount = request.CurrencyAmount;
                    ptbEntity.ExchangeRateItems = _exchangeRateItemList;
                    ptbEntity.Currency = request.Currency;
                }
            }

            await posTicketBonusRepo.InsertAsync(ptbEntity);
            res.Data = new RegisterPosTicketBonusModel();
            res.Data.ID = ptbEntity.ID;

            //是否开启 支持小票识别开关
            if (rvConfig != null && rvConfig.IsOpenInvoiceDiscern)
            {
                //写入异步任务 (小票识别任务)
                await eventBusTaskRepo.InsertAsync(new Entity.Task.EventBusTask()
                {
                    RefID = ptbEntity.ID,
                    MallID = ptbEntity.MallID,
                    BusinessType = 4,
                    BusinessChannel = 1
                });
            }

            //消息队列发布订阅
            var mq = new MQ.Model.MQPosTicketBonus()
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
                DataSource = ptbEntity.DataSource
            };
            try
            {
                PosTicketUpPub.Pub(mq);
                //MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mq), "user.posticketbonus", "user");
            }
            catch (Exception ex)
            {
            }

            return res;
        }


        public static async Task<GetAdvanceConfigResponse> GetAdvanceConfig(GetAdvanceConfigRequest request)
        {
            GetAdvanceConfigResponse res = new GetAdvanceConfigResponse();

            if (request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var advanceConfig = await _advanceConfigRepo.GetAsync(t => t.MallID == request.MallID && t.Status != Mall.Enum.Status.Deleted);
            if (advanceConfig == null)
            {
                return res;
            }
            
            res.Data = new GetAdvanceConfigCModel();
            res.Data.ID = advanceConfig.ID;
            res.Data.MallID = advanceConfig.MallID;
            res.Data.AmountSupportForeign = advanceConfig.AmountSupportForeign;
            if (advanceConfig.ExchangeRateItems != null)
            {
                res.Data.ExchangeRateItems = ModelConverter.ConvertObject<List<Mc.ClientUser.Entity.Bonus.ExchangeRateItem>, List<ExchangeRateItem>>(advanceConfig.ExchangeRateItems);
            }

            return res;
        }

        public static async Task<Service.ContractModel.GetConsumeBoostRuleResponse> GetConsumeBoostRule(Service.ContractModel.GetConsumeBoostRuleRequest request)
        {
            Service.ContractModel.GetConsumeBoostRuleResponse res = new Service.ContractModel.GetConsumeBoostRuleResponse();

            if (request == null || request.MallID <= 0 || request.UserID <= 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            res = await userContext.GetConsumeBoostRule(request.MallID, request.UserID, request.ShopID, request.ShopCode, request.CommercialTypeId);
            return res;
        }

        public static async Task<Service.ContractModel.GetConsumeBoostRuleBatchResponse> GetConsumeBoostRuleBatch(Service.ContractModel.GetConsumeBoostRuleBatchRequest request)
        {
            Service.ContractModel.GetConsumeBoostRuleBatchResponse res = new Service.ContractModel.GetConsumeBoostRuleBatchResponse();

            if (request == null || request.MallID <= 0 || request.UserID <= 0 || request.ShopIDList == null || request.ShopIDList.Count == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            if (request.ShopIDList.Count > 10)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = "商户数量不能超过10个";
                return res;
            }

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            res = await userContext.GetConsumeBoostRuleBatch(request.MallID, request.UserID, request.ShopIDList);
            return res;
        }

        public static async Task<Service.ContractModel.GetShopConsumeBoostRuleResponse> GetShopConsumeBoostRule(Service.ContractModel.GetShopConsumeBoostRuleRequest request)
        {
            Service.ContractModel.GetShopConsumeBoostRuleResponse res = new Service.ContractModel.GetShopConsumeBoostRuleResponse();

            if (request == null || request.MallID <= 0 || request.ShopIDList == null || request.ShopIDList.Count == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            if (request.ShopIDList.Count > 10)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = "商户数量不能超过10个";
                return res;
            }

            var statusList = new List<Mc.Mall.Enum.Status>() { Mc.Mall.Enum.Status.Normal, Mc.Mall.Enum.Status.Freezed };
            var shopList = await shopRepo.GetListByIds(request.MallID, request.ShopIDList);
            var validShopIDList = shopList.Where(t => statusList.Contains(t.Status)).Select(t => t.ID).ToList();
            if (validShopIDList.Count == 0)
            {
                res.Data = new List<Service.ContractModel.ShopConsumeBoostRuleModel>();
                return res;
            }

            var userContext = await ThirdPartContext.GetUserHelper(request.MallID);
            res = await userContext.GetShopConsumeBoostRule(request.MallID, validShopIDList);
            return res;
        }
    }
}
