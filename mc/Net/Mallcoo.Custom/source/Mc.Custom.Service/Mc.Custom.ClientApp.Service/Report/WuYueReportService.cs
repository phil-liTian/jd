using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.BIAPIClient.ContractModel.WuYue;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.Entity.XC;
using Mc.Custom.Extensions;
using MongoDB.Repository;
using Newtonsoft.Json;

namespace Mc.Custom.ClientApp.Service.Report
{
    /// <summary>
    /// 新城吾悦单商场报表服务
    /// </summary>
    public class WuYueReportService
    {
        Lazy<MLong_CustomRepostory<XCWYMonthConsume>> monthConsumeBill => new Lazy<MLong_CustomRepostory<XCWYMonthConsume>>(() => { return RepositoryContainer.Resolve<MLong_CustomRepostory<XCWYMonthConsume>>(); });

        #region 报表参数实体类 Param

        #endregion
        /// <summary>
        /// 月度账单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="month"></param>
        /// <param name="biConfigMallId">取BI配置的商场</param>
        /// <returns></returns>
        public async Task<int> BuildMonthlyBillReport(long mallId, DateTime month, long? biConfigMallId = null)
        {
            DateTime startDate = new DateTime(month.Year, month.Month, 1);
            DateTime endDate = startDate.AddMonths(1).AddDays(-1);
            if (!biConfigMallId.HasValue)
            {
                biConfigMallId = mallId;
            }
            var reportDic = new Dictionary<string, XCWYMonthConsume>();

            for (int i = 0; i < endDate.Day; i += 2)
            {
                DateTime _startDate = new DateTime(startDate.Year, startDate.Month, i + 1);
                DateTime _endDate = _startDate.AddDays(1);
                if (_endDate > endDate)
                {
                    _endDate = endDate;
                };

                var tasks = new List<Task>();
                var consumeInfoRes = BIService.BIAPI_New<MonthlyBillConsumeInfoResponseItemModel>(biConfigMallId.Value, "MonthlyBillConsumeInfo", _startDate, _endDate);
                tasks.Add(consumeInfoRes);
                var consumeShopRes = BIService.BIAPI_New<MonthlyBillConsumeShopResponseItemModel>(biConfigMallId.Value, "MonthlyBillConsumeShop", _startDate, _endDate);
                tasks.Add(consumeShopRes);
                var consumeParkingRes = BIService.BIAPI_New<MonthlyBillConsumeParkingResponseItemModel>(biConfigMallId.Value, "MonthlyBillConsumeParking", _startDate, _endDate);
                tasks.Add(consumeParkingRes);
                var noConsumeParkingRes = BIService.BIAPI_New<MonthlyBillNoConsumeParkingResponseItemModel>(biConfigMallId.Value, "MonthlyBillNoConsumeParking", _startDate, _endDate);
                tasks.Add(noConsumeParkingRes);
                await Task.WhenAll(tasks);

                if (consumeInfoRes.Result != null)
                {
                    foreach (var consumeInfo in consumeInfoRes.Result)
                    {
                        XCWYMonthConsume report;
                        if (reportDic.ContainsKey(consumeInfo._member_card_id_dim))
                        {
                            report = reportDic[consumeInfo._member_card_id_dim];
                            report.ConsumeLevel = ConvertMonthlyBillConsumeLevel(consumeInfo._tag_dim);
                            report.TotalAmount = (report.TotalAmount + consumeInfo.payment_amount_sum_25001).ToRound(2);
                            report.TotalBonus = (report.TotalBonus + consumeInfo.bonus_sum_25001).ToRound(2);
                            report.ShopCount += consumeInfo.shop_shopname_distinct_25001;
                        }
                        else
                        {
                            report = new XCWYMonthConsume()
                            {
                                MallID = mallId,
                                CardNo = consumeInfo._member_card_id_dim,
                                ConsumeLevel = ConvertMonthlyBillConsumeLevel(consumeInfo._tag_dim),
                                BillingTime = startDate,
                                TotalAmount = consumeInfo.payment_amount_sum_25001.ToRound(2),
                                TotalBonus = consumeInfo.bonus_sum_25001.ToRound(2),
                                CreateTime = DateTime.Now,
                            };
                            reportDic.Add(consumeInfo._member_card_id_dim, report);
                        }
                    }

                    foreach (var consumeShop in consumeShopRes.Result)
                    {
                        if (reportDic.ContainsKey(consumeShop._member_card_id_dim))
                        {
                            var report = reportDic[consumeShop._member_card_id_dim];
                            if (report.ShopList == null)
                            {
                                report.ShopList = new List<ConsumerShop>();
                            }
                            var shop = report.ShopList.Find(o => o.ShopName == consumeShop.shop_shopname_dim);
                            if (shop == null)
                            {
                                report.ShopList.Add(new ConsumerShop()
                                {
                                    Amount = consumeShop.payment_amount_sum_25001.ToRound(2),
                                    ShopName = consumeShop.shop_shopname_dim,
                                });
                            }
                            else
                            {
                                shop.Amount = (shop.Amount + consumeShop.payment_amount_sum_25001).ToRound(2);
                            }
                            report.ShopCount = report.ShopList.Count;
                        }
                        else
                        {
                            reportDic.Add(consumeShop._member_card_id_dim, new XCWYMonthConsume()
                            {
                                MallID = mallId,
                                CardNo = consumeShop._member_card_id_dim,
                                BillingTime = startDate,
                                CreateTime = DateTime.Now,
                                ShopList = new List<ConsumerShop>()
                                {
                                    new ConsumerShop()
                                    {
                                        Amount = consumeShop.payment_amount_sum_25001.ToRound(2),
                                        ShopName = consumeShop.shop_shopname_dim,
                                    }
                                },
                                ShopCount = 1,
                            });
                        }
                    }

                    foreach (var consumeParking in consumeParkingRes.Result)
                    {
                        if (reportDic.ContainsKey(consumeParking._member_card_id_dim))
                        {
                            var report = reportDic[consumeParking._member_card_id_dim];
                            report.ParkingPayCount += consumeParking.totalcount_18001;
                            report.ParkingPayAllowance = (report.ParkingPayAllowance + consumeParking.total_free_amount_sum_18009).ToRound(2);
                        }
                        else
                        {
                            reportDic.Add(consumeParking._member_card_id_dim, new XCWYMonthConsume()
                            {
                                MallID = mallId,
                                CardNo = consumeParking._member_card_id_dim,
                                BillingTime = startDate,
                                CreateTime = DateTime.Now,
                                ParkingPayCount = consumeParking.totalcount_18001,
                                ParkingPayAllowance = consumeParking.total_free_amount_sum_18009.ToRound(2),
                            });
                        }
                    }
                }

                if (noConsumeParkingRes.Result != null)
                {
                    foreach (var noConsumeParking in noConsumeParkingRes.Result)
                    {
                        if (reportDic.ContainsKey(noConsumeParking._member_card_id_dim))
                        {
                            var report = reportDic[noConsumeParking._member_card_id_dim];
                            report.ParkingPayCount += noConsumeParking.totalcount_18001;
                            report.ParkingPayAllowance = (report.ParkingPayAllowance + noConsumeParking.total_free_amount_sum_18009).ToRound(2);
                            continue;
                        }
                        else
                        {
                            var report = new XCWYMonthConsume()
                            {
                                MallID = mallId,
                                CardNo = noConsumeParking._member_card_id_dim,
                                ConsumeLevel = Enum.XC.ConsumeLevel.LevelTen,
                                BillingTime = startDate,
                                ParkingPayCount = noConsumeParking.totalcount_18001,
                                ParkingPayAllowance = noConsumeParking.total_free_amount_sum_18009.ToRound(2),
                                CreateTime = DateTime.Now,
                            };
                            reportDic.Add(noConsumeParking._member_card_id_dim, report);
                        }
                    }
                }
            }

            if (reportDic.Count > 0)
            {
                //先删除所有记录
                await monthConsumeBill.Value.DeleteManyAsync(o => o.ID >= 0);

                //分页插入
                int size = 100;
                for (int i = 0; i < reportDic.Count; i += size)
                {
                    await monthConsumeBill.Value.InsertBatchAsync(reportDic.Values.Skip(i).Take(size).ToList());
                    await Task.Delay(100);
                }
                return reportDic.Count;
            }
            return 0;
        }

