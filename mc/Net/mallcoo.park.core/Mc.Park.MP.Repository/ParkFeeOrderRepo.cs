using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.Park.BaseRepository.Mongo;
using MongoDB.Driver;
using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using Mc.Park.Enum;
using System.Linq.Expressions;
using Newtonsoft.Json;

namespace Mc.Park.MP.Repository
{
    public class ParkFeeOrderRepo : ParkBaseRepositoryHidden_Mongo<Mc.Park.Entity.ParkFeeOrder, long>
    {
        private static OrderExportTaskRepo orderExportTaskRepo = RepositoryContainer.Resolve<OrderExportTaskRepo>();
        private static ParkDiscountSettingRepo parkDiscountSettingRepo = RepositoryContainer.Resolve<ParkDiscountSettingRepo>();

        /// <summary>
        /// 表名称
        /// </summary>
        public string CollectionName
        {
            get
            {
                return nameof(Mc.Park.Entity.ParkFeeOrder);
            }
        }
        #region

        public async Task<List<Entity.ParkFeeOrder>> GetList_Temp(long MallID = 0, DateTime? startTime = null, DateTime? endTime = null, int? ParkOrderStatus = null)
        {
            try
            {
                var projection = Projection.Exclude(x => x.Memo).Exclude(x => x.Extensions).Exclude(x => x.DeductionDetails);
                var filter = GetFilter_Temp(MallID, startTime, endTime, ParkOrderStatus);
                var list = await GetListAsync(filter: filter, projection: projection);
                return list;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public FilterDefinition<Mc.Park.Entity.ParkFeeOrder> GetFilter_Temp(long MallID = 0, DateTime? startTime = null, DateTime? endTime = null, int? ParkOrderStatus = null)
        {
            List<FilterDefinition<Entity.ParkFeeOrder>> filterList = new List<FilterDefinition<Mc.Park.Entity.ParkFeeOrder>>();

            filterList.Add(Filter.Where(x => x.ParkingFee > 0 && x.OrderPrice > 0));

            if (MallID > 0)
            {
                filterList.Add(Filter.Where(x => x.MallID == MallID));
            }

            if (startTime.HasValue)
            {
                filterList.Add(Filter.Where(x => x.CreateTime >= startTime.Value));
            }
            else
            {
                filterList.Add(Filter.Where(x => x.CreateTime >= DateTime.Now.Date));
            }
            if (endTime.HasValue)
            {
                filterList.Add(Filter.Where(x => x.CreateTime <= endTime.Value.AddDays(1)));
            }
            else
            {
                filterList.Add(Filter.Where(x => x.CreateTime <= DateTime.Now.Date.AddDays(1)));
            }

            if (ParkOrderStatus.HasValue)
            {
                filterList.Add(Filter.Where(x => x.ParkOrderStatus == (Enum.ParkOrderStatus)ParkOrderStatus.Value));
            }

            var filter = Filter.And(filterList);
            return filter;
        }

        #endregion

        /// <summary>
        /// 车场缴费记录
        /// </summary>
        /// <param name="mallIds"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="plateNo"></param>
        /// <param name="barcode"></param>
        /// <param name="OrderTradeNo"></param>
        /// <param name="PaymentPlatformTradeNo"></param>
        /// <param name="FeeID"></param>
        /// <param name="PayChannel"></param>
        /// <param name="PayType"></param>
        /// <param name="OrderStatus"></param>
        /// <param name="ParkDiscountStatus"></param>
        /// <param name="ParkRefundStatus"></param>
        /// <param name="ParkOrderStatus"></param>
        /// <param name="rights"></param>
        /// <param name="orderRecords"></param>
        /// <param name="userId"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="phoneNo"></param>
        /// <returns></returns>
        public async Task<List<Entity.ParkFeeOrder>> GetList_Extend(List<long> mallIds = null, DateTime? startTime = null, DateTime? endTime = null, string plateNo = "", string barcode = "", string OrderTradeNo = ""
            , string PaymentPlatformTradeNo = "", string FeeID = "", int? PayChannel = null, int? PayType = null, int? OrderStatus = null, int? ParkDiscountStatus = null
            , int? ParkRefundStatus = null, int? ParkOrderStatus = null, string rights = "", string orderRecords = "", long userId = -1, int pageIndex = 1, int pageSize = 10, string phoneNo = "")
        {
            try
            {
                var projection = Projection.Exclude(x => x.Memo).Exclude(x => x.Extensions).Exclude(x => x.DeductionDetails);
                var filter = GetFilter_Extend(mallIds, startTime, endTime, plateNo, barcode, OrderTradeNo, PaymentPlatformTradeNo, FeeID, PayChannel, PayType, OrderStatus, ParkDiscountStatus
                    , ParkRefundStatus, ParkOrderStatus, rights, orderRecords, phoneNo, userId);
                var list = pageIndex == 0 ? await GetListAsync(filter: filter, projection: projection) :
                    await GetListAsync(filter: filter, projection: projection, sort: Sort.Descending(x => x.CreateTime), limit: pageSize, skip: (pageIndex - 1) * pageSize);
                return list;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// 缴费记录数量
        /// </summary>
        /// <param name="mallIds"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="plateNo"></param>
        /// <param name="barcode"></param>
        /// <param name="OrderTradeNo"></param>
        /// <param name="PaymentPlatformTradeNo"></param>
        /// <param name="FeeID"></param>
        /// <param name="PayChannel"></param>
        /// <param name="PayType"></param>
        /// <param name="OrderStatus"></param>
        /// <param name="ParkDiscountStatus"></param>
        /// <param name="ParkRefundStatus"></param>
        /// <param name="ParkOrderStatus"></param>
        /// <param name="rights"></param>
        /// <param name="orderRecords"></param>
        /// <param name="userId"></param>
        /// <param name="phoneNo"></param>
        /// <returns></returns>
        public async Task<long> GetCount_Extend(List<long> mallIds = null, DateTime? startTime = null, DateTime? endTime = null, string plateNo = "", string barcode = "", string OrderTradeNo = ""
            , string PaymentPlatformTradeNo = "", string FeeID = "", int? PayChannel = null, int? PayType = null, int? OrderStatus = null, int? ParkDiscountStatus = null
            , int? ParkRefundStatus = null, int? ParkOrderStatus = null, string rights = "", string orderRecords = "", long userId = -1, string phoneNo = "")
        {
            var filter = GetFilter_Extend(mallIds, startTime, endTime, plateNo, barcode, OrderTradeNo, PaymentPlatformTradeNo, FeeID, PayChannel, PayType, OrderStatus, ParkDiscountStatus
                , ParkRefundStatus, ParkOrderStatus, rights, orderRecords, phoneNo, userId);
            long count = await CountAsync(filter);
            return count;
        }

        /// <summary>
        /// 导出缴费记录
        /// </summary>
        /// <param name="mallIds"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="plateNo"></param>
        /// <param name="barcode"></param>
        /// <param name="OrderTradeNo"></param>
        /// <param name="PaymentPlatformTradeNo"></param>
        /// <param name="FeeID"></param>
        /// <param name="PayChannel"></param>
        /// <param name="PayType"></param>
        /// <param name="OrderStatus"></param>
        /// <param name="ParkDiscountStatus"></param>
        /// <param name="ParkRefundStatus"></param>
        /// <param name="ParkOrderStatus"></param>
        /// <param name="rights"></param>
        /// <param name="orderRecords"></param>
        /// <param name="userId"></param>
        /// <param name="userName"></param>
        /// <param name="isUseMallIdFilter"></param>
        /// <param name="phoneNo"></param>
        /// <param name="connString"></param>
        /// <param name="permission"></param>
        /// <returns></returns>
        public async Task<string> Export_Extend(List<long> mallIds = null, DateTime? startTime = null, DateTime? endTime = null, string plateNo = "", string barcode = "", string OrderTradeNo = ""
            , string PaymentPlatformTradeNo = "", string FeeID = "", int? PayChannel = null, int? PayType = null, int? OrderStatus = null, int? ParkDiscountStatus = null
            , int? ParkRefundStatus = null, int? ParkOrderStatus = null, string rights = "", string orderRecords = "", long userId = -1, string userName = null, bool isUseMallIdFilter = true, string phoneNo = "", string connString = "", bool permission = true, Dictionary<string, ParkDiscountSetting> dic = null)
        {
            var projection = Projection.Exclude(x => x.Memo).Exclude(x => x.Extensions).Exclude(x => x.DeductionDetails);
            var filter = GetFilter_Extend(mallIds, startTime, endTime, plateNo, barcode, OrderTradeNo, PaymentPlatformTradeNo, FeeID, PayChannel, PayType, OrderStatus, ParkDiscountStatus
                , ParkRefundStatus, ParkOrderStatus, rights, orderRecords, phoneNo, userId, isUseMallIdFilter);

            var serializerRegistry = BsonSerializer.SerializerRegistry;
            var documentSerializer = serializerRegistry.GetSerializer<ParkFeeOrder>();
            var task = new OrderExportTask()
            {
                MallID = mallIds[0],
                UserID = userId,
                ConnectionString = connString,
                DatabaseName = this.DatabaseName,
                CollectionName = this.CollectionName,
                Filter = filter.Render(documentSerializer, serializerRegistry).ToJson(),
                Author = userName,
                Sorter = Sort.Descending(x => x.CreateTime).Render(documentSerializer, serializerRegistry).ToJson(),
                Fields = new List<string>
                {
                    "ParkName","SerialNumber","OrderTradeNo","PaymentPlatformTradeNo","FeeID","PlateNo","Barcode","ParkingMinutes","MemberInfo.CardNo","MemberInfo.Mobile"
                },
                DisplayFieldNames = new List<string>
                {
                    "车场名称","车辆流水号","线上车场订单号","支付交易编号","线下车场订单号","车牌号","磁卡/小票","停车时长（分钟）","会员卡号","手机号"
                },
                SkipExp = "{{$lt:{0}}}",
                limit = 100000,
                BusinessName = "ParkFeeOrderExport",
            };
            //判断敏感字符权限
            if (permission == false)
            {
                task.IsSensitive = false;
            }

            List<string> FieldsLast = new List<string>
            {
                 "ParkingFee","FreeAmount","OrderPrice","PayChannel","PayType","PayStatus","PayTime","ParkDiscountStatus"
                    ,"ParkRefundStatus","ParkOrderStatus" ,"CreateTime"
            };

            List<string> DisplayFieldNamesLast = new List<string>
            {
                 "应付金额（分）","总优惠金额（分）","实缴金额（分）","缴费方式","支付方式","支付状态","支付时间","退权益状态","退款状态","订单状态","创建时间"
            };

            //Dictionary<string, ParkDiscountSetting> dic = new Dictionary<string, ParkDiscountSetting>();
            //List<long> parkIDList = new List<long>();
            //ParkRepo parkRepo = RepositoryContainer.Resolve<ParkRepo>();
            //var parkList = await parkRepo.GetListAsync(x => x.MallID == mallIds[0] && x.Status == Enum.Status.Normal);
            //if (parkList != null)
            //{
            //    parkIDList = parkList.Select(x => x.ID).ToList();
            //}
            //List<ParkDiscountSetting> discountSettingList = await parkDiscountSettingRepo.GetListAsync(x => x.MallID == mallIds[0] && x.OrderRecord != null);
            //foreach (var item in discountSettingList)
            //{
            //    if (item.OrderRecord != null && !dic.Keys.Contains(item.OrderRecord) && parkIDList.Contains(item.PID))
            //    {
            //        dic[item.OrderRecord] = item;
            //    }
            //}

            if (dic != null)
            {
                foreach (var item in dic)
                {
                    string prefix = "CustomFee";
                    if (item.Value.IsStandard)
                    {
                        prefix = "StandardFee";
                    }
                    if (item.Value.DiscountName.IndexOf("积分") > -1)
                    {
                        task.DisplayFieldNames.Add(item.Value.DiscountName);
                        task.Fields.Add(prefix + "IDs" + item.Key);
                    }

                    task.DisplayFieldNames.Add(item.Value.DiscountName + "扣时长（分钟）");
                    task.DisplayFieldNames.Add(item.Value.DiscountName + "抵扣金额（分）");

                    task.Fields.Add(prefix + "TimeOffset" + item.Key);
                    task.Fields.Add(prefix + "AmountOffest" + item.Key);
                }
            }

            task.Fields.AddRange(FieldsLast);
            task.DisplayFieldNames.AddRange(DisplayFieldNamesLast);

            // 扩展项添加
            task.Extensions.Add(new Extension()
            {
                Field = "PayChannel",
                FieldDict = JsonConvert.SerializeObject(new Dictionary<string, string>()
                {
                    {"0",  "线上缴费"},
                    {"1",  "线下缴费"},
                    {"2",  "无感停车"},
                    {"3",  "无"}
                })
            });

            task.Extensions.Add(new Extension()
            {
                Field = "PayType",
                FieldDict = JsonConvert.SerializeObject(new Dictionary<string, string>()
                {
                    {"1",  "现金"},
                    {"2",  "支付宝"},
                    {"3","银联全渠道"},
                    {"7", "财付通"},
                    {"8",  "微信"},
                    {"9",  "微信"},
                    {"10", "支付宝"},
                    {"99", "无"},
                    {"18", "平安付"},
                    {"89", "支付宝"},
                    {"19", "银联商务"},
                    {"0",  "无"},
                    {"5",  "银联全渠道"},
                    {"11", "银联全渠道"},
                    {"12", "百度Wap支付"},
                    {"13", "银联全渠道"},
                    {"104","停车券抵扣"},
                    {"88", "支付宝"},
                    {"20", "支付宝"},
                    {"21", "支付宝"},
                    {"22", "威富通" },
                    {"23", "微信"},
                    {"25", "微信"},
                    {"4", "其他"},
                    {"6", "其他"},
                    {"26", "招行一网通"},
                    {"29", "招行免密"},
                    {"30", "银联商务"},
                    {"39", "全民付小程序支付"},
                    {"31", "招行二维码支付"},
                    {"32", "京东白条"},
                    {"34", "白条无感支付" },
                    {"48", "江苏银行微信支付"},
                    {"49", "微信支付分免密支付"},
                    {"1001", "客服台缴费"}
                })
            });

            task.Extensions.Add(new Extension()
            {
                Field = "PayStatus",
                FieldDict = JsonConvert.SerializeObject(new Dictionary<string, string>()
                {
                    {"1", "未支付"},
                    {"2", "已支付"}
                })
            });

            task.Extensions.Add(new Extension()
            {
                Field = "ParkDiscountStatus",
                FieldDict = JsonConvert.SerializeObject(new Dictionary<string, string>()
                {
                    {"0","无需退权益"},
                    {"1","待退权益"},
                    {"2","已退权益"},
                    {"3","退权益失败"}
                })
            });

            task.Extensions.Add(new Extension()
            {
                Field = "ParkRefundStatus",
                FieldDict = JsonConvert.SerializeObject(new Dictionary<string, string>()
                {
                    {"0",  "无需退款"},
                    {"1",  "待退款"},
                    {"2",  "已退款"},
                    {"3",  "退款失败"}
                })
            });

            task.Extensions.Add(new Extension()
            {
                Field = "ParkOrderStatus",
                FieldDict = JsonConvert.SerializeObject(new Dictionary<string, string>()
                {
                    {"1", "未支付"},
                    {"2",  "已支付"},
                    {"3",  "交易成功"},
                    {"4",  "交易失败"}
                })
            });

            task.Extensions.Add(new Extension()
            {
                Field = "OrderStatus",
                FieldDict = JsonConvert.SerializeObject(new Dictionary<string, string>()
                {
                    {"-1", "撤销"},
                    {"-2", "超时"},
                    {"-3", "退款失败"},
                    {"1",  "待支付"},
                    {"2",  "已支付"},
                    {"3",  "退款中"},
                    {"4",  "已退款"}
                })
            });


            task.Extensions.Add(new Extension()
            {
                Field = "FreeAmount",
                FieldDict = "Minus|ParkingFee-OrderPrice"
            });

            await orderExportTaskRepo.InsertAsync(task, WriteConcern.Acknowledged);
            return task.ID;
        }

        /// <summary>
        /// 缴费记录条件整合
        /// </summary>
        /// <param name="mallIds"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="plateNo"></param>
        /// <param name="barcode"></param>
        /// <param name="OrderTradeNo"></param>
        /// <param name="PaymentPlatformTradeNo"></param>
        /// <param name="FeeID"></param>
        /// <param name="PayChannel"></param>
        /// <param name="PayType"></param>
        /// <param name="OrderStatus"></param>
        /// <param name="ParkDiscountStatus"></param>
        /// <param name="ParkRefundStatus"></param>
        /// <param name="ParkOrderStatus"></param>
        /// <param name="rights"></param>
        /// <param name="orderRecords"></param>
        /// <param name="phoneNo"></param>
        /// <param name="userId"></param>
        /// <param name="isUseMallIdFilter"></param>
        /// <returns></returns>
        public FilterDefinition<Mc.Park.Entity.ParkFeeOrder> GetFilter_Extend(List<long> mallIds = null, DateTime? startTime = null, DateTime? endTime = null, string plateNo = "", string barcode = ""
            , string OrderTradeNo = "", string PaymentPlatformTradeNo = "", string FeeID = "", int? PayChannel = null, int? PayType = null, int? OrderStatus = null
            , int? ParkDiscountStatus = null, int? ParkRefundStatus = null, int? ParkOrderStatus = null, string rights = "", string orderRecords = "", string phoneNo = ""
           , long userId = -1, bool isUseMallIdFilter = true)
        {
            List<FilterDefinition<Entity.ParkFeeOrder>> filterList = new List<FilterDefinition<Mc.Park.Entity.ParkFeeOrder>>();

            ///为了命中MallID_CreateTime索引，调整搜索条件顺序
            if (mallIds != null && mallIds.Count > 0 && isUseMallIdFilter)
            {
                filterList.Add(Filter.Where(x => mallIds.Contains(x.MallID)));
            }
            if (startTime.HasValue)
            {
                filterList.Add(Filter.Where(x => x.CreateTime >= startTime.Value));
            }
            else
            {
                filterList.Add(Filter.Where(x => x.CreateTime >= DateTime.Now.Date));
            }
            if (endTime.HasValue)
            {
                filterList.Add(Filter.Where(x => x.CreateTime <= endTime.Value.AddDays(1)));
            }
            else
            {
                filterList.Add(Filter.Where(x => x.CreateTime <= DateTime.Now.Date.AddDays(1)));
            }

            if (!string.IsNullOrWhiteSpace(phoneNo))
            {
                filterList.Add(Filter.Where(x => x.MemberInfo.Mobile.Contains(phoneNo)));
            }

            if (!string.IsNullOrEmpty(plateNo))
            {
                string uperStr = plateNo.ToUpper();
                string lowerStr = plateNo.ToLower();
                List<long> mids = new List<long> { 10780, 10876, 10875, 10874, 10873, 10872, 10871, 10778, 10782, 10776, 10775, 10743, 10764 }; //正式mallID
                if (mids.Contains(mallIds[0]))
                {
                    filterList.Add(Filter.Where(x => x.PlateNo.Contains(uperStr) || x.PlateNo.Contains(lowerStr)));
                }
                else
                {
                    plateNo = plateNo.ToUpper();
                    filterList.Add(Filter.Where(x => x.PlateNo.Contains(plateNo)));
                }
            }

            if (!string.IsNullOrEmpty(barcode))
            {
                filterList.Add(Filter.Where(x => x.Barcode.Contains(barcode)));
            }

            if (!string.IsNullOrEmpty(OrderTradeNo))
            {
                filterList.Add(Filter.Where(x => x.OrderTradeNo.Contains(OrderTradeNo)));
            }
            if (!string.IsNullOrEmpty(PaymentPlatformTradeNo))
            {
                filterList.Add(Filter.Where(x => x.PaymentPlatformTradeNo.Contains(PaymentPlatformTradeNo)));
            }
            if (!string.IsNullOrEmpty(FeeID))
            {
                filterList.Add(Filter.Where(x => x.FeeID.Contains(FeeID)));
            }
            if (PayChannel.HasValue)
            {
                if (PayChannel.Value == 10)
                    filterList.Add(Filter.Where(x => x.PayChannel == 0 || x.PayChannel == 2));//线上+无感
                else
                    filterList.Add(Filter.Where(x => x.PayChannel == PayChannel.Value));
            }
            else //全部，只显示线上缴费和无感停车缴费订单
            {
                filterList.Add(Filter.Where(x => x.PayChannel == 0 || x.PayChannel == 2 || x.PayChannel == 1));
            }
            if (PayType.HasValue)
            {
                switch ((PayTypeMapping)PayType.Value)
                {
                    case PayTypeMapping.AliPay:
                        filterList.Add(Filter.Where(x => x.PayType == Enum.PayType.AliPay || x.PayType == Enum.PayType.AliPayWap ||
                        x.PayType == Enum.PayType.AliAppPay || x.PayType == Enum.PayType.AliWapPay || x.PayType == Enum.PayType.AliNoSec || x.PayType == Enum.PayType.AliJsPay));
                        break;
                    case PayTypeMapping.WeixinPay:
                        filterList.Add(Filter.Where(x => x.PayType == Enum.PayType.MpPay || x.PayType == Enum.PayType.WeixinPay ||
                        x.PayType == Enum.PayType.WxNoSec || x.PayType == Enum.PayType.WxMin || x.PayType == Enum.PayType.WxPointNoSec
                        || x.PayType == Enum.PayType.JsbWxPay));
                        break;
                    case PayTypeMapping.UnionPayAllWay:
                        filterList.Add(Filter.Where(x => x.PayType == Enum.PayType.EBank || x.PayType == Enum.PayType.UnionPay ||
                        x.PayType == Enum.PayType.UnionPayControl || x.PayType == Enum.PayType.UnionPayAllWay));
                        break;
                    case PayTypeMapping.Cash:
                        filterList.Add(Filter.Where(x => x.PayType == Enum.PayType.Cash));
                        break;
                    case PayTypeMapping.PaPay:
                        filterList.Add(Filter.Where(x => x.PayType == Enum.PayType.PaPay));
                        break;
                    case PayTypeMapping.WftWx:
                        filterList.Add(Filter.Where(x => x.PayType == Enum.PayType.WftWx));
                        break;
                    case PayTypeMapping.UmsWxPay:
                        filterList.Add(Filter.Where(x => x.PayType == Enum.PayType.UmsWxPay || x.PayType == Enum.PayType.UmsMinPay || x.PayType == Enum.PayType.QmfMinPay));
                        break;
                    case PayTypeMapping.No:
                        filterList.Add(Filter.Where(x => x.PayType == Enum.PayType.NoSelect || x.PayType == Enum.PayType.MemberPoint));
                        break;
                    case PayTypeMapping.CmbPay:
                        filterList.Add(Filter.Where(x => x.PayType == Enum.PayType.CmbPay || x.PayType == Enum.PayType.CmbNoSecPay || x.PayType == Enum.PayType.CmbQRPay));
                        break;
                    case PayTypeMapping.JdPay:
                        filterList.Add(Filter.Where(x => x.PayType == Enum.PayType.JdPay || x.PayType == Enum.PayType.JdNoSecPay));
                        break;
                    case PayTypeMapping.YunShanFu:
                        filterList.Add(Filter.Where(x => x.PayType == Enum.PayType.YunShanFuMinPay));
                        break;
                    case PayTypeMapping.ICBC:
                        filterList.Add(Filter.Where(x => x.PayType == Enum.PayType.ICBCWxMin));
                        break;
                    case PayTypeMapping.CustomerPayment:
                        filterList.Add(Filter.Where(x => x.PayType == Enum.PayType.CustomerPayment));
                        break;
                }
                //if (PayType.Value != -1)
                //{
                //    filterList.Add(Filter.Where(x => x.PayType == (PayType)PayType.Value));
                //}
                //else
                //{
                //    filterList.Add(Filter.Where(x => x.OrderPrice == 0));
                //}
            }
            if (OrderStatus.HasValue)
            {
                filterList.Add(Filter.Where(x => x.PayStatus == (PayOrderStatus)OrderStatus.Value));
            }
            if (ParkDiscountStatus.HasValue)
            {
                filterList.Add(Filter.Where(x => x.ParkDiscountStatus == (Enum.ParkDiscountStatus)ParkDiscountStatus.Value));
            }
            if (ParkRefundStatus.HasValue)
            {
                filterList.Add(Filter.Where(x => x.ParkRefundStatus == (Enum.ParkRefundStatus)ParkRefundStatus.Value));
            }
            if (ParkOrderStatus.HasValue)
            {
                filterList.Add(Filter.Where(x => x.ParkOrderStatus == (Enum.ParkOrderStatus)ParkOrderStatus.Value));
            }
            if (!string.IsNullOrWhiteSpace(rights))
            {
                List<FilterDefinition<Entity.ParkFeeOrder>> filterRightList = new List<FilterDefinition<Mc.Park.Entity.ParkFeeOrder>>();
                List<int> rightList = rights.Split(',').Select(x => int.Parse(x)).ToList();
                foreach (var item in rightList)
                {
                    switch ((RightType)item)
                    {
                        case RightType.ThirdPrivilege:
                            filterRightList.Add(Filter.Where(x => x.ThirdPrivilegeTimeOffset > 0 || x.ThirdPrivilegeAmountOffset > 0));
                            break;
                        case RightType.MallSubsidy:
                            filterRightList.Add(Filter.Where(x => x.MallTimeOffset > 0 || x.MallAmountOffset > 0));
                            break;
                        case RightType.MembershipRights:
                            filterRightList.Add(Filter.Where(x => x.MemberRightTimeOffset > 0 || x.MemberRightAmountOffset > 0));
                            break;
                        case RightType.ParkingCoupon:
                            filterRightList.Add(Filter.Where(x => x.CouponTimeOffset > 0 || x.CouponAmountOffset > 0));
                            break;
                        case RightType.Points:
                            filterRightList.Add(Filter.Where(x => x.BonusTimeOffset > 0 || x.BonusAmountOffset > 0));
                            break;
                    }
                }
                filterList.Add(Filter.Or(filterRightList));
            }

            if (!string.IsNullOrWhiteSpace(orderRecords))
            {
                List<FilterDefinition<Entity.ParkFeeOrder>> filterorderRecordsList = new List<FilterDefinition<Mc.Park.Entity.ParkFeeOrder>>();
                List<int> orderRecordsList = orderRecords.Split(',').Select(x => int.Parse(x)).ToList();
                foreach (var item in orderRecordsList)
                {
                    string nameAmount = "StandardFeeAmountOffest";
                    string nameTime = "StandardFeeTimeOffset";
                    if (item > 10)
                    {
                        nameAmount = "CustomFeeAmountOffest";
                        nameTime = "CustomFeeTimeOffset";
                    }
                    #region 构建查询语句
                    ParameterExpression parameter1 = Expression.Parameter(typeof(ParkFeeOrder), "p");
                    MemberExpression member1 = Expression.PropertyOrField(parameter1, nameAmount + item);
                    MemberExpression member2 = Expression.PropertyOrField(parameter1, nameTime + item);
                    ConstantExpression constant1 = Expression.Constant("0");
                    ConstantExpression constant2 = Expression.Constant(null);
                    var query1 = Expression.NotEqual(member1, constant1);
                    var query2 = Expression.NotEqual(member1, constant2);
                    var and1 = Expression.And(query1, query2);
                    query1 = Expression.NotEqual(member2, constant1);
                    query2 = Expression.NotEqual(member2, constant2);
                    var and2 = Expression.And(query1, query2);
                    var query = Expression.Or(and1, and2);
                    var lambda = Expression.Lambda<Func<ParkFeeOrder, Boolean>>(query, parameter1);
                    #endregion
                    filterorderRecordsList.Add(Filter.Where(lambda));
                }
                filterList.Add(Filter.Or(filterorderRecordsList));
            }

            if (userId != -1)
            {
                filterList.Add(Filter.Where(x => x.UID == userId));
            }

            filterList.Add(Filter.Where(x => x.ParkingFee > 0));

            var filter = Filter.And(filterList);
            return filter;
        }


        #region 已废弃


        /// <summary>
        /// 导出 2.0使用
        /// </summary>
        /// <returns></returns>
        public async Task<string> Export(List<long> mallIds = null, long parkID = -1, DateTime? startTime = null,
            DateTime? endTime = null, bool? orderstatus = null, int? paystatus = null, int? paytype = null, string keyword = "", string orderTradeNo = "", string phoneNo = "", long userId = -1, int? exceptiond = null, string userName = null, long uid = -1, bool isUseMallIdFilter = true)
        {
            var projection = Projection.Exclude(x => x.Memo).Exclude(x => x.Extensions).Exclude(x => x.DeductionDetails);
            var filter = GetFilter(mallIds, parkID, startTime, endTime, orderstatus, paystatus, paytype, keyword, orderTradeNo, phoneNo, userId, exceptiond, isUseMallIdFilter);

            var serializerRegistry = BsonSerializer.SerializerRegistry;
            var documentSerializer = serializerRegistry.GetSerializer<ParkFeeOrder>();
            var task = new OrderExportTask()
            {
                MallID = mallIds[0],
                UserID = uid,
                ConnectionString = DBConfig.ParkHidden.ConnString,
                DatabaseName = this.DatabaseName,
                CollectionName = this.CollectionName,
                Filter = filter.Render(documentSerializer, serializerRegistry).ToJson(),
                Author = userName,
                Sorter = Sort.Descending(x => x.ID).Render(documentSerializer, serializerRegistry).ToJson(),
                Fields = new List<string>
                {
                    "ParkName","MemberInfo.CardNo","MemberInfo.Mobile","OrderTradeNo","FeeID","PaymentPlatformTradeNo","PayOrderID",
                    "PlateNo","Barcode","ParkingMinutes","PayTime" ,"OrderPrice","ParkingFee","Bonus","BonusAmountOffset",
                    "CouponTimeOffset","CouponAmountOffset","MallTimeOffset","MallAmountOffset","MemberRightTimeOffset",
                    "MemberRightAmountOffset","ThirdPrivilegeTimeOffset" ,"ThirdPrivilegeAmountOffset","PayType", "CreateTime","OrderStatus","VerifyStatus","ExternCallStatus"
                },
                DisplayFieldNames = new List<string>
                {
                    "停车场","卡号","手机号","缴费编号","第三方(车场)订单编号","交易编号","支付单号",
                    "对应车牌","磁卡/小票","停车时长（分钟）","缴费时间" ,"缴费金额（分）","车场结算金额（分）","积分","积分金额（分）",
                    "卡劵时长（分钟）","卡劵金额（分）","补贴时长（分钟）","补贴金额（分）","权益时长（分钟）",
                    "权益金额（分）" ,"第三方优惠时长（分钟）","第三方优惠金额（分）","支付方式", "创建时间","支付状态","核销状态","通知车场状态"
                },
                SkipExp = "{{$lt:{0}}}",
                limit = 20000,
                BusinessName = "ParkFeeOrderExport",
            };

            // 扩展项添加
            task.Extensions.Add(new Extension()
            {
                Field = "PayType",
                FieldDict = JsonConvert.SerializeObject(new Dictionary<string, string>()
                {
                    {"1",  "现金支付"},
                    {"2",  "支付宝客户端"},
                    {"8",  "微信公众平台"},
                    {"9",  "微信开放平台"},
                    {"10", "支付宝网页端"},
                    {"99", "积分、券支付"},
                    {"18", "平安付"},
                    {"89", "支付宝收银台"},
                    {"0",  "未选择"},
                    {"5",  "银联"},
                    {"11", "银联控件"},
                    {"12", "百度Wap支付"},
                    {"13", "银联全渠道"},
                    {"104","停车券抵扣"},
                    {"88", "支付宝App支付"},
                    {"20", "支付宝免密"},
                    {"21", "支付宝服务窗支付"},
                    {"19", "银联商务"}
                })
            });

            task.Extensions.Add(new Extension()
            {
                Field = "OrderStatus",
                FieldDict = JsonConvert.SerializeObject(new Dictionary<string, string>()
                {
                    {"-1", "撤销"},
                    {"-2", "超时"},
                    {"-3", "退款失败"},
                    {"1",  "待支付"},
                    {"2",  "已支付"},
                    {"3",  "退款中"},
                    {"4",  "已退款"}
                })
            });

            task.Extensions.Add(new Extension()
            {
                Field = "VerifyStatus",
                FieldDict = JsonConvert.SerializeObject(new Dictionary<string, string>()
                {
                    {"0",  "未核销"},
                    {"1",  "积分核销失败"},
                    {"2",  "券核销失败"},
                    {"3",  "核销成功"},
                    {"4", "权益核销失败"},
                    {"5", "第三方权益核销失败"},
                })
            });

            task.Extensions.Add(new Extension()
            {
                Field = "ExternCallStatus",
                FieldDict = JsonConvert.SerializeObject(new Dictionary<string, string>()
                {
                    {"-1", "未调用"},
                    {"0",  "失败"},
                    {"1",  "成功"},
                })
            });

            await orderExportTaskRepo.InsertAsync(task, WriteConcern.Acknowledged);
            return task.ID;
        }



        /// <summary>
        /// 导出 2.0使用
        /// </summary>
        /// <returns></returns>
        public async Task<string> Export_V2(List<long> mallIds = null, DateTime? startTime = null, DateTime? endTime = null, string plateNo = "", string barcode = "", string OrderTradeNo = ""
           , string PaymentPlatformTradeNo = "", string FeeID = "", int? PayChannel = null, int? PayType = null, int? OrderStatus = null, int? ParkDiscountStatus = null
           , int? ParkRefundStatus = null, int? ParkOrderStatus = null, string rights = "", string orderRecords = "", long userId = -1, string userName = null, bool isUseMallIdFilter = true, string phoneNo = "", string connString = "", bool permission = true)
        {
            var projection = Projection.Exclude(x => x.Memo).Exclude(x => x.Extensions).Exclude(x => x.DeductionDetails);
            var filter = GetFilter_Extend(mallIds, startTime, endTime, plateNo, barcode, OrderTradeNo, PaymentPlatformTradeNo, FeeID, PayChannel, PayType, OrderStatus, ParkDiscountStatus
                , ParkRefundStatus, ParkOrderStatus, rights, orderRecords, phoneNo, userId, isUseMallIdFilter);

            var serializerRegistry = BsonSerializer.SerializerRegistry;
            var documentSerializer = serializerRegistry.GetSerializer<ParkFeeOrder>();
            var task = new OrderExportTask()
            {
                MallID = mallIds[0],
                UserID = userId,
                ConnectionString = connString,
                DatabaseName = this.DatabaseName,
                CollectionName = this.CollectionName,
                Filter = filter.Render(documentSerializer, serializerRegistry).ToJson(),
                Author = userName,
                Sorter = Sort.Descending(x => x.CreateTime).Render(documentSerializer, serializerRegistry).ToJson(),
                Fields = new List<string>
                {
                    "ParkName","SerialNumber","OrderTradeNo","PaymentPlatformTradeNo","FeeID","PlateNo","Barcode","ParkingMinutes","MemberInfo.CardNo","MemberInfo.Mobile"
                    ,"ThirdPrivilegeTimeOffset","ThirdPrivilegeAmountOffset","MallTimeOffset","MallAmountOffset","MemberRightTimeOffset",
                    "MemberRightAmountOffset","CouponTimeOffset","CouponAmountOffset","Bonus" ,"BonusTimeOffset","BonusAmountOffset",
                    "ParkingFee","FreeAmount","OrderPrice","PayChannel","PayType","PayStatus","PayTime","ParkDiscountStatus"
                    ,"ParkRefundStatus","ParkOrderStatus" ,"CreateTime"

                },
                DisplayFieldNames = new List<string>
                {
                    "车场名称","车辆流水号","线上车场订单号","支付交易编号","线下车场订单号","车牌号","磁卡/小票","停车时长(分钟)","会员卡号","手机号",
                    "第三方优惠时长（分钟）","第三方优惠金额（分）","商场补贴时长（分钟）","商场补贴金额（分）","会员权益时长（分钟）","会员权益金额（分）",
                    "停车券优惠时长（分钟）","停车券优惠金额（分）","积分","积分抵扣时长（分钟）" ,"积分抵扣金额（分）",
                    "应付金额（分）","总优惠金额","实缴金额（分）","缴费方式","支付方式","支付状态","支付时间","退权益状态","退款状态","订单状态","创建时间"
                },
                SkipExp = "{{$lt:{0}}}",
                limit = 20000,
                BusinessName = "ParkFeeOrderExport",
            };

            //判断敏感字符权限
            if (permission == false)
            {
                task.IsSensitive = false;
            }

            // 扩展项添加
            task.Extensions.Add(new Extension()
            {
                Field = "PayChannel",
                FieldDict = JsonConvert.SerializeObject(new Dictionary<string, string>()
                {
                    {"0",  "线上缴费"},
                    {"1",  "线下缴费"},
                    {"2",  "无感停车"},
                    {"3",  "无"}
                })
            });

            task.Extensions.Add(new Extension()
            {
                Field = "PayType",
                FieldDict = JsonConvert.SerializeObject(new Dictionary<string, string>()
                {
                    {"1",  "现金"},
                    {"2",  "支付宝"},
                    {"3","银联全渠道"},
                    {"7", "财付通"},
                    {"8",  "微信"},
                    {"9",  "微信"},
                    {"10", "支付宝"},
                    {"99", "无"},
                    {"18", "平安付"},
                    {"89", "支付宝"},
                    {"19", "银联商务"},
                    {"30", "银联商务"},
                    {"39", "全民付小程序支付"},
                    {"0",  "无"},
                    {"5",  "银联全渠道"},
                    {"11", "银联全渠道"},
                    {"12", "百度Wap支付"},
                    {"13", "银联全渠道"},
                    {"104","停车券抵扣"},
                    {"88", "支付宝"},
                    {"20", "支付宝"},
                    {"21", "支付宝"},
                    {"22", "威富通" },
                    {"23", "微信"},
                    {"25", "微信"},
                    {"4", "其他"},
                    {"6", "其他"},
                    {"1001", "客服台缴费"}
                })
            });

            task.Extensions.Add(new Extension()
            {
                Field = "PayStatus",
                FieldDict = JsonConvert.SerializeObject(new Dictionary<string, string>()
                {
                    {"1", "未支付"},
                    {"2", "已支付"}
                })
            });

            task.Extensions.Add(new Extension()
            {
                Field = "ParkDiscountStatus",
                FieldDict = JsonConvert.SerializeObject(new Dictionary<string, string>()
                {
                    {"0","无需退权益"},
                    {"1","待退权益"},
                    {"2","已退权益"},
                    {"3","退权益失败"}
                })
            });

            task.Extensions.Add(new Extension()
            {
                Field = "ParkRefundStatus",
                FieldDict = JsonConvert.SerializeObject(new Dictionary<string, string>()
                {
                    {"0",  "无需退款"},
                    {"1",  "待退款"},
                    {"2",  "已退款"},
                    {"3",  "退款失败"}
                })
            });

            task.Extensions.Add(new Extension()
            {
                Field = "ParkOrderStatus",
                FieldDict = JsonConvert.SerializeObject(new Dictionary<string, string>()
                {
                    {"1", "未支付"},
                    {"2",  "已支付"},
                    {"3",  "交易成功"},
                    {"4",  "交易失败"}
                })
            });

            task.Extensions.Add(new Extension()
            {
                Field = "OrderStatus",
                FieldDict = JsonConvert.SerializeObject(new Dictionary<string, string>()
                {
                    {"-1", "撤销"},
                    {"-2", "超时"},
                    {"-3", "退款失败"},
                    {"1",  "待支付"},
                    {"2",  "已支付"},
                    {"3",  "退款中"},
                    {"4",  "已退款"}
                })
            });


            task.Extensions.Add(new Extension()
            {
                Field = "FreeAmount",
                FieldDict = "Minus|ParkingFee-OrderPrice"
            });

            await orderExportTaskRepo.InsertAsync(task, WriteConcern.Acknowledged);
            return task.ID;
        }


        /// <summary>
        /// 获取车费订单列表  2.0使用
        /// </summary>
        /// <returns></returns>
        public async Task<List<Entity.ParkFeeOrder>> GetList(List<long> mallIds = null, long parkID = -1, DateTime? startTime = null,
            DateTime? endTime = null, bool? orderstatus = null, int? paystatus = null, int? paytype = null, string keyword = "", string orderTradeNo = "", string phoneNo = "", long userId = -1, int? exceptiond = null, int pageIndex = 0, int pageSize = 10)
        {
            var projection = Projection.Exclude(x => x.Memo).Exclude(x => x.Extensions).Exclude(x => x.DeductionDetails);
            var filter = GetFilter(mallIds, parkID, startTime, endTime, orderstatus, paystatus, paytype, keyword, orderTradeNo, phoneNo, userId, exceptiond);
            var list = pageIndex == 0 ? await GetListAsync(filter: filter, projection: projection) :
                await GetListAsync(filter: filter, projection: projection, sort: Sort.Descending(x => x.CreateTime), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 查询条件整合  2.0使用
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="paystatus"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public FilterDefinition<Mc.Park.Entity.ParkFeeOrder> GetFilter(List<long> mallIds = null, long parkID = -1, DateTime? startTime = null,
            DateTime? endTime = null, bool? orderstatus = null, int? paystatus = null, int? paytype = null, string keyword = "", string orderTradeNo = "", string phoneNo = "", long userId = -1, int? exceptiond = null, bool isUseMallIdFilter = true)
        {
            List<FilterDefinition<Entity.ParkFeeOrder>> filterList = new List<FilterDefinition<Mc.Park.Entity.ParkFeeOrder>>();
            if (!string.IsNullOrWhiteSpace(phoneNo))
            {
                filterList.Add(Filter.Where(x => x.MemberInfo.Mobile.Contains(phoneNo)));
            }
            if (mallIds != null && mallIds.Count > 0 && isUseMallIdFilter)
            {
                filterList.Add(Filter.Where(x => mallIds.Contains(x.MallID)));
            }
            if (parkID != -1)
            {
                filterList.Add(Filter.Where(x => x.ParkID == parkID));
            }
            if (startTime.HasValue)
            {
                filterList.Add(Filter.Where(x => x.CreateTime >= startTime.Value));
            }
            else
            {
                filterList.Add(Filter.Where(x => x.CreateTime >= DateTime.Now.Date));
            }
            if (endTime.HasValue)
            {
                filterList.Add(Filter.Where(x => x.CreateTime <= endTime.Value.AddDays(1)));
            }
            else
            {
                filterList.Add(Filter.Where(x => x.CreateTime <= DateTime.Now.Date.AddDays(1)));
            }
            if (orderstatus.HasValue)
            {
                if (orderstatus.Value)
                {
                    filterList.Add(Filter.Where(x => /*x.OrderStatus == PayOrderStatus.Payed &&*/ x.ExternCallStatus == Enum.ExternCallStatus.Success && x.VerifyStatus == Enum.VerifyStatus.VerifySuccess));
                }
                else
                {
                    filterList.Add(Filter.Where(x => x.ExternCallStatus != Enum.ExternCallStatus.Success || x.VerifyStatus != Enum.VerifyStatus.VerifySuccess));
                }

            }
            if (exceptiond.HasValue)
            {
                switch (exceptiond)
                {
                    case -1:
                        filterList.Add(Filter.Where(x => /*x.OrderStatus == PayOrderStatus.Payed &&*/ (x.ExternCallStatus != Enum.ExternCallStatus.Success || x.VerifyStatus != Enum.VerifyStatus.VerifySuccess)));
                        break;
                    case 0:
                        filterList.Add(Filter.Where(x => /*x.OrderStatus == PayOrderStatus.Payed &&*/ x.ExternCallStatus == Enum.ExternCallStatus.Fail));
                        break;
                    case 1:
                        filterList.Add(Filter.Where(x => /*x.OrderStatus == PayOrderStatus.Payed &&*/ x.VerifyStatus == Enum.VerifyStatus.BounsVerifyFail));
                        break;
                    case 2:
                        filterList.Add(Filter.Where(x => /*x.OrderStatus == PayOrderStatus.Payed &&*/ x.VerifyStatus == Enum.VerifyStatus.CouponVerifyFail));
                        break;
                    default:
                        filterList.Add(Filter.Where(x => /*x.OrderStatus == PayOrderStatus.Payed &&*/ (x.ExternCallStatus != Enum.ExternCallStatus.Success || x.VerifyStatus != Enum.VerifyStatus.VerifySuccess)));
                        break;
                }
            }
            if (paystatus.HasValue && paystatus.Value != 0)
            {
                filterList.Add(Filter.Where(x => x.OrderStatus == (PayOrderStatus)paystatus.Value));
            }
            if (paytype.HasValue)
            {
                if (paytype.Value != -1)
                {
                    filterList.Add(Filter.Where(x => x.PayType == (PayType)paytype.Value));
                }
                else
                {
                    filterList.Add(Filter.Where(x => x.OrderPrice == 0));
                }
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                keyword = keyword.ToUpper();
                filterList.Add(Filter.Where(x => x.OrderNo.Contains(keyword) || x.PlateNo.Contains(keyword) || x.Barcode.Contains(keyword)));
            }
            if (!string.IsNullOrEmpty(orderTradeNo))
            {
                filterList.Add(Filter.Where(x => x.OrderTradeNo.Contains(orderTradeNo)));
            }
            if (userId != -1)
            {
                filterList.Add(Filter.Where(x => x.UID == userId));
            }
            var filter = Filter.And(filterList);
            return filter;
        }


        #endregion
    }


    public class MainParkFeeOrderRepo : ParkBaseRepository_Mongo<Mc.Park.Entity.ParkFeeOrder, long>
    {
    }
}