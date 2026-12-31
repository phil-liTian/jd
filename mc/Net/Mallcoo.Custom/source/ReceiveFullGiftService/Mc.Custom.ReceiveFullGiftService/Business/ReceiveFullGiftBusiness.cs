using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.ReceiveFullGiftService.Repository;
using MongoDB.Repository;
using Mc.Custom.ReceiveFullGiftService.Entity;
using Mc.Custom.ReceiveFullGiftService.Entity.MySQL;
using Mc.Custom.ReceiveFullGiftService.Repository.MySQL;
using Mc.Custom.BIAPIClient.ContractModel;

namespace Mc.Custom.ReceiveFullGiftService.Business
{
    public class ReceiveFullGiftBusiness
    {
        public static IncentiveOrderRepository incentiveOrderRepository => RepositoryContainer.Resolve<IncentiveOrderRepository>();
        public static IncentiveOrderDetailRepository incentiveOrderDetailRepository = new IncentiveOrderDetailRepository();
        public static IncentiveOrderDetailCouponRepository incentiveOrderDetailCouponRepository = new IncentiveOrderDetailCouponRepository();
        public static IncentiveOrderDetailBIRepository incentiveOrderDetailBIRepository = new IncentiveOrderDetailBIRepository();
        public static BIRequestConfigRepository biRequestConfigRepository = new BIRequestConfigRepository();
        public static MarketingTaskRecordRepository marketingTaskRecordRepository = new MarketingTaskRecordRepository();
        public static TaikooLi_IMSCouponRepository taikooLi_IMSCouponRepository = new TaikooLi_IMSCouponRepository();
        public static CouponCancelUseRecordRepository couponCancelUseRecordRepository = new CouponCancelUseRecordRepository();

        public static async Task<int> BuildData(long mallId, DateTime startTime, DateTime endTime)
        {
            int result = 0;
            //商户信息
            Dictionary<long, string> shopDic = new Dictionary<long, string>();
            //获取订单信息
            //分页获取
            int pageIndex = 1;
            int pageSize = 100;
            List<IncentiveOrder> orders;
            do
            {
                List<IncentiveOrderDetail> entitys = new List<IncentiveOrderDetail>();
                orders = await incentiveOrderRepository.GetListAsync(o => o.MallID == mallId && o.OrderState == 1 && o.UpdateTime >= startTime && o.UpdateTime < endTime, sortExp: o => o.UpdateTime, sortType: SortType.Ascending, limit: pageSize, skip: (pageIndex - 1) * pageSize);

                foreach (var order in orders)
                {
                    if (order.SmallTicketList != null)
                    {
                        string[] sqls = new string[order.SmallTicketList.Count];
                        //取出金额最大
                        order.SmallTicketList.Sort((a, b) =>
                        {
                            //if (b.Money.CompareTo(a.Money) == 0)
                            //{
                            //    return b.TradeTime.CompareTo(a.TradeTime);
                            //}
                            return b.Money.CompareTo(a.Money);
                        });

                        for (var i = 0; i < order.SmallTicketList.Count; i++)
                        {
                            var ticketInfo = order.SmallTicketList[i];
                            var entity = new IncentiveOrderDetail()
                            {
                                DetailID = $"{order.ID}_{i + 1}",
                                MallID = order.MallID,
                                IBRID = order.IBRID,
                                //IARID = order.IARID,
                                //IARName = order.IARName,
                                ShopID = ticketInfo.ShopID,
                                ShopName = ticketInfo.ShopName,
                                Money = ticketInfo.Money,
                                TradeTime = ticketInfo.TradeTime,
                            };
                            if (i == 0)
                            {
                                entity.IARID = order.IARID;
                                entity.IARName = order.IARName;
                            }

                            if (!shopDic.ContainsKey(ticketInfo.ShopID))
                            {
                                ////非正式环境按ShopID单双配置南北区
                                //if (Configs.Config.EnvironmentType != "2")
                                //{
                                //    shopDic[ticketInfo.ShopID] = ticketInfo.ShopID % 2 == 0 ? "S" : "N";
                                //}
                                var shopRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest()
                                {
                                    MallID = mallId,
                                    ShopID = ticketInfo.ShopID
                                });
                                if (shopRes.Code == 1)
                                {
                                    switch (shopRes.Data.BlockName)
                                    {
                                        case "南区":
                                            shopDic[ticketInfo.ShopID] = "S";
                                            break;
                                        case "北区":
                                            shopDic[ticketInfo.ShopID] = "N";
                                            break;
                                        case "西区":
                                            shopDic[ticketInfo.ShopID] = "W";
                                            break;
                                        default:
                                            //    //shopDic[ticketInfo.ShopID] = "未知";
                                            //    //如果没有区域信息，则按ShopID单双配置南北区，防止数据结构出现问题
                                            //    shopDic[ticketInfo.ShopID] = ticketInfo.ShopID % 2 == 0 ? "S" : "N";

                                            Mc.Util.LocalLog.GetInstance.LogInfo($"【{ticketInfo.ShopID}】的店铺信息不正确");
                                            continue;
                                            //throw new Exception($"【{ticketInfo.ShopID}】的店铺信息不包含区域信息");

                                            //break;
                                    }
                                }
                                else
                                {
                                    Mc.Util.LocalLog.GetInstance.LogInfo($"店铺信息查询失败:{shopRes.Message}");
                                    //throw new Exception($"未找到【{ticketInfo.ShopID}】的店铺信息");
                                    continue;
                                    //shopDic[ticketInfo.ShopID] = "未知";
                                    //如果没有区域信息，则按ShopID单双配置南北区，防止数据结构出现问题
                                    //shopDic[ticketInfo.ShopID] = ticketInfo.ShopID % 2 == 0 ? "S" : "N";
                                }

                            }
                            //如果没有区域信息，则按ShopID单双配置南北区，防止数据结构出现问题
                            //entity.Area = shopDic[ticketInfo.ShopID] ?? "未知";
                            entity.Area = shopDic[ticketInfo.ShopID];
                            //throw new Exception($"未找到【{ticketInfo.ShopID}】的店铺信息");
                            entitys.Add(entity);
                        }
                    }
                }
                result += await incentiveOrderDetailRepository.InsertList(mallId, entitys);
                pageIndex++;
            }
            while (orders.Count == pageSize);
            return result;
        }

