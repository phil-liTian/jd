using Mc.CouponCenter.Enum;
using Mc.Gift.Entity;
using Mc.Gift.Repository;
using MongoDB.Driver;
using NLog;

namespace Mc.Gift.Service.API.Job
{
    public class ReturnStockJob
    {
        private Logger _log ;

        private MallGiftConfigRepo _mallGiftConfigRepo;

        private GiftOrderRepo _giftOrderRepo;

        private GiftOrderLogRepo _giftOrderLogRepo;

        private CommonService _commonService;

        public ReturnStockJob(MallGiftConfigRepo mallGiftConfigRepo, GiftOrderRepo giftOrderRepo, GiftOrderLogRepo giftOrderLogRepo,
            CommonService commonService)
        {
            this._log = Mallcoo.Extensions.NLogFactory.Instance;
            this._mallGiftConfigRepo = mallGiftConfigRepo;
            this._giftOrderRepo = giftOrderRepo;
            this._giftOrderLogRepo = giftOrderLogRepo;
            this._commonService = commonService;
        }
        /// <summary>
        /// 执行任务
        /// </summary>
        /// <param name="context"></param>
        public async Task Execute()
        {
            try
            {
                await DoReturnStock();
            }
            catch (Exception ex)
            {
                _log.Error(ex.Message);
            }
        }

        public async Task DoReturnStock()
        {
            // 查询需要退库存的商场
            var configList = await _mallGiftConfigRepo.GetListAsync(e => e.IsExpiredReturnStock == true);
            if (configList != null && configList.Count > 0)
            {
                var configMallIDs = configList.Select(f => f.MallID);
                if (configMallIDs == null || configMallIDs.Count() == 0)
                {
                    _log.Error("没有需要退库存的商场");
                    return;
                }
                var needReturnList = await _giftOrderRepo.GetListAsync(e => configMallIDs.Contains(e.MallID) && e.ReTryTimes < 24 && e.SendCouponStatus == Mc.Gift.Enum.SendCouponStatus.SentCoupon
                && e.CreateTime > DateTime.Now.Date.AddDays(-7) && e.GiftType == Mc.Gift.Enum.GiftType.CRMGift && e.CouponList.Any(f => f.ExpiredTime <= DateTime.Now), limit: 30);
                #region 获取待退库存数据
                var voucherGiftIDDic = new Dictionary<long, long>();
                foreach (var returnItem in needReturnList)
                {
                    var coupons = returnItem.CouponList;
                    if (coupons != null && coupons.Count > 0)
                    {
                        try
                        {
                            // 判断对应的券是否已过期(若过期,则可以退库存,否则不能退库存)
                            var couponDetail = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CouponByIDOrVCodeAsync(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.CouponByIDOrVCodeParam
                            {
                                CouponID = coupons.FirstOrDefault().CouponID,
                                MallID = returnItem.MallID
                            });

                            if (couponDetail.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                            {
                                var detail = couponDetail.Data;
                                if (detail.UseState == UseCouponState.Expire)
                                {
                                    // 最多退还次数(暂定24次)
                                    if (returnItem.ReTryTimes >= 24)
                                    {
                                        continue;
                                    }
                                    // 退库存(1、礼品库存，2、投放券库存，3、crm礼品库存，4、积分)
                                    var giftConfig = configList.FirstOrDefault(e => e.MallID == returnItem.MallID);
                                    var retBonus = giftConfig.IsReturnStockAndFee ? returnItem.RealFee : 0;

                                    var param = new ExchangeGiftCancelPara { CardNo = returnItem.CardID, Count = -1, ExchangeId = "", GiftCode = returnItem.GiftNo, Bonus = retBonus };
                                    var err = "";

                                    var operationDesc = "";
                                    var opStatus = Mc.Gift.Enum.GiftOrderLogStatus.ReturnStockSuccess;
                                    var cancelResult = ExchangeGiftCancel(returnItem.MallID, "ExchangeGiftCancel", new List<string> { Newtonsoft.Json.JsonConvert.SerializeObject(param) }, out err);
                                    if (cancelResult)
                                    {
                                        returnItem.SendCouponStatus = Mc.Gift.Enum.SendCouponStatus.ReturnedCoupon;
                                        operationDesc = "自动退库存成功";
                                        if (giftConfig.IsReturnStockAndFee)
                                        {
                                            operationDesc = "自动退库存,退积分成功";
                                            returnItem.ReduceFeeStatus = Mc.Gift.Enum.ReduceFeeStatus.Returned;

                                        }
                                        opStatus = Mc.Gift.Enum.GiftOrderLogStatus.ReturnStockSuccess;
                                    }
                                    else
                                    {
                                        opStatus = Mc.Gift.Enum.GiftOrderLogStatus.ReturnStockFail;
                                        operationDesc = "自动退库存失败" + err;
                                    }

                                    await _commonService.InsertLog(returnItem, opStatus, "", "自动退库存服务-" + operationDesc, "自动退库存服务-tsp");
                                    var updator = Builders<GiftOrder>.Update.Inc(e => e.ReTryTimes, 1)
                                        .Set(e => e.SendCouponStatus, returnItem.SendCouponStatus)
                                        .Set(e => e.ReduceFeeStatus, returnItem.ReduceFeeStatus)
                                        .Set(e => e.UpdateTime, DateTime.Now);

                                    await _giftOrderRepo.FindOneAndUpdateAsync(GiftOrderRepo.Filter.Where(e => e.ID == returnItem.ID && e.ReTryTimes < 24), updator);
                                }
                            }
                            else
                            {
                                _log.Error(string.Format("投放的券为查询到,MallID:{0},商场:{1},礼品:{2}({3}),券查询接口返回:{4},操作时间:{5}", returnItem.MallID, returnItem.MallName,
                                    returnItem.GiftName, returnItem.GiftID, couponDetail.Message, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")));
                            }
                        }
                        catch (Exception ex)
                        {
                            await _commonService.InsertLog(returnItem, Mc.Gift.Enum.GiftOrderLogStatus.ReturnStockFail, "", "自动退库存服务异常-" + ex.ToString(), "自动退库存服务-tsp");
                        }
                    }
                    #endregion
                }
            }
        }


        public bool ExchangeGiftCancel(long mallID, string method, List<string> param, out string err)
        {
            err = "";
            try
            {
                var ret = Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(mallID, method, param);
                if (ret.m == 1)
                {
                    return true;
                }
                err = ret._e;
            }
            catch (Exception ex)
            {
                err = ex.ToString();
            }
            return false;
        }

        public class ExchangeGiftCancelPara
        {
            /// <summary>
            /// crm会员Id
            /// </summary>
            public string CardNo { get; set; }

            /// <summary>
            /// 兑礼单编号
            /// </summary>
            public string ExchangeId { get; set; }

            /// <summary>
            /// 礼品编号
            /// </summary>
            public string GiftCode { get; set; }

            /// <summary>
            /// 退还数量
            /// </summary>
            public int Count { get; set; }

            /// <summary>
            /// 退还积分数
            /// </summary>
            public double Bonus { get; set; }

        }
    }
}
