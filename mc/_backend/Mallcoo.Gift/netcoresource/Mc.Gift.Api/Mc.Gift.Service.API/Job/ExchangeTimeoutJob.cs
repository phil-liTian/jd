using Mc.ClientUser.Service.ContractModel;
using Mc.Gift.ClientApp.Repository;
using Mc.Gift.Entity;
using Mc.Gift.Enum;
using Mc.Gift.Repository;
using MongoDB.Driver;
using Newtonsoft.Json;
using NLog;
using ConfigurationManager = Mallcoo.AspNetCore.ConfigurationManager;

namespace Mc.Gift.Service.API.Job
{
    public class ExchangeTimeoutJob 
    {
        private Logger _log;

        private GiftInfoRepo _giftInfoRepo;

        private GiftOrderRepo _giftOrderRepo;

        private AutoIncrementedRepo _autoIncrementedRepo;

        private CommonService _commonService;

        public ExchangeTimeoutJob(GiftInfoRepo giftInfoRepo, GiftOrderRepo giftOrderRepo, AutoIncrementedRepo autoIncrementedRepo, CommonService commonService)
        {
            this._log = Mallcoo.Extensions.NLogFactory.Instance;
            this._giftInfoRepo = giftInfoRepo;
            this._giftOrderRepo = giftOrderRepo;
            this._autoIncrementedRepo = autoIncrementedRepo;
            this._commonService = commonService;
        }
        #region 废弃
        /// <summary>
        /// 执行任务
        /// </summary>
        /// <param name="context"></param>
        //public async void ExecuteV2(IJobExecutionContext context)
        //{
        //    // 1.查询开通积分扣减超时退还积分功能的商场
        //    var mallids = ConfigurationManager.AppSettings["Need_Use_ExchangeTimeoutJob_Mallids"];
        //    if (mallids == null || string.IsNullOrEmpty(mallids.ToString()))
        //    {
        //        return;
        //    }

        //    var mallIDs = Array.ConvertAll(mallids.Split(','), e =>
        //    {
        //        return Convert.ToInt64(e);
        //    });
        //    var returnCount = ConfigurationManager.AppSettings["ExchangeTimeoutJob_ReturnCount"]??"20";

        //    var tryCount = 0;
        //    if(!int.TryParse(returnCount, out tryCount))
        //    {
        //        tryCount = 20;
        //    }
        //    // 2.查询需要退换积分的待处理任务
        //    try
        //    {
        //        var orderList = await giftOrderRepo.GetListAsync(GiftOrderRepo.Filter.Where(e => mallIDs.Contains(e.MallID) && e.ReTryTimes < tryCount 
        //                && e.ReduceFeeStatus == Mc.Gift.Enum.ReduceFeeStatus.Timeout && e.GiftType == GiftType.MallCooGift), 
        //                sort: GiftOrderRepo.Sort.Ascending(e => e.ReTryTimes), limit: 100);
        //        if (orderList != null && orderList.Any())
        //        {
        //            foreach (var order in orderList)
        //            {
        //                try
        //                {
        //                    #region 积分增减接口参数
        //                    var modifyBonusParam = new ModifyBonusParam
        //                    {
        //                        Amount = 0,
        //                        Bonus = -order.RealFee,
        //                        BonusAction = BonusAction.ExchangeGift,
        //                        MallID = order.MallID,
        //                        QueryMode = new QueryMode
        //                        {
        //                            CardNo = order.CardID,
        //                            DisplayCardNo = order.CardNo,
        //                            Mobile = order.Mobile
        //                        },
        //                        Reason = "礼品兑换",
        //                        TradeSerialNo = "gift-new-" + order.ID.ToString()
        //                    };
        //                    #endregion

        //                    #region 3.重新扣减积分(幂等性操作)
        //                    var decRet = Mc.MallCardHelper.MallCardOutSideHelper.ModifyUserBonus(modifyBonusParam);
        //                    #endregion

        //                    #region 4.返还积分(幂等性操作)
        //                    if (decRet.Code == 1)
        //                    {
        //                        await CommonService.InsertLog(order, GiftOrderLogStatus.ReduceSuccess, Newtonsoft.Json.JsonConvert.SerializeObject(decRet), "重新扣减积分接口调用成功","自动退积分服务");