        /// <summary>
        /// 月度账单-根据BI的Tag获取消费等级枚举
        /// </summary>
        /// <param name="biTag"></param>
        /// <returns></returns>
        public static Enum.XC.ConsumeLevel ConvertMonthlyBillConsumeLevel(string biTag)
        {
            switch (biTag)
            {
                case "会员消费0~0.01档":
                    return Enum.XC.ConsumeLevel.LevelOne;
                case "会员消费0.01~0.02档":
                    return Enum.XC.ConsumeLevel.LevelTwo;
                case "会员消费0.02~0.03档":
                    return Enum.XC.ConsumeLevel.LevelThree;
                case "会员消费0.03~0.04档":
                    return Enum.XC.ConsumeLevel.LevelFoue;
                case "会员消费0.04~0.05档":
                    return Enum.XC.ConsumeLevel.LevelFive;
                case "会员消费0.05~0.1档":
                    return Enum.XC.ConsumeLevel.LevelSix;
                case "会员消费0.11~0.2档":
                    return Enum.XC.ConsumeLevel.LevelSeven;
                case "会员消费0.21~0.3档":
                    return Enum.XC.ConsumeLevel.LevelEight;
                case "会员消费0.31~0.4档":
                    return Enum.XC.ConsumeLevel.LevelNine;
                case "会员消费0.41~1档":
                default:
                    return Enum.XC.ConsumeLevel.LevelTen;
            }
        }
    }
}
