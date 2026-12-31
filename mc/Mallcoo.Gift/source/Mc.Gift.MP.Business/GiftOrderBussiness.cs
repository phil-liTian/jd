using Mc.Gift.Entity;
using Mc.Gift.MP.Repository;
using MongoDB.Bson.Serialization;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using Mc.Gift.Enum;
using MongoDB.Driver;

namespace Mc.Gift.MP.Business
{
    public class GiftOrderBussiness
    {
        private static GiftOrderRepo GiftOrderRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GiftOrderRepo>();
            }
        }

        private static GiftInfoRepo giftInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GiftInfoRepo>();
            }
        }

        private static ExchangeStatisticsRepo exchangeStatisticsRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ExchangeStatisticsRepo>();
            }
        }

        private static ExpressCompanyRepo expressCompanyRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ExpressCompanyRepo>();
            }
        }


        private static GiftOrderLogRepo giftOrderLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GiftOrderLogRepo>();
            }
        }

        public static async Task<List<ExpressCompany>> GetExpressCompanys(string name)
        {
            return await expressCompanyRepo.GetListAsync(e=>e.CompanyName.Contains(name));
        }


        /// <summary>
        /// 查询订单
        /// </summary>
        /// <param name="oid"></param>
        /// <returns></returns>
        public static async Task<GiftOrder> GetGiftOrder(long oid)
        {
            return await GiftOrderRepo.GetAsync(oid,readPreference:ReadPreference.Primary);
        }


        /// <summary>
        /// 获取礼品兑换记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Tuple<long, List<GiftOrder>>> GetGiftOrderList(long mallID, long? GID, DateTime? startTime, DateTime? endTime, string keyWord, 
            OrderStatus? status, SendCouponStatus? sendCouponStatus, ReduceFeeStatus? reduceFeeStatus, GiftType? giftType, string sortBy, string sortDirection,
            int pageIndex = 1, int pageSize = 10, CouponType couponType = CouponType.MallCooCoupon, GiftPayType? payType = null,long? GiftCategoryID=null,bool? IsMPGift=null)
        {
            return await GiftOrderRepo.GetList(mallID, GID, startTime, endTime, keyWord, status,sendCouponStatus, 
                reduceFeeStatus, giftType, sortBy, sortDirection, pageIndex, pageSize,couponType,payType, GiftCategoryID: GiftCategoryID, IsMPGift);
        }
        /// <summary>
        /// 获取礼品兑换记录不分页
        /// </summary>
        /// <returns></returns>
        public static async Task<Tuple<long, List<GiftOrder>>> GetGiftOrderListNoPage(long mallID, long? GID, DateTime? startTime, DateTime? endTime, string keyWord,
            OrderStatus? status, SendCouponStatus? sendCouponStatus, ReduceFeeStatus? reduceFeeStatus, GiftType? giftType,
             CouponType couponType = CouponType.MallCooCoupon, GiftPayType? payType = null, long? GiftCategoryID = null, bool? IsMPGift = null) {
            return await GiftOrderRepo.GetListNoPage(mallID, GID, startTime, endTime, keyWord, status, sendCouponStatus,
                   reduceFeeStatus, giftType, couponType, payType, GiftCategoryID: GiftCategoryID, IsMPGift);
        }
        public static async Task<GiftOrder> UpdateOrderStatus(GiftOrder order)
        {
            var filter = GiftOrderRepo.Filter.Where(e => e.ID == order.ID);
            var updator = Builders<GiftOrder>.Update.Set(e=>e.UpdateTime,DateTime.Now).Set(e=>e.Status,order.Status)
                .Set(e => e.ReduceFeeStatus, order.ReduceFeeStatus).Set(e => e.SendCouponStatus, order.SendCouponStatus).Set(e => e.CouponList, order.CouponList);
            return await GiftOrderRepo.FindOneAndUpdateAsync(filter,updator);
        }

        public static Mc.Park.OrderExportService.Thrift.OrderExportTask Export(long mallID, long? GID, DateTime? startTime, DateTime? endTime, string keyWord, OrderStatus? status, SendCouponStatus? sendCouponStatus, ReduceFeeStatus? reduceFeeStatus, GiftType? giftType, long uid, string uname, bool isAdvanced = false,long? GiftCategoryID=null,bool? IsMPGift =null)
        {
            var filter = GiftOrderRepo.ExportUtil(mallID, GID, startTime, endTime, keyWord, status, sendCouponStatus, reduceFeeStatus, giftType, GiftCategoryID, IsMPGift);
            var task = new Mc.Park.OrderExportService.Thrift.OrderExportTask()
            {
                MallID = mallID,
                UserID = uid,
                ConnectionString = GiftOrderRepo.connString,
                DatabaseName = GiftOrderRepo.dbName,
                CollectionName = nameof(GiftOrder),
                Filter = filter.Item1,
                Author = uname,
                Sorter = filter.Item2,
                Fields = new List<string>
                {
                    "OrderNo","GiftName","GiftID",
                    "GiftType","GiftCategoryName","GiftNo","UserName","Mobile","CardNo","RealCount" ,"CreateTime","GiftPayType","RealFee","PayMoney",
                    "PayStatus",
                    "ReduceFeeStatus","SendCouponStatus","Status","IsMPGift"
                },
                DisplayFieldNames = new List<string>
                {
                    "订单号","礼品名称","礼品编号",
                    "礼品类型","礼品分类","第三方礼品编码","姓名(昵称)","手机号","会员卡号","兑换数量","兑换时间" ,"支付方式","支付积分","应支付金额",
                    "支付状态","扣积分状态","发券状态","兑换状态","客服台礼品"
                },
                SkipExp = "{{$lt:{0}}}",
                Limit = 20000,
                BusinessName = "GiftOrderExport",
            };



            task.Extensions = new List<Park.OrderExportService.Thrift.Extension>();
            // 扩展项添加
            task.Extensions.Add(new Mc.Park.OrderExportService.Thrift.Extension()
            {
                Field = "GiftType",
                FieldDict = (new JavaScriptSerializer()).Serialize(new Dictionary<string, string>()
                {
                    {"1",  "Mallcoo CRM礼品"},
                    {"2",  "第三方CRM礼品"},
                    {"3",  "同步库存礼品"},
                })
            });
            task.Extensions.Add(new Mc.Park.OrderExportService.Thrift.Extension()
            {
                Field = "GiftPayType",
                FieldDict = (new JavaScriptSerializer()).Serialize(new Dictionary<string, string>()
                {
                    {"0",  "全积分支付"},
                    {"1",  "混合支付"},
                })
            });

            task.Extensions.Add(new Mc.Park.OrderExportService.Thrift.Extension()
            {
                Field = "PayStatus",
                FieldDict = (new JavaScriptSerializer()).Serialize(new Dictionary<string, string>()
                {
                    {"0",  "--"},
                    {"1",  "未支付"},
                    {"2",  "已支付"},
                    {"3",  "已退款"},
                    {"-2",  "支付超时"},
                })
            });

            // 扩展项添加
            task.Extensions.Add(new Mc.Park.OrderExportService.Thrift.Extension()
            {
                Field = "Status",
                FieldDict = (new JavaScriptSerializer()).Serialize(new Dictionary<string, string>()
                {
                    {"-2",  "待支付"},
                    {"1",  "订单成功"},
                    {"-1",  "已关闭"},
                    {"2",  "支付中"},
                    {"3",  "已支付"},
                    {"-3",  "已取消"},
                })
            });

            task.Extensions.Add(new Mc.Park.OrderExportService.Thrift.Extension()
            {
                Field = "SendCouponStatus",
                FieldDict = (new JavaScriptSerializer()).Serialize(new Dictionary<string, string>()
                {
                    {"0",  "未发券"},
                    {"1",  "已发券"},
                    {"2",  "发券超时"},
                    {"3","已退库存" }
                })
            });

            task.Extensions.Add(new Mc.Park.OrderExportService.Thrift.Extension()
            {
                Field = "ReduceFeeStatus",
                FieldDict = (new JavaScriptSerializer()).Serialize(new Dictionary<string, string>()
                {
                    {"0",  "未扣减"},
                    {"1",  "已扣减"},
                    {"2",  "扣减超时"},
                    {"3",  "已退还"},
                    {"4",  "扣减失败"},
                })
            });

            task.Extensions.Add(new Mc.Park.OrderExportService.Thrift.Extension()
            {
                Field = "IsMPGift",
                FieldDict = (new JavaScriptSerializer()).Serialize(new Dictionary<string, string>()
                {
                    {"",  ""},
                    {"true",  "是"},
                    {"false",  "否"}
                })
            });

            // 是否需要导出收货地址
            if (isAdvanced)
            {
                task.Fields = new List<string>
                {
                    "OrderNo","GiftName","GiftID",
                    "GiftType","GiftCategoryName","GiftNo", "UserName","Mobile","CardNo","RealCount" ,"CreateTime","GiftPayType","RealFee","PayMoney",
                    "PayStatus",
                    "ReduceFeeStatus","SendCouponStatus","Status","ExpressType","ShipStatus","ShippingName","ShippingMobile","ProvincialAreas","ShippingAddress","ExpressCompany","TrackingNumber"
                };
                task.DisplayFieldNames = new List<string>
                {
                    "订单号","礼品名称","礼品编号",
                    "礼品类型","礼品分类","第三方礼品编码","姓名(昵称)","手机号","会员卡号","兑换数量","兑换时间" ,"支付方式","支付积分","应支付金额",
                    "支付状态","扣积分状态","发券状态","兑换状态","物流方式","发货状态","收货人","收货人手机号","收货省市区","收货地址","快递公司","快递单号"
                };

                task.Extensions.Add(new Mc.Park.OrderExportService.Thrift.Extension()
                {
                    Field = "ExpressType",
                    FieldDict = (new JavaScriptSerializer()).Serialize(new Dictionary<string, string>()
                    {
                        {"0",  "自提"},
                        {"1",  "快递"},
                    })
                });

                task.Extensions.Add(new Mc.Park.OrderExportService.Thrift.Extension()
                {
                    Field = "ShipStatus",
                    FieldDict = (new JavaScriptSerializer()).Serialize(new Dictionary<string, string>()
                    {
                        {"0",  "--"},
                        {"1",  "未发货"},
                        {"2",  "已发货"},
                    })
                });
            }

            return task;
        }


        /// <summary>
        /// 还原库存及限购信息
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public static async Task UpdateStockAndStatics(GiftOrder order)
        {
            await giftInfoRepo.UpdateCouponCount(order.GiftID, -order.RealCount);
            if (!string.IsNullOrEmpty(order.StaticsID))
            {
                // 还原限购信息
                await exchangeStatisticsRepo.UpdateExchangedCountByID(order.StaticsID, -order.RealCount);
            }
        }

        /// <summary>
        /// 更新 快递信息
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public static async Task<bool> UpdateExpressInfo(GiftOrder order)
        {
            var filter = GiftOrderRepo.Filter.Where(e => e.ID == order.ID);
            var updator = Builders<GiftOrder>.Update.Set(e => e.ShipStatus, order.ShipStatus)
                .Set(e => e.ExpressCompany, order.ExpressCompany).Set(e => e.TrackingNumber, order.TrackingNumber).Set(e => e.ExpressCode, order.ExpressCode)
                .Set(e => e.ExpressTime, order.ExpressTime);
            return await GiftOrderRepo.FindOneAndUpdateAsync(filter, updator) != null;
        }

        public static async Task AddGiftOrderLog(GiftOrderLog orderLog)
        {
            await giftOrderLogRepo.InsertAsync(orderLog);
        }
        /// <summary>
        /// 获取数据
        /// </summary>
        /// <returns></returns>
        public static async Task<long> GetExportCount(long mallID, long? GID, DateTime? startTime, DateTime? endTime, string keyWord, OrderStatus? status, SendCouponStatus? sendCouponStatus, ReduceFeeStatus? reduceFeeStatus, GiftType? giftType, long uid, string uname, bool isAdvanced = false, long? GiftCategoryID = null, bool? IsMPGift = null) 
        {
            #region 拼接查询条件
            var filter = GiftOrderRepo.Filter.Where(c => c.MallID == mallID);
            if (GID.HasValue && GID.Value > 0)
            {
                filter = GiftOrderRepo.Filter.And(filter, GiftOrderRepo.Filter.Where(c => c.GiftID == GID.Value));
            }
            if (!string.IsNullOrEmpty(keyWord))
            {
                filter = GiftOrderRepo.Filter.And(filter, GiftOrderRepo.Filter.Where(c => c.OrderNo.Contains(keyWord) || c.CardNo.Contains(keyWord) || c.Mobile.Contains(keyWord) || c.GiftName.Contains(keyWord) || c.UserName.Contains(keyWord)));
            }
            if (status.HasValue)
            {
                filter = GiftOrderRepo.Filter.And(filter, GiftOrderRepo.Filter.Where(c => c.Status == status.Value));
            }
            if (startTime.HasValue)
            {
                filter = GiftOrderRepo.Filter.And(filter, GiftOrderRepo.Filter.Where(c => c.CreateTime >= startTime.Value));
            }
            if (endTime.HasValue)
            {
                filter = GiftOrderRepo.Filter.And(filter, GiftOrderRepo.Filter.Where(c => c.CreateTime <= endTime.Value.Date.AddDays(1)));
            }
            if (giftType.HasValue)
            {
                filter = GiftOrderRepo.Filter.And(filter, GiftOrderRepo.Filter.Where(e => e.GiftType == giftType));
            }
            if (sendCouponStatus.HasValue)
            {
                filter = GiftOrderRepo.Filter.And(filter, GiftOrderRepo.Filter.Where(e => e.SendCouponStatus == sendCouponStatus));
            }
            if (reduceFeeStatus.HasValue)
            {
                filter = GiftOrderRepo.Filter.And(filter, GiftOrderRepo.Filter.Where(e => e.ReduceFeeStatus == reduceFeeStatus));
            }
            if (GiftCategoryID.HasValue && GiftCategoryID > 0)
            {
                filter = GiftOrderRepo.Filter.And(filter, GiftOrderRepo.Filter.Where(e => e.GiftCategoryID == GiftCategoryID));
            }
            if (IsMPGift.HasValue)
            {
                filter = GiftOrderRepo.Filter.And(filter, GiftOrderRepo.Filter.Where(e => e.IsMPGift == IsMPGift));
            }
            return await GiftOrderRepo.CountAsync(filter);
            #endregion
        }
        public static async Task<GiftOrder> UpdateDiscountCoreDeductStatus(GiftOrder order)
        {
            var filter = GiftOrderRepo.Filter.Where(e => e.ID == order.ID && e.Status != OrderStatus.Success);
            var updator = Builders<GiftOrder>.Update.Set(e => e.UpdateTime, DateTime.Now).Set(e => e.DiscountCoreDeductStatus, order.DiscountCoreDeductStatus)
                .Set(e => e.DiscountCoreDeduct, order.DiscountCoreDeduct);
            return await GiftOrderRepo.FindOneAndUpdateAsync(filter, updator);
        }

        /// <summary>
        /// 获取限制库存
        /// </summary>
        /// <returns></returns>
        public static async Task<int> GetLimitStockCount(long id, LimitStockType limitStockType)
        {
            if (limitStockType == LimitStockType.None)
            {
                return 0;
            }
            var time = GenerateDateTime(limitStockType);
            var count = await GiftOrderRepo.GetLimitCount(id, time);
            return (int)count;
        }


        /// <summary>
        /// 生成高级限购日期区间
        /// </summary>
        /// <param name="giftInfo"></param>
        /// <returns></returns>
        public static Tuple<DateTime?, DateTime?> GenerateDateTime(LimitStockType limitStockType)
        {
            DateTime? startTime = null;// 00:00:00
            DateTime? endTime = null;// 23:59:59
            startTime = DateTime.Now.Date;// 00:00:00
            endTime = startTime.Value.AddDays(1);// 23:59:59
            if (limitStockType == LimitStockType.Weekly)
            {
                int weekNow = getWeekNow(startTime.Value.DayOfWeek);//从周日始至周六止[0-6]) 
                endTime = startTime.Value.AddDays(8 - weekNow);
                startTime = endTime.Value.AddDays(-7);
            }
            else if (limitStockType == LimitStockType.Monthly)
            {
                startTime = startTime.Value.AddDays(1 - startTime.Value.Day);
                endTime = startTime.Value.AddMonths(1);
            }
            // 已领取数量
            return new Tuple<DateTime?, DateTime?>(startTime, endTime);
        }

        public static int getWeekNow(DayOfWeek DayOfWeek)
        {
            switch (DayOfWeek)
            {
                case DayOfWeek.Sunday:
                    return 7;
                case DayOfWeek.Monday:
                    return 1;
                case DayOfWeek.Tuesday:
                    return 2;
                case DayOfWeek.Wednesday:
                    return 3;
                case DayOfWeek.Thursday:
                    return 4;
                case DayOfWeek.Friday:
                    return 5;
                case DayOfWeek.Saturday:
                    return 6;
                default:
                    return 0;
            }

        }
        /// <summary>
        /// 更新券的使用状态
        /// </summary>
        /// <returns></returns>
        public static async Task<GiftOrder> updateUse(long id,bool IsUse,string UseMessage) 
        {
            var filter = GiftOrderRepo.Filter.Where(e => e.ID == id);
            var updator = Builders<GiftOrder>.Update.Set(e => e.IsUse, IsUse).Set(e => e.UseMessage, UseMessage)
                .Set(e => e.UseTime, DateTime.Now);
            return await GiftOrderRepo.FindOneAndUpdateAsync(filter, updator);
        }
        /// <summary>
        /// 变更备注
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public static async Task<GiftOrder> UpdateRemarks(long id, string remarks)
        {
            var filter = GiftOrderRepo.Filter.Where(e => e.ID == id);
            var updator = Builders<GiftOrder>.Update.Set(e => e.Remarks, remarks).Set(e => e.UpdateTime,DateTime.Now);
            return await GiftOrderRepo.FindOneAndUpdateAsync(filter, updator);
        }
    }
}