        //                        modifyBonusParam.Bonus = order.RealFee;
        //                        modifyBonusParam.Reason = "礼品兑换失败,积分返还";
        //                        modifyBonusParam.TradeSerialNo = modifyBonusParam.TradeSerialNo + "-r";
        //                        var addRet = Mc.MallCardHelper.MallCardOutSideHelper.ModifyUserBonus(modifyBonusParam);
        //                        if (addRet.Code == 1)
        //                        {
        //                            await CommonService.InsertLog(order, GiftOrderLogStatus.ReturnFeeSuccess, Newtonsoft.Json.JsonConvert.SerializeObject(decRet), "积分返还成功", "自动退积分服务");
        //                            order.ReduceFeeStatus = ReduceFeeStatus.Returned;
        //                        }
        //                        else
        //                        {
        //                            await CommonService.InsertLog(order, GiftOrderLogStatus.ReturnFeeFail, Newtonsoft.Json.JsonConvert.SerializeObject(decRet), "积分返还失败", "自动退积分服务");
        //                        }
        //                    }
        //                    else
        //                    {
        //                        await CommonService.InsertLog(order, GiftOrderLogStatus.ReduceFail, Newtonsoft.Json.JsonConvert.SerializeObject(decRet), "重新扣减积分接口调用失败", "自动退积分服务");
        //                    }
        //                    var updator = Builders<GiftOrder>.Update.Set(e => e.UpdateTime, DateTime.Now)
        //                        .Inc(e => e.ReTryTimes, 1).Set(e => e.ReduceFeeStatus, order.ReduceFeeStatus);
        //                    await giftOrderRepo.FindOneAndUpdateAsync(GiftOrderRepo.Filter.Where(e => e.ID == order.ID 
        //                        && e.ReduceFeeStatus!= ReduceFeeStatus.Returned), updator);
        //                    #endregion
        //                }
        //                catch (Exception ex)
        //                {
        //                    var updator = Builders<GiftOrder>.Update.Set(e => e.UpdateTime, DateTime.Now)
        //                        .Inc(e => e.ReTryTimes, 1);
        //                    await giftOrderRepo.FindOneAndUpdateAsync(GiftOrderRepo.Filter.Where(e => e.ID == order.ID), updator);

        //                    log.Error($"礼品兑礼增减积分超时,退积分服务异常({order.ID})：{ex.ToString()}");
        //                    await CommonService.InsertLog(order, GiftOrderLogStatus.ReturnFeeFail, ex.ToString(), "积分返还出现异常", "自动退积分服务");
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception em)
        //    {
        //        log.Error($"礼品兑礼增减积分超时,退积分服务异常：{em.ToString()}");

        //    }
        //}

        #endregion

