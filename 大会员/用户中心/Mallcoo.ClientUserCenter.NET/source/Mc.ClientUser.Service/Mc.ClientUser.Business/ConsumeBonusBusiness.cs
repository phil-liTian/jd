using Mc.ClientUser.Business.BonusTacticCenter;
using Mc.ClientUser.Business.MQPublish;
using Mc.ClientUser.Code;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Consumes;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using Org.BouncyCastle.Math.EC.Multiplier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business
{
    public class ConsumeBonusBusiness
    {
        private static ConsBonusHistoryUniqueIndexRepo consBonusHistoryUniqueIndexRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsBonusHistoryUniqueIndexRepo>();
            }
        }
        private static ConsBonusHistoryRepo consBonusHistoryRepo
        {

            get
            {
                return RepositoryContainer.Resolve<ConsBonusHistoryRepo>();
            }
        }
        //private static UserUpDeStaticRepo userUpDeStaticRepo
        //{
        //    get
        //    {
        //        return RepositoryContainer.Resolve<UserUpDeStaticRepo>();
        //    }
        //}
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
        private static MallCardUpDeTaskRepo mallCardUpDeTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardUpDeTaskRepo>();
            }
        }

        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }
        private static ConsumeRepo consumeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeRepo>();
            }
        }

        private static MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }

        /// <summary>
        /// 消费积分
        /// </summary>
        public static async Task<GetConsumeBonusResponse> GetConsumeBonus(GetConsumeBonusRequest request)
        {
            GetConsumeBonusResponse res = new GetConsumeBonusResponse();
            res.Data = new ConsumeBonus();
            res.Data.MallID = request.MallID;
            res.Data.ShopID = request.ShopID;
            if (request.MallID == 0 || request.UserID == 0 || string.IsNullOrEmpty(request.TradeID) || request.TradeTime == null || (request.ShopID == 0 && string.IsNullOrEmpty(request.ShopCode)))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            //消费时间大于当前时间+2天(2天后的23:59:59)
            /*if (request.TradeTime > DateTime.Now.Date.AddDays(3).AddMilliseconds(-1))
            {
                res.Code = ConsumeCodeEnum.ConsumeTimeNotGtCurrentTime.GetValue();
                res.Message = ConsumeCodeEnum.ConsumeTimeNotGtCurrentTime.GetDesc();
                return res;
            }*/
            #region 消费时间与当前时间的校验判断
            var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == request.MallID);
            //默认: 消费时间小于当前时间+2天(日期加2)内的消费可申请
            DateTime tradeEndTime = DateTime.Now.AddDays(2);
            if (mallConfig != null && mallConfig.ConsumeDayAfter.HasValue)
            {
                //消费时间 <= 【当前时间+ConsumeDayAfter】 才可以积分
                tradeEndTime = DateTime.Now.AddDays(mallConfig.ConsumeDayAfter.Value);
            }
            if (request.TradeTime > tradeEndTime)
            {
                res.Code = Mc.ClientUser.Code.ConsumeCodeEnum.ConsumeTimeNotGtCurrentTime.GetValue();
                res.Message = Mc.ClientUser.Code.ConsumeCodeEnum.ConsumeTimeNotGtCurrentTime.GetDesc();
                try
                {
                    Mc.ClientUser.Util.Loger.GetInstance.LogBiz(request.MallID, request.UserID, "消费积分", $"消费积分失败：消费时间超过允许范围，TradeTime={request.TradeTime}, 允许截止时间={tradeEndTime}","", request.Header.TraceID);
                }catch{}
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
            if (request.TradeTime.AddDays(day) < submitTime)
            {
                res.Code = Mc.ClientUser.Code.ConsumeCodeEnum.ConsumeTimeBeforeConsumeDay.GetValue();
                res.Message = Mc.ClientUser.Code.ConsumeCodeEnum.ConsumeTimeBeforeConsumeDay.GetDesc();
                try
                {
                    Mc.ClientUser.Util.Loger.GetInstance.LogBiz(request.MallID, request.UserID, "消费积分", $"消费积分失败：消费时间超出{day}天限制，TradeTime={request.TradeTime}, SubmitTime={submitTime}", "", request.Header.TraceID);
                } catch{}
                return res;
            }

            #endregion

            var mall = await mallRepo.GetAsync(t => t.ID == request.MallID);
            if (mall != null && mall.Status != Mall.Enum.Status.Normal)
            {
                res.Code = CodeEnum.MallNotNormal.GetValue();
                res.Message = CodeEnum.MallNotNormal.GetDesc();
                return res;
            }
            Shop shop = null;
            if (request.ShopID != 0)
            {
                shop = await shopRepo.GetAsync(x => x.ID == request.ShopID);
                if (shop == null || shop.Status != Mall.Enum.Status.Normal)
                {
                    res.Code = CodeEnum.ShopNotNormal.GetValue();
                    res.Message = CodeEnum.ShopNotNormal.GetDesc();
                    return res;
                }
            }
            var user = await userRepo.GetAsync(t => t.ID == request.UserID && t.Status == Mall.Enum.Status.Normal);
            if (user == null || user.Status != Mall.Enum.Status.Normal)
            {
                res.Code = CodeEnum.UserIsNull.GetValue();
                res.Message = CodeEnum.UserIsNull.GetDesc();
                try
                {
                    Mc.ClientUser.Util.Loger.GetInstance.LogBiz(request.MallID, request.UserID, "消费积分", $"消费积分失败：用户不存在或状态异常，UserID={request.UserID}", "", request.Header.TraceID);
                }catch{}
                return res;
            }

            #region 重复积分判断
            //查询消费积分(审核状态不等于关闭&&数据状态不等于作废的)
            var cons = await consBonusHistoryRepo.GetAsync(t => t.MallID == request.MallID && t.TradeID == request.TradeID && t.AuditStatus != BonusVerifyStatus.Closed && t.DataStatus != DataStatus.Invalid, readPreference: ReadPreference.PrimaryPreferred);
            if (cons != null)
            {
                res.Data.CreateTime = cons.CreateTime;

                if (cons.UserID == request.UserID)
                {
                    res.Code = ConsumeCodeEnum.ConsumeHasBonus.GetValue();
                    res.Message = ConsumeCodeEnum.ConsumeHasBonus.GetDesc();

                    //res.Data.CurBonus = cons.RealBonus;
                    //res.Data.TotalBonus = cons.TotalBonus;
                    res.Data.Bonus = cons.Bonus;
                    res.Data.IsOnlyMark = cons.IsOnlyMark;
                    res.Data.TradeID = cons.TradeID;

                    res.Data.BusinessCode = cons.AuditStatus != null && cons.AuditStatus == BonusVerifyStatus.WaitVerify ? 11 : 0;
                }
                else
                {
                    res.Code = ConsumeCodeEnum.ConsumeHasBonusByOther.GetValue();
                    res.Message = ConsumeCodeEnum.ConsumeHasBonusByOther.GetDesc();
                }

                return res;
            }
            #endregion

            //积分计算 
            Mc.ClientUser.Service.ContractModel.BonusPostRequest requestBonus = new Mc.ClientUser.Service.ContractModel.BonusPostRequest()
            {
                Cost = request.Amount,
                BonusAction = Enum.BonusAction.Cost,
                BonusChannel = request.ConsBonusOrigin.GetValue(),
                BonusChannelName = request.ConsBonusOrigin.GetDesc(),
                AppChannelID = request.AppChannelID,
                AppChannelName = request.AppChannelName,
                Reason = request.Desc,
                Other = request.Other,
                UserID = request.UserID,
                MallID = request.MallID,
                ShopID = request.ShopID,
                ShopCode = request.ShopCode,
                DeviceID = request.DeviceID,
                //BonusTime = DateTime.Now,
                BonusTime = request.TradeTime,
                SubmitTime=request.SubmitTime,
                RefID = request.TradeID,
                TradeSerialNo = request.TradeSerialNo,
                Remark1 = request.TradeSerialNo,
                Remark2 = shop != null ? shop.Name : "",
                Remark3 = request.Amount.ToString(),
                Remark4 = request.TradeTime.ToString(),
                CreatorID = request.OpreateUserID,
                Creator = request.OpreateUserName,
                PayType = request.PayType,
                BusinessSourceID = request.BusinessSourceID,
                BusinessSourceData = request.BusinessSourceData,
            };

            List<string> consPhotoList = new List<string>();
            try
            {
                if (request.ConsumePhotoList?.Count > 0)
                {
                    foreach (var csPhoto in request.ConsumePhotoList)
                    {
                        if (!string.IsNullOrWhiteSpace(csPhoto))
                        {
                            var photo = csPhoto.Contains("http://") || csPhoto.Contains("https://") ? csPhoto : Util.ImageUtility.GetPhotoByUrl(csPhoto, 1080, 1, Util.PhotoResizeTypeEnum.WidthBase);
                            consPhotoList.Add(photo);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                consPhotoList = request.ConsumePhotoList;
            }

            var super = await Business.BonusTacticCenter.BonusTacticFactary.HandlerFactory(requestBonus.MallID, (BonusAction)requestBonus.BonusAction);
            BonusTacticContext context = new BonusTacticContext(super);
            var response = await context.BonusTactic(requestBonus.MallID, requestBonus.ShopID, requestBonus.UserID, (BonusAction)requestBonus.BonusAction, requestBonus.RefID, requestBonus.Bonus, requestBonus.Cost, requestBonus.TradeSerialNo, requestBonus.BonusTime, requestBonus.Reason, requestBonus.CreatorID, requestBonus.Creator, requestBonus.isOnlyCheck, requestBonus.ShopCode, requestBonus.DeviceID, requestBonus.BonusChannel, requestBonus.BonusChannelName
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
                , request.ConsumePayList
                , request.ConsumeSkuList
                , consumePhotoList: consPhotoList
                , tradeNo: request.TradeNo
                , submitTime: requestBonus.SubmitTime
                , currency:request.Currency
                , currencyAmount:request.CurrencyAmount
                , exchangeRate:request.ExchangeRate
                , exchangeRateItems:request.ExchangeRateItems
                ,multiplier: request.Multiplier
                ,notBonus:request.NotBonus
                );

            try
            {
                Mc.ClientUser.Util.Loger.GetInstance.LogBiz(request.MallID, request.UserID, "消费积分", $"执行消费处理成功，响应为：{JsonConvert.SerializeObject(response)}", "", request.Header.TraceID);
            }
            catch { }

            //var response = await BonusService.ModifyVipBonus(requestBonus);
            //接口返回成功或者返回11（风控中心待审核）或者返回12 积分异步处理中
            if (response.Code == 1 || response.Code == 11 || response.Code==12)
            {
                //2021-8-6 会员判断查询,为了支持消费引导开卡，所以挪到这里
                var mallcard = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UserID && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                if (mallcard == null)
                {
                    res.Code = CodeEnum.MallCardIsNull.GetValue();
                    res.Message = CodeEnum.MallCardIsNull.GetDesc();
                    try
                    {
                        Mc.ClientUser.Util.Loger.GetInstance.LogBiz(request.MallID, request.UserID, "消费积分", "消费积分失败：用户未绑定会员卡", "", request.Header.TraceID);
                    }catch{}
                    return res;
                }

                res.Data.CurBonus = response.Data.Bonus;
                res.Data.TotalBonus = response.Data.TotalBonus;
                res.Data.Bonus = response.Data.GetBonus;
                res.Data.IsOnlyMark = response.Data.IsOnlyMark;
                res.Data.TradeID = request.TradeID;
                res.Data.TradeSerialNo = requestBonus.TradeSerialNo;
                res.Data.UserID = requestBonus.UserID;

                var model = new ConsBonusHistory();

                //记录唯一索引
                string uniqueindex;
                var filter = GetUnicIndex(request.MallID, request.ShopID, request.ShopCode, request.Amount, request.TradeTime, request.DeviceID, request.TradeSerialNo, out uniqueindex);
                try
                {
                    await consBonusHistoryUniqueIndexRepo.InsertAsync(new ConsBonusHistoryUniqueIndex() { ID = uniqueindex }, writeConcern: WriteConcern.Acknowledged);
                }
                catch
                {

                }
                //等级记录
                model.UserID = request.UserID;
                //model.UserName = user.Name;
                model.Amount = request.Amount;
                model.RealAmount = request.Amount;
                model.Bonus = res.Data.Bonus;
                model.RealBonus = res.Data.Bonus;
                model.DesiredBonus = res.Data.Bonus;
                model.BonusAction = Enum.BonusAction.Cost;
                model.ConsBonusOrigin = request.ConsBonusOrigin;
                model.PayType = request.PayType;
                model.AppChannelID = request.AppChannelID;
                model.AppChannelName = request.AppChannelName;
                model.BusinessSourceID = request.BusinessSourceID;
                model.BusinessSourceData = request.BusinessSourceData;
                model.DeviceID = request.DeviceID;
                model.MallID = request.MallID;
                model.CardNo = mallcard.CardNo;
                //model.MallName =
                model.Mobile = user.Mobile;
                model.TradeID = request.TradeID;
                model.TradeSerialNo = request.TradeSerialNo;
                model.TradeNo = request.TradeNo;
                model.TradeTime = request.TradeTime;
                model.CreatorID = request.OpreateUserID;
                model.Creator = request.OpreateUserName;
                model.Updator = request.OpreateUserName;
                model.UpdatorID = request.OpreateUserID;
                model.IsOnlyMark = response.Data.IsOnlyMark;
                model.Desc = request.Desc;
                model.Other = request.Other;
                model.PayType = request.PayType;
                model.Currency = request.Currency;
                model.CurrencyAmount = request.CurrencyAmount;
                model.ExchangeRate = request.ExchangeRate;
                if (request.ExchangeRateItems != null)
                {
                    model.ExchangeRateItems = ModelConverter.ConvertObject<List<ExchangeRateItem>, List<Mc.ClientUser.Entity.Bonus.ExchangeRateItem>>(request.ExchangeRateItems); 
                }
                if (shop != null)
                {
                    model.ShopID = request.ShopID;
                    model.ShopName = shop.Name;
                    model.CommercialTypeID = shop.CommercialTypeID;
                    model.CommercialTypeName = shop.CommercialTypeName;
                }
                model.ShopCode = request.ShopCode;
                //Code返回11"风控中心待审核处理"
                if (response.Code == 11)
                {
                    model.AuditStatus = BonusVerifyStatus.WaitVerify;
                    res.Code = CodeEnum.Success.GetValue();
                    res.Message = "";
                    res.Data.BusinessCode = 11;
                }
                //Code返回11"异步积分处理中"
                if (response.Code == 12)
                {
                    res.Code = CodeEnum.Success.GetValue();
                    res.Message = "异步处理中";
                    res.Data.BusinessCode = 12;
                    model.BonusAsyncStatus = BonusAsyncStatus.Wait;
                }
                model.CardTypeID = response.Data.CardTypeID;
                await consBonusHistoryRepo.InsertAsync(model, writeConcern: WriteConcern.Acknowledged);
                ///更新消费表上的当前会员卡字段
                await consumeRepo.FindOneAndUpdateAsync(t => t.TradeID == model.TradeID && t.MallID == model.MallID,
                    ConsumeRepo.Update.Set(t => t.CardTypeID, model.CardTypeID).Set(t => t.UpdateTime, DateTime.Now));

                res.Data.CreateTime = model.CreateTime;
                res.Message = response.Message;

                //消费统计
                var update = MallCardRepo.Update.Inc(x => x.TotalConsume, request.Amount).Set("UpdateTime", DateTime.Now);
                var upres = await mallCardRepo.FindOneAndUpdateAsync(t => t.ID == mallcard.ID, update, writeConcern: WriteConcern.Acknowledged);
                var mallCardSetting = await mallCardSettingRepo.GetAsync(t => t.MallID == request.MallID);
                //List<int> crmTypeList = new List<int>() { 2, 3, 5 };
                //if (mallCardSetting != null && !mallCardSetting.IsThirdCRM && mallCardSetting.IsCardAutoUpgrade && !crmTypeList.Contains(mallCardSetting.CRMType))
                if (mallCardSetting != null && !mallCardSetting.IsThirdCRM && mallCardSetting.IsCardAutoUpgrade && mallCardSetting.CRMType==1)
                {
                    await mallCardUpDeTaskRepo.InsertAsync(new Entity.Task.MallCardUpDeTask()
                    {
                        MallID = model.MallID,
                        UserID = model.UserID,
                        UpDeTaskType = UpDeTaskType.Normal,
                        OrderTime = DateTime.Now,
                        CalculateTime = request.TradeTime
                    });
                }
                //if (response.Code == 1)
                //{
                //    //消费积分数据入队列
                //    ClientUser.MQ.Model.MQConsumeBonus mqconsume = new ClientUser.MQ.Model.MQConsumeBonus()
                //    {
                //        MallID = model.MallID,
                //        MallName = model.MallName,
                //        ShopID = model.ShopID,
                //        ShopName = model.ShopName,
                //        ShopCode = model.ShopCode,
                //        UserID = model.UserID,
                //        UserName = model.UserName,
                //        CardNo = model.CardNo,
                //        Mobile = model.Mobile,
                //        CommercialTypeID = model.CommercialTypeID,
                //        CommercialTypeName = model.CommercialTypeName,
                //        Amount = model.Amount,
                //        TradeID = model.TradeID,
                //        TradeNo = model.TradeNo,
                //        TradeSerialNo = model.TradeSerialNo,
                //        DeviceID = model.DeviceID,
                //        TradeTime = model.TradeTime,
                //        ConsBonusOrigin = model.ConsBonusOrigin,
                //        PayType = model.PayType,
                //        AppChannelID = model.AppChannelID,
                //        AppChannelName = model.AppChannelName,
                //        BusinessSourceID = model.BusinessSourceID,
                //        BusinessSourceData = model.BusinessSourceData,
                //        BonusAction = model.BonusAction,
                //        Bonus = model.Bonus,
                //        BasicConsumeBonus = response.Data.BasicConsumeBonus,
                //        CurrentBonus = res.Data.CurBonus,
                //        Desc = model.Desc,
                //        Other = model.Other,
                //        CreatorID = model.CreatorID,
                //        Creator = model.Creator,
                //        UpdatorID = model.UpdatorID,
                //        Updator = model.Updator,
                //        CreateTime = model.UpdateTime,
                //        CardTypeID = model.CardTypeID,
                //        ConsumePhotoList = consPhotoList
                //    };
                //    ConsumeBonusPub.Pub(mqconsume);
                //}
            }
            else
            {
                res.Code = response.Code;
                res.Message = response.Message;
            }
            return res;
        }

        /// <summary>
        /// 判重验证
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="shopid"></param>
        /// <param name="shopcode"></param>
        /// <param name="amount"></param>
        /// <param name="tradetime"></param>
        /// <param name="deviceID"></param>
        /// <param name="tradeSerialNo"></param>
        /// <returns></returns>
        public static async Task<long> ConsumeValidate(long mallid, long shopid, string shopcode, double amount, DateTime tradetime, string deviceID, string tradeSerialNo)
        {
            string uniqueindex = "";
            Expression<Func<ConsBonusHistory, bool>> filterExp = null;
            ConsBonusHistory hasConsBonusHistory = null;
            //交易流水号不为空
            filterExp = GetUnicIndex(mallid, shopid, shopcode, amount, tradetime, deviceID, tradeSerialNo, out uniqueindex);
            var chuin = await consBonusHistoryUniqueIndexRepo.GetAsync(t => t.ID == uniqueindex, readPreference: ReadPreference.PrimaryPreferred);
            if (chuin != null)
            {
                hasConsBonusHistory = await consBonusHistoryRepo.GetAsync(filterExp);
                if (hasConsBonusHistory != null)
                {
                    return hasConsBonusHistory.ID;
                }
            }
            if (filterExp != null)
            {
                hasConsBonusHistory = await consBonusHistoryRepo.GetAsync(filterExp);
            }
            if (hasConsBonusHistory != null)
            {
                if ((!string.IsNullOrEmpty(tradeSerialNo) && !string.IsNullOrEmpty(hasConsBonusHistory.TradeSerialNo) && hasConsBonusHistory.TradeSerialNo != tradeSerialNo)
                    || (!string.IsNullOrEmpty(deviceID) && !string.IsNullOrEmpty(hasConsBonusHistory.DeviceID) && hasConsBonusHistory.DeviceID != deviceID))
                {
                    return 0;
                }
                else
                {
                    return hasConsBonusHistory.ID;
                }
            }
            return 0;
        }

        private static Expression<Func<ConsBonusHistory, bool>> GetUnicIndex(long mallid, long shopid, string shopcode, double amount, DateTime tradetime, string deviceID, string tradeSerialNo, out string uniqueindex)
        {
            uniqueindex = "";
            Expression<Func<ConsBonusHistory, bool>> filterExp = null;
            if (!string.IsNullOrEmpty(tradeSerialNo) || !string.IsNullOrEmpty(deviceID))
            {
                if (shopid != 0)
                {
                    uniqueindex = string.Format("{0}{1}{2}{3}{4}{5}", mallid, shopid, tradeSerialNo, amount, tradetime, deviceID);
                    filterExp = t => t.MallID == mallid && t.ShopID == shopid && t.Amount == amount && t.TradeTime == tradetime;
                }
                else if (!string.IsNullOrEmpty(shopcode))
                {
                    uniqueindex = string.Format("{0}{1}{2}{3}{4}{5}", mallid, shopcode, tradeSerialNo, amount, tradetime, deviceID);
                    filterExp = t => t.MallID == mallid && t.ShopCode == shopcode && t.Amount == amount && t.TradeTime == tradetime;
                }
                //if (string.IsNullOrEmpty(deviceID))
                //{
                //    uniqueindex += deviceID;
                //}
            }
            else
            {
                uniqueindex = string.Format("{0}{1}{2}{3}", mallid, shopid, amount, tradetime);
                filterExp = t => t.MallID == mallid && t.ShopID == shopid && t.Amount == amount && t.TradeTime == tradetime;
            }
            return filterExp;
        }
        /// <summary>
        /// 通过强弱流水号查询消费积分
        /// </summary>
        /// <param name="serialNumberStrong"></param>
        /// <param name="serialNumberWeak"></param>
        /// <returns></returns>
        public static async Task<ConsBonusHistory> GetConsBonusHistory(SerialNumberStrong serialNumberStrong, SerialNumberWeak serialNumberWeak)
        {
            ConsBonusHistory cons = null;
            //强参模式查询(商场+商户+交易单号)
            if (serialNumberStrong != null)
            {
                cons = await consBonusHistoryRepo.GetAsync(t => t.MallID == serialNumberStrong.MallID && ((!string.IsNullOrEmpty(serialNumberStrong.ShopCode) && t.ShopCode == serialNumberStrong.ShopCode) || (serialNumberStrong.ShopID != 0 && t.ShopID == serialNumberStrong.ShopID)) && t.TradeNo == serialNumberStrong.TradeNo,readPreference:ReadPreference.PrimaryPreferred);
            }
            //弱参模式查询(商场+商户+消费金额+消费时间)
            else if (serialNumberWeak != null)
            {
                cons = await consBonusHistoryRepo.GetAsync(t => t.MallID == serialNumberWeak.MallID && ((!string.IsNullOrEmpty(serialNumberWeak.ShopCode) && t.ShopCode == serialNumberWeak.ShopCode) || (serialNumberWeak.ShopID != 0 && t.ShopID == serialNumberWeak.ShopID)) && t.Amount == serialNumberWeak.Amount && t.TradeTime == serialNumberWeak.TradeTime, readPreference: ReadPreference.PrimaryPreferred);
                if (cons == null)
                {
                    return cons;
                }

                // 是否执行过其他条件查询
                bool isExeOtherConditions = false;
                ConsBonusHistory consTemp = null;
                //其他条件：设备ID判断查询
                if (!string.IsNullOrEmpty(serialNumberWeak.DeviceID) && !string.IsNullOrEmpty(cons.DeviceID) && (serialNumberWeak.DeviceID != cons.DeviceID))
                {
                    isExeOtherConditions = true;
                    consTemp = await consBonusHistoryRepo.GetAsync(t => t.MallID == serialNumberWeak.MallID && ((!string.IsNullOrEmpty(serialNumberWeak.ShopCode) && t.ShopCode == serialNumberWeak.ShopCode) || (serialNumberWeak.ShopID != 0 && t.ShopID == serialNumberWeak.ShopID)) && t.Amount == serialNumberWeak.Amount && t.TradeTime == serialNumberWeak.TradeTime && t.DeviceID == serialNumberWeak.DeviceID, readPreference: ReadPreference.PrimaryPreferred);
                    if (consTemp != null)
                    {
                        return consTemp;
                    }
                    //cons = consTemp;
                }
                //其他条件：交易流水号判断查询
                if (consTemp == null && !string.IsNullOrEmpty(serialNumberWeak.TradeSerialNo) && !string.IsNullOrEmpty(cons.TradeSerialNo) && (serialNumberWeak.TradeSerialNo != cons.TradeSerialNo))
                {
                    isExeOtherConditions = true;
                    consTemp = await consBonusHistoryRepo.GetAsync(t => t.MallID == serialNumberWeak.MallID && ((!string.IsNullOrEmpty(serialNumberWeak.ShopCode) && t.ShopCode == serialNumberWeak.ShopCode) || (serialNumberWeak.ShopID != 0 && t.ShopID == serialNumberWeak.ShopID)) && t.Amount == serialNumberWeak.Amount && t.TradeTime == serialNumberWeak.TradeTime && t.TradeSerialNo == serialNumberWeak.TradeSerialNo, readPreference: ReadPreference.PrimaryPreferred);
                    if (consTemp != null)
                    {
                        return consTemp;
                    }
                    //cons = consTemp;
                }
                //执行过其他条件并且没有查询到数据时
                if (isExeOtherConditions && consTemp == null)
                {
                    cons = consTemp;
                }
            }
            return cons;
        }

        /// <summary>
        /// 通过强弱流水号查询消费记录
        /// </summary>
        /// <param name="serialNumberStrong"></param>
        /// <param name="serialNumberWeak"></param>
        /// <returns></returns>
        public static async Task<Mc.ClientUser.Entity.Consumes.Consume> GetConsumeHistory(SerialNumberStrong serialNumberStrong, SerialNumberWeak serialNumberWeak, long? userid = null, int? channel = null, ConsBonusOrigin? consBonusOrigin = null, string appChannelID = "")
        {
            Mc.ClientUser.Entity.Consumes.Consume cons = null;
            if (serialNumberStrong != null)
            {
                if (serialNumberStrong.ShopID != 0)
                {
                    cons = await consumeRepo.GetAsync(t => t.MallID == serialNumberStrong.MallID && t.ShopID == serialNumberStrong.ShopID && t.TradeNO == serialNumberStrong.TradeNo && t.DataStatus != DataStatus.Invalid, readPreference: ReadPreference.PrimaryPreferred);
                }
                else if (!string.IsNullOrEmpty(serialNumberStrong.ShopCode))
                {
                    cons = await consumeRepo.GetAsync(t => t.MallID == serialNumberStrong.MallID && t.ShopCode == serialNumberStrong.ShopCode && t.TradeNO == serialNumberStrong.TradeNo && t.DataStatus != DataStatus.Invalid, readPreference: ReadPreference.PrimaryPreferred);
                }
            }
            else if (serialNumberWeak != null)
            {
                if (serialNumberWeak.ShopID != 0)
                {
                    cons = await consumeRepo.GetAsync(t => t.MallID == serialNumberWeak.MallID && t.ShopID == serialNumberWeak.ShopID && t.Amount == serialNumberWeak.Amount && t.TradeTime == serialNumberWeak.TradeTime && t.DataStatus != DataStatus.Invalid, readPreference: ReadPreference.PrimaryPreferred);
                }
                else if (!string.IsNullOrEmpty(serialNumberWeak.ShopCode))
                {
                    cons = await consumeRepo.GetAsync(t => t.MallID == serialNumberWeak.MallID && t.ShopCode == serialNumberWeak.ShopCode && t.Amount == serialNumberWeak.Amount && t.TradeTime == serialNumberWeak.TradeTime && t.DataStatus != DataStatus.Invalid, readPreference: ReadPreference.PrimaryPreferred);
                }
                if (cons != null)
                {
                    Mc.ClientUser.Entity.Consumes.Consume consTemp = null;

                    if ((!string.IsNullOrEmpty(serialNumberWeak.DeviceID) && !string.IsNullOrEmpty(cons.DeviceID) && (serialNumberWeak.DeviceID != cons.DeviceID)) || (consTemp == null && !string.IsNullOrEmpty(serialNumberWeak.TradeSerialNo) && !string.IsNullOrEmpty(cons.TradeSerialNo) && (serialNumberWeak.TradeSerialNo != cons.TradeSerialNo)))
                    {
                        if (!string.IsNullOrEmpty(serialNumberWeak.DeviceID) && !string.IsNullOrEmpty(cons.DeviceID) && (serialNumberWeak.DeviceID != cons.DeviceID))
                        {
                            consTemp = await consumeRepo.GetAsync(t => t.MallID == serialNumberWeak.MallID && ((!string.IsNullOrEmpty(serialNumberWeak.ShopCode) && t.ShopCode == serialNumberWeak.ShopCode) || (serialNumberWeak.ShopID != 0 && t.ShopID == serialNumberWeak.ShopID)) && t.Amount == serialNumberWeak.Amount && t.TradeTime == serialNumberWeak.TradeTime && t.DeviceID == serialNumberWeak.DeviceID && t.DataStatus != DataStatus.Invalid, readPreference: ReadPreference.PrimaryPreferred);
                            if (serialNumberWeak.ShopID != 0)
                            {
                                consTemp = await consumeRepo.GetAsync(t => t.MallID == serialNumberWeak.MallID && t.ShopID == serialNumberWeak.ShopID && t.Amount == serialNumberWeak.Amount && t.TradeTime == serialNumberWeak.TradeTime && t.DeviceID == serialNumberWeak.DeviceID && t.DataStatus != DataStatus.Invalid, readPreference: ReadPreference.PrimaryPreferred);
                            }
                            else if (!string.IsNullOrEmpty(serialNumberWeak.ShopCode))
                            {
                                consTemp = await consumeRepo.GetAsync(t => t.MallID == serialNumberWeak.MallID && t.ShopCode == serialNumberWeak.ShopCode && t.Amount == serialNumberWeak.Amount && t.TradeTime == serialNumberWeak.TradeTime && t.DeviceID == serialNumberWeak.DeviceID && t.DataStatus != DataStatus.Invalid, readPreference: ReadPreference.PrimaryPreferred);
                            }
                        }
                        if (consTemp == null && !string.IsNullOrEmpty(serialNumberWeak.TradeSerialNo) && !string.IsNullOrEmpty(cons.TradeSerialNo) && (serialNumberWeak.TradeSerialNo != cons.TradeSerialNo))
                        {

                            if (serialNumberWeak.ShopID != 0)
                            {
                                consTemp = await consumeRepo.GetAsync(t => t.MallID == serialNumberWeak.MallID && t.ShopID == serialNumberWeak.ShopID && t.Amount == serialNumberWeak.Amount && t.TradeTime == serialNumberWeak.TradeTime && t.TradeSerialNo == serialNumberWeak.TradeSerialNo && t.DataStatus != DataStatus.Invalid, readPreference: ReadPreference.PrimaryPreferred);
                            }
                            else if (!string.IsNullOrEmpty(serialNumberWeak.ShopCode))
                            {
                                consTemp = await consumeRepo.GetAsync(t => t.MallID == serialNumberWeak.MallID && t.ShopCode == serialNumberWeak.ShopCode && t.Amount == serialNumberWeak.Amount && t.TradeTime == serialNumberWeak.TradeTime && t.TradeSerialNo == serialNumberWeak.TradeSerialNo && t.DataStatus != DataStatus.Invalid, readPreference: ReadPreference.PrimaryPreferred);
                            }
                        }
                        cons = consTemp;
                    }
                }

                //增加同一用户在+-2分钟内判重检查
                if (cons == null && channel != null && userid != null)
                {
                    //ConsBonusOrigin consBonusOriginlocal = 0;
                    //switch (channel)
                    //{
                    //    case 1://平安付线上支付
                    //    case 5://口碑线上支付
                    //    case 7://新美大（美团）
                    //    case 8://支付宝云Mall
                    //    case 9://微信
                    //    case 10://积分商城
                    //    case 11://买单系统
                    //        consBonusOriginlocal = (channel == 1 ? ConsBonusOrigin.PaPay : channel == 5 ? ConsBonusOrigin.AliPay : channel == 7 ? ConsBonusOrigin.MeiTuan : channel == 8 ? ConsBonusOrigin.TMallCloudMall : channel == 9 ? ConsBonusOrigin.WeiXinMall : channel == 10 ? ConsBonusOrigin.BonusMall : channel == 11 ? ConsBonusOrigin.PayBill : 0);
                    //        break;
                    //    case 6://线下CRM
                    //    case 2://Pos渠道
                    //        consBonusOriginlocal = (channel == 2 ? ConsBonusOrigin.Pos : channel == 6 ? ConsBonusOrigin.CRM : 0);
                    //        break;
                    //    case 3://猫酷pos盒子渠道
                    //    case 4://CRM后台渠道
                    //        consBonusOriginlocal = consBonusOrigin.HasValue ? consBonusOrigin.Value : 0;
                    //        break;
                    //}
                    //2021-10-26 积分来源根据渠道转换
                    ConsBonusOrigin consBonusOriginlocal = GetConsBonusOriginByChannel(channel.Value);
                    if (serialNumberWeak.ShopID != 0)
                    {
                        cons = await consumeRepo.GetAsync(t => t.MallID == serialNumberWeak.MallID && t.ShopID == serialNumberWeak.ShopID && t.Amount == serialNumberWeak.Amount && t.TradeTime >= serialNumberWeak.TradeTime.AddMinutes(-2) && t.TradeTime <= serialNumberWeak.TradeTime.AddMinutes(+2) && t.ConsBonusOrigin != consBonusOriginlocal && t.UserID == userid && t.DataStatus != DataStatus.Invalid, readPreference: ReadPreference.PrimaryPreferred);
                    }
                    else if (!string.IsNullOrEmpty(serialNumberWeak.ShopCode))
                    {
                        cons = await consumeRepo.GetAsync(t => t.MallID == serialNumberWeak.MallID && t.ShopCode == serialNumberWeak.ShopCode && t.Amount == serialNumberWeak.Amount && t.TradeTime >= serialNumberWeak.TradeTime.AddMinutes(-2) && t.TradeTime <= serialNumberWeak.TradeTime.AddMinutes(+2) && t.ConsBonusOrigin != consBonusOriginlocal && t.UserID == userid && t.DataStatus != DataStatus.Invalid, readPreference: ReadPreference.PrimaryPreferred);
                    }

                    //录入方式是“POS”(开放平台传入)判重检查
                    if (cons == null && consBonusOriginlocal == ConsBonusOrigin.Pos && !string.IsNullOrWhiteSpace(appChannelID))
                    {
                        if (serialNumberWeak.ShopID != 0)
                        {
                            cons = await consumeRepo.GetAsync(t => t.MallID == serialNumberWeak.MallID && t.ShopID == serialNumberWeak.ShopID && t.Amount == serialNumberWeak.Amount && t.TradeTime >= serialNumberWeak.TradeTime.AddMinutes(-2) && t.TradeTime <= serialNumberWeak.TradeTime.AddMinutes(+2) && t.AppChannelID != appChannelID && t.UserID == userid && t.ConsBonusOrigin == ConsBonusOrigin.Pos && t.DataStatus != DataStatus.Invalid, readPreference: ReadPreference.PrimaryPreferred);
                        }
                        else if (!string.IsNullOrEmpty(serialNumberWeak.ShopCode))
                        {
                            cons = await consumeRepo.GetAsync(t => t.MallID == serialNumberWeak.MallID && t.ShopCode == serialNumberWeak.ShopCode && t.Amount == serialNumberWeak.Amount && t.TradeTime >= serialNumberWeak.TradeTime.AddMinutes(-2) && t.TradeTime <= serialNumberWeak.TradeTime.AddMinutes(+2) && t.AppChannelID != appChannelID && t.UserID == userid && t.ConsBonusOrigin == ConsBonusOrigin.Pos && t.DataStatus != DataStatus.Invalid, readPreference: ReadPreference.PrimaryPreferred);
                        }
                    }
                }
            }
            return cons;
        }
        /// <summary>
        /// 根据渠道转换积分来源
        /// </summary>
        /// <param name="channel"></param>
        /// <param name="consBonusOrigin"></param>
        /// <returns></returns>
        public static ConsBonusOrigin GetConsBonusOriginByChannel(int channel, ConsBonusOrigin? consBonusOrigin = null)
        {
            //积分来源有值直接用传入的积分来源值
            if (consBonusOrigin.HasValue && consBonusOrigin.Value > 0)
            {
                return consBonusOrigin.Value;
            }
            ConsBonusOrigin consBonusOriginlocal = 0;
            //根据渠道转换积分来源
            switch (channel)
            {
                case 1://平安付线上支付
                    consBonusOriginlocal = ConsBonusOrigin.PaPay;
                    break;
                case 5://口碑线上支付
                    consBonusOriginlocal = ConsBonusOrigin.AliPay;
                    break;
                case 7://新美大（美团）
                    consBonusOriginlocal = ConsBonusOrigin.MeiTuan;
                    break;
                case 8://支付宝云Mall
                    consBonusOriginlocal = ConsBonusOrigin.TMallCloudMall;
                    break;
                case 9://微信
                    consBonusOriginlocal = ConsBonusOrigin.WeiXinMall;
                    break;
                case 10://积分商城
                    consBonusOriginlocal = ConsBonusOrigin.BonusMall;
                    break;
                case 11://买单系统
                    consBonusOriginlocal = ConsBonusOrigin.PayBill;
                    break;
                case 6://线下CRM
                    consBonusOriginlocal = ConsBonusOrigin.CRM;
                    break;
                case 2://Pos渠道
                    consBonusOriginlocal = ConsBonusOrigin.Pos;
                    break;
                case 3://猫酷pos盒子渠道
                    consBonusOriginlocal = ConsBonusOrigin.PosBox;
                    break;
                case 4://CRM后台渠道
                    consBonusOriginlocal = consBonusOrigin.HasValue ? consBonusOrigin.Value : 0;
                    break;
            }

            return consBonusOriginlocal;
        }

        /// <summary>
        /// 通过强弱流水号查询消费积分
        /// </summary>
        /// <param name="serialNumberStrong"></param>
        /// <param name="serialNumberWeak"></param>
        /// <returns></returns>
        public static async Task<ConsBonusHistory> GetConsBonusByNumberStrongWeak(SerialNumberStrong serialNumberStrong, SerialNumberWeak serialNumberWeak)
        {
            ConsBonusHistory cons = null;
            //强参模式查询(商场+商户+交易单号)
            if (serialNumberStrong != null)
            {
                cons = await consBonusHistoryRepo.GetConsBonusToInterface(mallID: serialNumberStrong.MallID,
                    shopID: serialNumberStrong.ShopID,
                    shopCode: serialNumberStrong.ShopCode,
                    tradeNo: serialNumberStrong.TradeNo);
            }
            //弱参模式查询(商场+商户+消费金额+消费时间)
            else if (serialNumberWeak != null)
            {
                cons = await consBonusHistoryRepo.GetConsBonusToInterface(mallID: serialNumberWeak.MallID,
                    shopID: serialNumberWeak.ShopID,
                    shopCode: serialNumberWeak.ShopCode,
                    amount: serialNumberWeak.Amount,
                    tradeTime:serialNumberWeak.TradeTime);

                if (cons == null)
                {
                    return cons;
                }

                // 是否执行过其他条件查询
                bool isExeOtherConditions = false;
                ConsBonusHistory consTemp = null;
                //其他条件：设备ID判断查询
                if (!string.IsNullOrEmpty(serialNumberWeak.DeviceID) && !string.IsNullOrEmpty(cons.DeviceID) && (serialNumberWeak.DeviceID != cons.DeviceID))
                {
                    isExeOtherConditions = true;
                    consTemp = await consBonusHistoryRepo.GetConsBonusToInterface(mallID: serialNumberWeak.MallID,
                    shopID: serialNumberWeak.ShopID,
                    shopCode: serialNumberWeak.ShopCode,
                    amount: serialNumberWeak.Amount,
                    tradeTime: serialNumberWeak.TradeTime,
                    deviceID:serialNumberWeak.DeviceID);
                    if (consTemp != null)
                    {
                        return consTemp;
                    }
                }
                //其他条件：交易流水号判断查询
                if (consTemp == null && !string.IsNullOrEmpty(serialNumberWeak.TradeSerialNo) && !string.IsNullOrEmpty(cons.TradeSerialNo) && (serialNumberWeak.TradeSerialNo != cons.TradeSerialNo))
                {
                    isExeOtherConditions = true;
                    consTemp = await consBonusHistoryRepo.GetConsBonusToInterface(mallID: serialNumberWeak.MallID,
                    shopID: serialNumberWeak.ShopID,
                    shopCode: serialNumberWeak.ShopCode,
                    amount: serialNumberWeak.Amount,
                    tradeTime: serialNumberWeak.TradeTime,
                    tradeSerialNo: serialNumberWeak.TradeSerialNo);
                    if (consTemp != null)
                    {
                        return consTemp;
                    }
                }
                //执行过其他条件并且没有查询到数据时
                if (isExeOtherConditions && consTemp == null)
                {
                    cons = consTemp;
                }
            }
            return cons;
        }
    }
}