        public static async Task<int> BuildData2(long mallId, DateTime startTime, DateTime endTime, bool overwrite = false)
        {
            int result = 0;
            //商户信息
            Dictionary<long, string> shopDic = new Dictionary<long, string>();
            //获取订单信息
            //分页获取
            int pageIndex = 1;
            int pageSize = 100;
            List<IncentiveOrder> orders;
            do
            {
                List<IncentiveOrderDetail_Coupon> entitys = new List<IncentiveOrderDetail_Coupon>();
                orders = await incentiveOrderRepository.GetListAsync(o => o.MallID == mallId && o.OrderState == 1 && o.UpdateTime >= startTime && o.UpdateTime < endTime, sortExp: o => o.UpdateTime, sortType: SortType.Ascending, limit: pageSize, skip: (pageIndex - 1) * pageSize);

                //查询券信息

                var couponRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponListByBusinessIDsAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponListByBusinessIDsParam()
                {
                    MallID = mallId,
                    BusinessIDList = orders.Select(o => o.OrderNumber).ToList()
                });

                //foreach (var couponList in couponRes.Data.GetCouponListByBusinessIDsDic)
                //{
                //    foreach (var coupon in couponList.Value)
                //    {
                //        //var entity = new IncentiveOrderDetail()
                //        //{
                //        //    DetailID = $"{coupon.ID}_{i + 1}",
                //        //    MallID = coupon.MallID,
                //        //    IBRID = coupon,
                //        //    //IARID = order.IARID,
                //        //    //IARName = order.IARName,
                //        //    ShopID = ticketInfo.ShopID,
                //        //    ShopName = ticketInfo.ShopName,
                //        //    Money = ticketInfo.Money,
                //        //    TradeTime = ticketInfo.TradeTime,
                //        //};
                //    }
                //}
                if (couponRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                {
                    var couponDic = couponRes.Data.GetCouponListByBusinessIDsDic;
                    foreach (var order in orders)
                    {

                        if (order.SmallTicketList == null || order.SmallTicketList.Count == 0)
                        {
                            continue;
                        }
                        if (couponDic.ContainsKey(order.OrderNumber))
                        {
                            var coupons = couponDic[order.OrderNumber];

                            //存在已核销券
                            if (coupons.Exists(o => o.UseState == CouponCenter.Enum.UseCouponState.Used))
                            {
                                //按消费金额倒序
                                order.SmallTicketList.Sort((a, b) =>
                                {
                                    //if (b.Money.CompareTo(a.Money) == 0)
                                    //{
                                    //    return b.TradeTime.CompareTo(a.TradeTime);
                                    //}
                                    return b.Money.CompareTo(a.Money);
                                });

                                for (int i = 0; i < order.SmallTicketList.Count; i++)
                                {
                                    var entity = new IncentiveOrderDetail_Coupon()
                                    {
                                        DetailID = $"{order.ID}_{i + 1}",
                                        MallID = order.MallID,
                                        IBRID = order.IBRID,
                                        //IARID = couponInfo.CouponID,
                                        //IARName = couponInfo.Name,
                                        //ShopID = couponInfo.OperatorShopID,
                                        //ShopName = couponInfo.OperatorShopName,
                                        ShopID = order.SmallTicketList[i].ShopID,
                                        ShopName = order.SmallTicketList[i].ShopName,
                                        Money = order.SmallTicketList[i].Money,
                                        TradeTime = order.SmallTicketList[i].TradeTime,
                                    };
                                    if (i == 0)
                                    {
                                        entity.IARID = order.IARID;
                                        entity.IARName = order.IARName;
                                    }

                                    if (!shopDic.ContainsKey(entity.ShopID))
                                    {
                                        ////非正式环境按ShopID单双配置南北区
                                        //if (Configs.Config.EnvironmentType != "2")
                                        //{
                                        //    shopDic[entity.ShopID] = entity.ShopID % 2 == 0 ? "S" : "N";
                                        //}
                                        var shopRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest()
                                        {
                                            MallID = mallId,
                                            ShopID = entity.ShopID
                                        });
                                        if (shopRes.Code == 1)
                                        {
                                            switch (shopRes.Data.BlockName)
                                            {
                                                case "南区":
                                                    shopDic[entity.ShopID] = "S";
                                                    break;
                                                case "北区":
                                                    shopDic[entity.ShopID] = "N";
                                                    break;
                                                case "西区":
                                                    shopDic[entity.ShopID] = "W";
                                                    break;
                                                default:
                                                    Mc.Util.LocalLog.GetInstance.LogInfo($"【{entity.ShopID}】的店铺信息不正确");
                                                    continue;
                                                    //    //shopDic[ticketInfo.ShopID] = "未知";
                                                    //    //如果没有区域信息，则按ShopID单双配置南北区，防止数据结构出现问题
                                                    //    shopDic[entity.ShopID] = entity.ShopID % 2 == 0 ? "S" : "N";
                                                    //    break;
                                            }
                                        }
                                        else
                                        {
                                            Mc.Util.LocalLog.GetInstance.LogInfo($"店铺信息查询失败:{shopRes.Message}");
                                            //shopDic[ticketInfo.ShopID] = "未知";
                                            //如果没有区域信息，则按ShopID单双配置南北区，防止数据结构出现问题
                                            //shopDic[entity.ShopID] = entity.ShopID % 2 == 0 ? "S" : "N";
                                            //throw new Exception($"未找到【{entity.ShopID}】的店铺信息");
                                            continue;
                                        }

                                    }
                                    //如果没有区域信息，则按ShopID单双配置南北区，防止数据结构出现问题
                                    //entity.Area = shopDic[ticketInfo.ShopID] ?? "未知";
                                    entity.Area = shopDic[entity.ShopID];
                                    entitys.Add(entity);
                                }
                            }
                        }
                    }
                    result += await incentiveOrderDetailCouponRepository.InsertList(mallId, entitys, overwrite);
                }
                pageIndex++;
            }
            while (orders.Count == pageSize);
            return result;
        }

        public static async Task<long> BuildData3(long mallId, DateTime startTime, DateTime endTime)
        {
            long result = 0;
            //获取配置的ProjectID
            var configRes = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mallId,
                ConfigKey = "BIProjectID"
            });
            if (configRes.Code != 1)
            {
                //throw new Exception("未配置ProjectID");
                return 0;
            }
            long projectId = long.Parse(configRes.Data.ConfigValue);

            //调用BI接口获取数据
            var imsSendRequest = new IMS.Service.ContractModel.GetConsumeRecordsRequest()
            {
                MallId = mallId,
                EventBeginTime = startTime,
                EventEndTime = endTime,
                PageNum = 1,
                PageSize = 100,
            };
            //循环获取
            long readCount = 0;
            long totalCount = 0;
            var shopDic = new Dictionary<string, KeyValuePair<long, string>>() { { "", new KeyValuePair<long, string>(0, "S") } };
            do
            {
                List<IncentiveOrderDetail_BI> entitys = new List<IncentiveOrderDetail_BI>();
                var imsSendResponse = IMS.Client.ServiceClient.GetInstance.GetConsumeRecordsNoUserID(imsSendRequest);
                totalCount = imsSendResponse.totalCount;
                foreach (var item in imsSendResponse.list)
                {
                    readCount++;
                    if (item.PlanSelectedResources.Contains("coupon"))
                    {
                        //存在发券

                        if (item.EventRecords != null && item.EventRecords.Count > 0)
                        {
                            //消费金额倒序
                            item.EventRecords.Sort((a, b) =>
                            {
                                return b.PaymentAmount.CompareTo(a.PaymentAmount);
                            });

                            for (int i = 0; i < item.EventRecords.Count; i++)
                            {
                                if (!shopDic.ContainsKey(item.EventRecords[i].ShopName))
                                {
                                    //获取完整商户信息
                                    var shopInfoRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopListAsync(new Mall.Service.ContractModel.GetShopListRequest()
                                    {
                                        MallID = mallId,
                                        Keyword = item.EventRecords[i].ShopName,
                                    });
                                    if (shopInfoRes.Code != 1 || shopInfoRes.Data == null || shopInfoRes.Data.Count == 0)
                                    {
                                        //无商户信息，跳过
                                        continue;

                                        //shopDic.Add(item.EventRecords[i].ShopName, new KeyValuePair<long, string>(0, "S"));
                                    }
                                    else
                                    {
                                        var area = "";
                                        switch (shopInfoRes.Data[0].BlockName)
                                        {
                                            case "南区":
                                                area = "S";
                                                break;
                                            case "北区":
                                                area = "N";
                                                break;
                                            case "西区":
                                                area = "W";
                                                break;
                                            default:
                                                Mc.Util.LocalLog.GetInstance.LogInfo($"【{shopInfoRes.Data[0].ShopID}】的店铺信息不正确");
                                                continue;
                                                //default:
                                                //    //shopDic[ticketInfo.ShopID] = "未知";
                                                //    //如果没有区域信息，则按ShopID单双配置南北区，防止数据结构出现问题
                                                //    area = shopInfoRes.Data[0].ShopID % 2 == 0 ? "S" : "N";
                                                //    break;
                                        }
                                        shopDic.Add(item.EventRecords[i].ShopName, new KeyValuePair<long, string>(shopInfoRes.Data[0].ShopID, area));
                                    }
                                }

                                var entity = new IncentiveOrderDetail_BI()
                                {
                                    DetailID = $"{item.RefID}_{i + 1}",
                                    MallID = mallId,
                                    IBRID = item.PlanId,
                                    //IARID = order.IARID,
                                    //IARName = order.IARName,
                                    ShopID = shopDic[item.EventRecords[i].ShopName].Key,
                                    ShopName = item.EventRecords[i].ShopName,
                                    Area = shopDic[item.EventRecords[i].ShopName].Value,
                                    Money = item.EventRecords[i].PaymentAmount.ToDouble(),
                                    TradeTime = item.EventRecords[i].RealEventTime,
                                };

                                if (i == 0)
                                {
                                    entity.IARID = item.PlanId;
                                    entity.IARName = item.PlanName;
                                }
                                entitys.Add(entity);
                            }
                        }
                    }
                }
                result += await incentiveOrderDetailBIRepository.InsertList(mallId, entitys);
                imsSendRequest.PageNum++;

            }
            while (readCount < totalCount);
            return result;
        }

        /// <summary>
        /// 通过IMS达标信息匹配BI接口获得券信息，查询用户中心获得消费信息，写入MySQL的发券明细统计表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        public static async Task<long> BuildData4(long mallId, DateTime date)
        {
            long count = 0;
            DateTime startTime = date.Date;
            DateTime endTime = date.Date.AddDays(1).AddMilliseconds(-1);
            //获取配置的BIRequest,OtherData为IMS的PlanID
            var biRequestConfigs = await biRequestConfigRepository.GetListByMallID(mallId, "IMSSendCoupon_");
            if (biRequestConfigs == null || biRequestConfigs.Count == 0)
            {
                throw new NotSupportedException("为配置对应BI接口信息");
            }

            //多个营销规则，一个bi配置对应一个营销规则
            foreach (var biRequestConfig in biRequestConfigs)
            {
                long planId = 0L;
                long.TryParse(biRequestConfig.OtherData, out planId);
                var biRequest = new BIRequest()
                {
                    ProjectId = biRequestConfig.ProjectId,
                    Action = biRequestConfig.Action,
                    APIId = biRequestConfig.APIID,
                    StartDate = biRequestConfig.StartDate,
                    EndDate = biRequestConfig.EndDate,
                };
                var biResponse = await BIBusiness.BIAPI_New<IMSSendCouponItemModel, BIRequest>(biRequest);

                //对应的营销规则一个会员只能触发一次
                var biResponseDic = biResponse.ToDictionary(o => o._membercard_id_dim, o => o.coupon_id_dim);


                var imsRecordList = await marketingTaskRecordRepository.GetListAsync(o => o.MallID == mallId && o.PlanID == planId && o.Time >= startTime && o.Time <= endTime);

                foreach (var imsRecord in imsRecordList)
                {
                    var mallcardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                    {
                        MallID = mallId,
                        UserID = imsRecord.UserID
                    });
                    if (mallcardRes.Code != 1)
                    {
                        continue;
                    }

                    //匹配发券信息
                    if (!biResponseDic.ContainsKey(mallcardRes.Data.CardNo))
                    {
                        continue;
                    }

                    //获取券信息
                    var couponRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CouponByIDOrVCodeAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.CouponByIDOrVCodeParam()
                    {
                        MallID = mallId,
                        CouponID = biResponseDic[mallcardRes.Data.CardNo],
                    });

                    if (couponRes.Code != Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        continue;
                    }

                    //获取截至当前IMS计划触发时的所有消费记录
                    var consumeRes = await Mc.Consume.Service.Client.APIClient.GetInstance.GetConsumeListAsync(new Consume.Service.ContractModel.GetConsumeListRequest()
                    {
                        MallID = mallId,
                        UserID = imsRecord.UserID,
                        PageIndex = 1,
                        PageSize = 1000,
                        ConsumeStartTime = imsRecord.Time.Date,
                        ConsumeEndTime = imsRecord.Time,
                    });

                    if (consumeRes.Code != 1)
                    {
                        continue;
                    }

                    consumeRes.Data.consumeHistoryList.Sort((a, b) =>
                    {
                        return b.Amount.CompareTo(a.Amount);
                    });

                    //商户区域
                    var shopAreaDic = new Dictionary<long, string>();

                    //核券商户
                    if (couponRes.Data.UseState == CouponCenter.Enum.UseCouponState.Used)
                    {
                        if (!shopAreaDic.ContainsKey(couponRes.Data.OperatorShopID))
                        {
                            //获取完整商户信息
                            var shopInfoRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest()
                            {
                                MallID = mallId,
                                ShopID = couponRes.Data.OperatorShopID,
                            });
                            if (shopInfoRes.Code != 1 || shopInfoRes.Data == null)
                            {
                                //无商户信息，跳过
                                continue;
                            }
                            else
                            {
                                var area = "";
                                switch (shopInfoRes.Data.BlockName)
                                {
                                    case "南区":
                                        area = "S";
                                        break;
                                    case "北区":
                                        area = "N";
                                        break;
                                    case "西区":
                                        area = "W";
                                        break;
                                    default:
                                        Mc.Util.LocalLog.GetInstance.LogInfo($"【{couponRes.Data.OperatorShopID}】的店铺信息不正确");
                                        continue;
                                }
                                shopAreaDic.Add(couponRes.Data.OperatorShopID, area);
                            }
                        }
                    }

                    //写入mysql
                    var entitys = new List<TaikooLi_IMSCoupon>();
                    //券匹配最高金额的消费记录
                    for (int i = 0; i < consumeRes.Data.Count; i++)
                    {
                        var consume = consumeRes.Data.consumeHistoryList[i];

                        //消费商户
                        if (!shopAreaDic.ContainsKey(consume.ShopID))
                        {
                            //获取完整商户信息
                            var shopInfoRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest()
                            {
                                MallID = mallId,
                                ShopID = consume.ShopID,
                            });
                            if (shopInfoRes.Code != 1 || shopInfoRes.Data == null)
                            {
                                //无商户信息，跳过
                                continue;
                            }
                            else
                            {
                                var area = "";
                                switch (shopInfoRes.Data.BlockName)
                                {
                                    case "南区":
                                        area = "S";
                                        break;
                                    case "北区":
                                        area = "N";
                                        break;
                                    case "西区":
                                        area = "W";
                                        break;
                                    default:
                                        Mc.Util.LocalLog.GetInstance.LogInfo($"【{consume.ShopID}】的店铺信息不正确");
                                        continue;
                                }
                                shopAreaDic.Add(consume.ShopID, area);
                            }
                        }


                        var imsCoupon = new TaikooLi_IMSCoupon()
                        {
                            ID = $"{imsRecord.ID}_{(i + 1)}",
                            IMSID = imsRecord.ID,
                            MallID = imsRecord.MallID,
                            UID = imsRecord.UserID,
                            CardNo = mallcardRes.Data.CardNo,
                            Mobile = mallcardRes.Data.Mobile,
                            PlanID = imsRecord.PlanID,
                            CouponID = couponRes.Data.CouponID,
                            CouponName = couponRes.Data.Name,
                            Money = Convert.ToDecimal(consume.Amount),
                            TradeTime = consume.TradeTime.Value,
                            TradeID = consume.TradeID,
                            Bonus = consume.Bonus,
                        };
                        imsCoupon.ConsumeShopID = consume.ShopID;
                        imsCoupon.ConsumeShopName = consume.ShopName;
                        imsCoupon.ConsumeShopArea = shopAreaDic[consume.ShopID];
                        //第一条记录
                        if (i == 0)
                        {
                            imsCoupon.SendCoupon = true;
                            if (couponRes.Data.UseState == CouponCenter.Enum.UseCouponState.Used)
                            {
                                imsCoupon.UseShopID = couponRes.Data.OperatorShopID;
                                imsCoupon.UseShopName = couponRes.Data.OperatorShopName;
                                imsCoupon.UseShopArea = shopAreaDic[couponRes.Data.OperatorShopID];
                            }
                        }
                        entitys.Add(imsCoupon);
                    }
                    count += await taikooLi_IMSCouponRepository.InsertList(mallId, entitys);
                }
            }
            return count;
        }

        /// <summary>
        /// 不依赖IMS消息，直接通过BI数据构建消费发券记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        public static async Task<long> BuildData5(long mallId, DateTime date)
        {
            long count = 0;
            DateTime startTime = date.Date;
            DateTime endTime = date.Date.AddDays(1).AddMilliseconds(-1);
            //获取配置的BIRequest,OtherData为IMS的PlanID
            var biRequestConfigs = await biRequestConfigRepository.GetListByMallID(mallId, "IMSSendCoupon_");
            if (biRequestConfigs == null || biRequestConfigs.Count == 0)
            {
                //临时日志
                await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                {
                    MallID = 11124,
                    ConfigKey = "Debug_Msg,未配置对应BI接口信息",
                });
                //throw new NotSupportedException("未配置对应BI接口信息");
                return 0;
            }

            //多个营销规则，一个bi配置对应一个营销规则
            foreach (var biRequestConfig in biRequestConfigs)
            {
                //临时日志
                await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                {
                    MallID = 11124,
                    ConfigKey = "Debug_Msg," + Newtonsoft.Json.JsonConvert.SerializeObject(biRequestConfig),
                });
                long planId = 0L;
                long.TryParse(biRequestConfig.OtherData, out planId);
                var biRequest = new BIRequest()
                {
                    ProjectId = biRequestConfig.ProjectId,
                    Action = biRequestConfig.Action,
                    APIId = biRequestConfig.APIID,
                    StartDate = startTime.ToString("yyyy-MM-dd"),
                    EndDate = endTime.ToString("yyyy-MM-dd"),
                };
                var biResponse = await BIBusiness.BIAPI_New<IMSSendCouponItemModel, BIRequest>(biRequest);
                //临时日志
                await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                {
                    MallID = 11124,
                    ConfigKey = "Debug_Msg,biResponse," + Newtonsoft.Json.JsonConvert.SerializeObject(biResponse),
                });

                //var imsRecordList = await marketingTaskRecordRepository.GetListAsync(o => o.MallID == mallId && o.PlanID == planId && o.Time >= startTime && o.Time <= endTime);