        public async Task Execute()
        {
            // 1.查询开通积分扣减超时退还积分功能的商场
            var mallids = ConfigurationManager.AppSettings["Need_Use_ExchangeTimeoutJob_Mallids"];
            if (mallids == null || string.IsNullOrEmpty(mallids.ToString()))
            {
                return;
            }

            var mallIDs = Array.ConvertAll(mallids.Split(','), e =>
            {
                return Convert.ToInt64(e);
            });
            var returnCount = ConfigurationManager.AppSettings["ExchangeTimeoutJob_ReturnCount"] ?? "20";

            var tryCount = 0;
            if (!int.TryParse(returnCount, out tryCount))
            {
                tryCount = 20;
            }
            // 2.查询需要退换积分的待处理任务
            try
            {
                var orderList = await _giftOrderRepo.GetListAsync(GiftOrderRepo.Filter.Where(e => mallIDs.Contains(e.MallID) && e.ReTryTimes < tryCount
                        && e.ReduceFeeStatus == Mc.Gift.Enum.ReduceFeeStatus.Timeout && e.GiftType == GiftType.MallCooGift && e.CreateTime > DateTime.Now.Date.AddDays(-10)),
                        sort: GiftOrderRepo.Sort.Ascending(e => e.ReTryTimes), limit: 100);
                if (orderList != null && orderList.Any())
                {
                    foreach (var order in orderList)
                    {
                        try
                        {
                            if (order.RealFee > 0)
                            {
                                var gift = await _giftInfoRepo.GetAsync(e => e.MallID == order.MallID && e.ID == order.GiftID);
                                var other = "";
                                if (gift != null && (!string.IsNullOrEmpty(gift.Remark) || !string.IsNullOrEmpty(gift.ItemNo)))
                                {
                                    other = JsonConvert.SerializeObject(new
                                    {
                                        Name = gift.Name,
                                        PromotionID = gift.Remark,
                                        Worth = gift.MarketPrice.HasValue ? gift.MarketPrice.Value : 0,
                                        IncrementedNo = string.Format("{0:0000}", _autoIncrementedRepo.GetIncrementedNo(order.MallID)),
                                        ItemNo = gift.ItemNo,
                                        Count = order.RealCount//数量
                                    });
                                }
                                #region 积分增减接口参数
                                var modifyBonusParam = new Mc.ClientUser.Service.ContractModel.BonusPostRequest
                                {
                                    Bonus = -order.RealFee,
                                    BonusAction = Mc.ClientUser.Enum.BonusAction.Gift_Redu,
                                    BonusTime = DateTime.Now,
                                    CreatorID = order.UID,
                                    Creator = order.UserName,
                                    MallID = order.MallID,
                                    Reason = order.GiftName,
                                    UserID = order.UID,
                                    Cost = 0,
                                    Pwd = "",
                                    RefID = "gift-new-" + order.ID.ToString(),
                                    Other = other
                                };
                                #endregion

                                #region 3.重新扣减积分(幂等性操作)
                                var decRet = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(modifyBonusParam);
                                #endregion

                                #region 4.返还积分(幂等性操作)
                                if (decRet.Code == 1 || decRet.Code == 3) // 3重复操作
                                {
                                    await _commonService.InsertLog(order, GiftOrderLogStatus.ReduceSuccess, Newtonsoft.Json.JsonConvert.SerializeObject(decRet), "重新扣减积分接口调用成功", "自动退积分服务-tsp");
                                    //modifyBonusParam.Bonus = order.RealFee;
                                    //modifyBonusParam.BonusAction = Mc.ClientUser.Enum.BonusAction.GiftReturn;
                                    //modifyBonusParam.RefID = modifyBonusParam.RefID + "-r";

                                    //var addRet = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(modifyBonusParam);
                                    var addRet = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusRevokeAsync(new ModifyVipBonusRevokeRequest()
                                    {
                                        AppChannelID = "",
                                        AppChannelName = "",
                                        BusinessSourceID = 2,
                                        MallID = order.MallID,
                                        UserID = order.UID,
                                        RefID = "gift-new-" + order.ID.ToString(),
                                        BonusAction = Mc.ClientUser.Enum.BonusAction.Gift_Redu,
                                        RollBackRefID = "gift-new-" + order.ID.ToString() + "-r",
                                        Bonus = order.RealFee,
                                        Reason = order.GiftName,
                                        Other = other
                                    });
                                    if (addRet.Code == 1)
                                    {
                                        await _commonService.InsertLog(order, GiftOrderLogStatus.ReturnFeeSuccess, Newtonsoft.Json.JsonConvert.SerializeObject(addRet), "积分返还成功", "自动退积分服务-tsp");
                                        order.ReduceFeeStatus = ReduceFeeStatus.Returned;
                                    }
                                    else if (addRet.Code == 3)
                                    {
                                        await _commonService.InsertLog(order, GiftOrderLogStatus.ReturnFeeSuccess, Newtonsoft.Json.JsonConvert.SerializeObject(addRet), "积分已返还,无需重复返还", "自动退积分服务-tsp");
                                        order.ReduceFeeStatus = ReduceFeeStatus.Returned;
                                    }
                                    else
                                    {
                                        await _commonService.InsertLog(order, GiftOrderLogStatus.ReturnFeeFail, Newtonsoft.Json.JsonConvert.SerializeObject(addRet), "积分返还失败", "自动退积分服务-tsp");
                                    }
                                }
                                else
                                {
                                    await _commonService.InsertLog(order, GiftOrderLogStatus.ReduceFail, Newtonsoft.Json.JsonConvert.SerializeObject(decRet), "重新扣减积分接口调用失败", "自动退积分服务-tsp");
                                }
                                #endregion
                            }

                            var updator = Builders<GiftOrder>.Update.Set(e => e.UpdateTime, DateTime.Now)
                                .Inc(e => e.ReTryTimes, 1).Set(e => e.ReduceFeeStatus, order.ReduceFeeStatus);
                            await _giftOrderRepo.FindOneAndUpdateAsync(GiftOrderRepo.Filter.Where(e => e.ID == order.ID
                                && e.ReduceFeeStatus != ReduceFeeStatus.Returned), updator);
                        }
                        catch (Exception ex)
                        {
                            var updator = Builders<GiftOrder>.Update.Set(e => e.UpdateTime, DateTime.Now)
                                .Inc(e => e.ReTryTimes, 1);
                            await _giftOrderRepo.FindOneAndUpdateAsync(GiftOrderRepo.Filter.Where(e => e.ID == order.ID), updator);

                            _log.Error($"礼品兑礼增减积分超时,退积分服务异常({order.ID})：{ex.ToString()}");
                            await _commonService.InsertLog(order, GiftOrderLogStatus.ReturnFeeFail, ex.ToString(), "积分返还出现异常", "自动退积分服务-tsp");
                        }
                    }
                }
            }
            catch (Exception em)
            {
                _log.Error($"礼品兑礼增减积分超时,退积分服务异常：{em.ToString()}");

            }
        }
    }
}