#if DEBUG
                if (biRequestConfig.OtherData == "2318")
                {
                    biResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<List<IMSSendCouponItemModel>>("[{\"distinct_totalcount_21001\": 1,\"coupon_id_dim\": \"1451319\",\"coupon_name_extend_dim\": \"单商户核销券\",\"_membercard_id_dim\": \"CDH201912120001\"},{\"distinct_totalcount_21001\": 1,\"coupon_id_dim\": \"1451318\",\"coupon_name_extend_dim\": \"单商户核销券\",\"_membercard_id_dim\": \"2100003289\"},{\"distinct_totalcount_21001\": 1,\"coupon_id_dim\": \"1451313\",\"coupon_name_extend_dim\": \"单商户核销券\",\"_membercard_id_dim\": \"20180000000524\"}]");
                }
                //else if (biRequestConfig.OtherData == "2319")
                //{
                //    biResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<List<IMSSendCouponItemModel>>("[{\"distinct_totalcount_21001\": 1,\"coupon_id_dim\": \"1451315\",\"coupon_name_extend_dim\": \"20191230ABC\",\"_membercard_id_dim\": \"20180000000524\"}]");
                //}
#endif

                foreach (var sendCouponRecord in biResponse)
                {
                    var mallcardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                    {
                        MallID = mallId,
                        CardNO = sendCouponRecord._membercard_id_dim,
                    });

                    //临时日志
                    await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                    {
                        MallID = 11124,
                        ConfigKey = "Debug_Msg,mallcardRes," + Newtonsoft.Json.JsonConvert.SerializeObject(mallcardRes),
                    });

                    if (mallcardRes.Code != 1)
                    {
                        continue;
                    }

                    //获取券信息
                    var couponRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CouponByIDOrVCodeAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.CouponByIDOrVCodeParam()
                    {
                        MallID = mallId,
                        CouponID = sendCouponRecord.coupon_id_dim,
                    });

                    //临时日志
                    await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                    {
                        MallID = 11124,
                        ConfigKey = "Debug_Msg,couponRes," + Newtonsoft.Json.JsonConvert.SerializeObject(couponRes),
                    });

                    if (couponRes.Code != Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        continue;
                    }

                    var couponRes2 = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetListByIDOrVCodeAsync(new Coupon.API.ContractModel.DTO.V1.LifeCycle.GetListByIDOrVCodeParam()
                    {
                        MallID = mallId,
                        CVIID = sendCouponRecord.coupon_id_dim
                    });

                    //临时日志
                    await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                    {
                        MallID = 11124,
                        ConfigKey = "Debug_Msg,couponRes2," + Newtonsoft.Json.JsonConvert.SerializeObject(couponRes2),
                    });

                    if (couponRes2.Code != Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        continue;
                    }
                    DateTime couponSendTime = couponRes2.Data.GetListByIDOrVCodeList.Where(o => o.ChangeType == CouponCenter.Enum.CouponChangeType.Receive).Select(o => o.ChangeTime).FirstOrDefault();


                    //获取截至券发放前的所有消费记录
                    var consumeRes = await Mc.Consume.Service.Client.APIClient.GetInstance.GetConsumeListAsync(new Consume.Service.ContractModel.GetConsumeListRequest()
                    {
                        MallID = mallId,
                        UserID = mallcardRes.Data.UID,
                        PageIndex = 1,
                        PageSize = 1000,
                        ConsumeStartTime = couponSendTime.Date,
                        ConsumeEndTime = couponSendTime,
                    });

                    //临时日志
                    await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                    {
                        MallID = 11124,
                        ConfigKey = "Debug_Msg,consumeRes," + Newtonsoft.Json.JsonConvert.SerializeObject(consumeRes),
                    });

                    if (consumeRes.Code != 1)
                    {
                        continue;
                    }

                    consumeRes.Data.consumeHistoryList.Sort((a, b) =>
                    {
                        return b.Amount.CompareTo(a.Amount);
                    });

                    //商户区域
                    var shopAreaDic = new Dictionary<long, string>();

                    //核券商户
                    if (couponRes.Data.UseState == CouponCenter.Enum.UseCouponState.Used)
                    {
                        if (!shopAreaDic.ContainsKey(couponRes.Data.OperatorShopID))
                        {
                            //获取完整商户信息
                            var shopInfoRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest()
                            {
                                MallID = mallId,
                                ShopID = couponRes.Data.OperatorShopID,
                            });

                            //临时日志
                            await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                            {
                                MallID = 11124,
                                ConfigKey = "Debug_Msg,shopInfoRes," + Newtonsoft.Json.JsonConvert.SerializeObject(shopInfoRes),
                            });


                            if (shopInfoRes.Code != 1 || shopInfoRes.Data == null)
                            {
                                //无商户信息，跳过
                                continue;
                            }
                            else
                            {
                                var area = "";
                                switch (shopInfoRes.Data.BlockName)
                                {
                                    case "南区":
                                        area = "S";
                                        break;
                                    case "北区":
                                        area = "N";
                                        break;
                                    case "西区":
                                        area = "W";
                                        break;
                                    default:
                                        Mc.Util.LocalLog.GetInstance.LogInfo($"【{couponRes.Data.OperatorShopID}】的店铺信息不正确");
                                        continue;
                                }
                                shopAreaDic.Add(couponRes.Data.OperatorShopID, area);
                            }
                        }
                    }

                    //写入mysql
                    var entitys = new List<TaikooLi_IMSCoupon>();
                    //券匹配最高金额的消费记录
                    for (int i = 0; i < consumeRes.Data.Count; i++)
                    {
                        var consume = consumeRes.Data.consumeHistoryList[i];

                        //消费商户
                        if (!shopAreaDic.ContainsKey(consume.ShopID))
                        {
                            //获取完整商户信息
                            var shopInfoRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest()
                            {
                                MallID = mallId,
                                ShopID = consume.ShopID,
                            });

                            //临时日志
                            await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                            {
                                MallID = 11124,
                                ConfigKey = "Debug_Msg,shopInfoRes," + Newtonsoft.Json.JsonConvert.SerializeObject(shopInfoRes),
                            });

                            if (shopInfoRes.Code != 1 || shopInfoRes.Data == null)
                            {
                                //无商户信息，跳过
                                continue;
                            }
                            else
                            {
                                var area = "";
                                switch (shopInfoRes.Data.BlockName)
                                {
                                    case "南区":
                                        area = "S";
                                        break;
                                    case "北区":
                                        area = "N";
                                        break;
                                    case "西区":
                                        area = "W";
                                        break;
                                    default:
                                        Mc.Util.LocalLog.GetInstance.LogInfo($"【{consume.ShopID}】的店铺信息不正确");
                                        continue;
                                }
                                shopAreaDic.Add(consume.ShopID, area);
                            }
                        }


                        var imsCoupon = new TaikooLi_IMSCoupon()
                        {
                            ID = $"{couponRes.Data.CouponID}_{(i + 1)}",
                            MallID = mallId,
                            UID = mallcardRes.Data.UID,
                            CardNo = mallcardRes.Data.CardNo,
                            Mobile = mallcardRes.Data.Mobile,
                            PlanID = planId,
                            CouponID = couponRes.Data.CouponID,
                            CouponName = couponRes.Data.Name,
                            Money = Convert.ToDecimal(consume.Amount),
                            TradeTime = consume.TradeTime.Value,
                            TradeID = consume.TradeID,
                            Bonus = consume.Bonus,
                        };
                        imsCoupon.ConsumeShopID = consume.ShopID;
                        imsCoupon.ConsumeShopName = consume.ShopName;
                        imsCoupon.ConsumeShopArea = shopAreaDic[consume.ShopID];
                        //第一条记录
                        if (i == 0)
                        {
                            imsCoupon.SendCoupon = true;
                            if (couponRes.Data.UseState == CouponCenter.Enum.UseCouponState.Used)
                            {
                                imsCoupon.UseShopID = couponRes.Data.OperatorShopID;
                                imsCoupon.UseShopName = couponRes.Data.OperatorShopName;
                                imsCoupon.UseShopArea = shopAreaDic[couponRes.Data.OperatorShopID];
                            }
                        }
                        entitys.Add(imsCoupon);
                    }
                    count += await taikooLi_IMSCouponRepository.InsertList(mallId, entitys);
                }
            }
            return count;
        }

        /// <summary>
        /// 删除撤销核销券的统计数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public static async Task<int> BuildData6(long mallId, DateTime startTime, DateTime endTime)
        {
            int result = 0;
            //商户信息
            Dictionary<long, string> shopDic = new Dictionary<long, string>();
            //获取订单信息
            //分页获取
            int pageIndex = 1;
            int pageSize = 100;
            List<IncentiveOrder> orders;
            do
            {
                List<string> deleteIds = new List<string>();
                orders = await incentiveOrderRepository.GetListAsync(o => o.MallID == mallId && o.OrderState == 1 && o.UpdateTime >= startTime && o.UpdateTime < endTime, sortExp: o => o.UpdateTime, sortType: SortType.Ascending, limit: pageSize, skip: (pageIndex - 1) * pageSize);

                //查询券信息

                var couponRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponListByBusinessIDsAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponListByBusinessIDsParam()
                {
                    MallID = mallId,
                    BusinessIDList = orders.Select(o => o.OrderNumber).ToList()
                });

                if (couponRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                {
                    var couponDic = couponRes.Data.GetCouponListByBusinessIDsDic;
                    foreach (var order in orders)
                    {

                        if (order.SmallTicketList == null || order.SmallTicketList.Count == 0)
                        {
                            continue;
                        }
                        if (couponDic.ContainsKey(order.OrderNumber))
                        {
                            var coupons = couponDic[order.OrderNumber];

                            //存在已核销券
                            if (!coupons.Exists(o => o.UseState == CouponCenter.Enum.UseCouponState.Used))
                            {
                                for (int i = 0; i < order.SmallTicketList.Count; i++)
                                {
                                    deleteIds.Add($"{order.ID}_{i + 1}");
                                }
                            }
                        }
                    }
                    if (deleteIds.Count > 0)
                    {
                        await incentiveOrderDetailCouponRepository.DeleteListAsync(mallId, deleteIds);

                    }
                    result += deleteIds.Count;
                }
                pageIndex++;
            }
            while (orders.Count == pageSize);
            return result;
        }

        /// <summary>
        /// 撤销核销处理
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public static async Task CancelUse(long mallId)
        {

            var list = await couponCancelUseRecordRepository.GetListAsync(o => o.MallID == mallId);
            if (list != null && list.Count > 0)
            {
                foreach (var item in list)
                {
                    List<IncentiveOrder> incentiveOrders = new List<IncentiveOrder>();
                    //获取券信息
                    var couponLifeListRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetListByIDOrVCodeAsync(new Coupon.API.ContractModel.DTO.V1.LifeCycle.GetListByIDOrVCodeParam()
                    {
                        MallID = item.MallID,
                        CVIID = item.CouponID,
                    });
                    if (couponLifeListRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        var life = couponLifeListRes.Data.GetListByIDOrVCodeList.FirstOrDefault(o => o.ChangeType == CouponCenter.Enum.CouponChangeType.Receive);
                        var couponTime = life.ChangeTime;

                        var orders = await incentiveOrderRepository.GetListAsync(o => o.MallID == item.MallID && o.CreateTime >= couponTime.AddMinutes(-30) && o.CreateTime <= couponTime.AddMinutes(30));
                        foreach (var order in orders)
                        {
                            var coupons = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponListByBusinessIDsAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponListByBusinessIDsParam()
                            {
                                MallID = order.MallID,
                                UID = order.UserID,
                                BusinessIDList = new List<string>() { order.OrderNumber }
                            });
                            if (coupons.Code == Coupon.API.ClientCode.APIClientCode.Success)
                            {
                                foreach (var keyValuePair in coupons.Data.GetCouponListByBusinessIDsDic)
                                {
                                    if (keyValuePair.Value != null)
                                    {
                                        foreach (var coupon in keyValuePair.Value)
                                        {
                                            if (item.CouponID == coupon.CouponID)
                                            {
                                                item.BussinessID = order.OrderNumber;
                                                incentiveOrders.Add(order);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    if (incentiveOrders.Count > 0)
                    {
                        foreach (var order in incentiveOrders)
                        {
                            if (order != null && order.SmallTicketList != null && order.SmallTicketList.Count > 0)
                            {
                                List<string> detailIds = new List<string>();
                                for (int i = 0; i < order.SmallTicketList.Count; i++)
                                {
                                    detailIds.Add($"{order.ID}_{i + 1}");
                                }
                                await incentiveOrderDetailCouponRepository.DeleteListAsync(mallId, detailIds);
                                Mc.Util.LocalLog.GetInstance.LogInfo($"已处理券【{item.CouponID}】,三级ID【{item.BussinessID}】。");
                            }
                        }
                    }
                    else
                    {
                        Mc.Util.LocalLog.GetInstance.LogInfo($"已跳过券【{item.CouponID}】，未找到满赠订单。");
                    }
                }
                //删除已处理记录
                var ids = list.Select(p => p.ID).ToList();
                foreach (var id in ids)
                {
                    await couponCancelUseRecordRepository.DeleteOneAsync(o => o.MallID == mallId && o.ID == id);
                }
            }
        }
    }


}
