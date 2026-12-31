using Mc.Mall.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.HF.Staging;
using Mc.Mall.Service.ContractModel;
using Mc.MPUserIdentity.ContractModel;
using Mc.PayCenter.Protocol;
using MongoDB.Driver;
using Newtonsoft.Json;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using ShoppingMall.CMS.Business.DownLoad;
using ShoppingMall.CMS.Business.JDVOP;
//using CMS.Auth.ServiceModel;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.JD.JDProduct;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.CMS.Repository.MongoDB.Custom;
using ShoppingMall.CMS.Repository.Redis;
using ShoppingMall.ContractModel.ShoppingService.Refund;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom.YOD;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using ShoppingMall.General.GeneralService;
using ShoppingMall.General.Respository;
using ShoppingMall.Open.Repository;
using ShoppingMall.Open.Repository.Mongo;
using ShoppingMall.OpenEntity;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.ThirdParty.Service.Impl.HKECM.Response;
using ShoppingMall.ThirdParty.Service.Impl.HKECM.Service;
using ShoppingMall.ThirdParty.Service.Impl.JD;
using ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP;
using ShoppingMall.ThirdParty.Service.Impl.RMIS;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Service;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_AFSSale;
using ShoppingMall.ThirdParty.Service.Model.JD.JDOrder;
using ShoppingMall.Web.Util;
using ShoppingMall.Web.Util.Custom;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using MallConfig = ShoppingMall.Entity.MallConfig;
using ShoppingMall.ThirdParty.Service.Impl.XGCoupon.Service;
using ShoppingMall.CMS.Repository.MongoDB.Config;
using ShoppingMall.CMS.Business.Config;
using ShoppingMall.CMS.BusinessModel.Api.Response;
using ShoppingMall.Entity.Tiktok;
using ShoppingMall.CMS.Repository.MongoDB.JDCPT;
using ShoppingMall.Entity.JDCPT;
using ShoppingMall.General;
using Mc.PayCenter.Protocol.Std;
using Mc.HF.Staging.Client.Factories;
using ShoppingMall.CMS.Business.Utils;
using NPOI.XSSF.UserModel.Charts;
using System.Web;
using ShoppingMall.CMS.Business.Coupon;
using ShoppingMall.General.GeneralRepository;

namespace ShoppingMall.CMS.Business
{
    public class ReturnOrderBusiness
    {
        #region GetInstance

        private static Lazy<ReturnOrderBusiness> _instance = new Lazy<ReturnOrderBusiness>(() => new ReturnOrderBusiness());
        public static ReturnOrderBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储初始化
        /// <summary>
        /// 积分商城下载中心 导出任务表
        /// </summary>
        DownLoadTaskRepositoryAsync DownLoadTaskRep
        {
            get { return RepositoryContainer.Resolve<DownLoadTaskRepositoryAsync>(); }
        }

        MallConfigRepository MallConfigRep
        {
            get { return RepositoryContainer.Resolve<MallConfigRepository>(); }
        }

        OrderRecordedRepository OrderRecordedRep
        {
            get { return RepositoryContainer.Resolve<OrderRecordedRepository>(); }
        }

        AutoIncrementedRepository AutoIncrementedRep
        {
            get { return RepositoryContainer.Resolve<AutoIncrementedRepository>(); }
        }

        _AutoIncrementedRepository _AutoIncrementedRep
        {
            get { return RepositoryContainer.Resolve<_AutoIncrementedRepository>(); }
        }

        PostSalesTaskRepository PostSalesTaskRep { get { return RepositoryContainer.Resolve<PostSalesTaskRepository>(); } }

        PhotoRepository photoRep
        {
            get { return RepositoryContainer.Resolve<PhotoRepository>(); }
        }

        /// <summary>
        /// 第三方退款单关联关系表
        /// </summary>
        private Refund3TPMappingRepository Refund3TPMappingRep
        {
            get
            {
                return RepositoryContainer.Resolve<Refund3TPMappingRepository>();
            }
        }

        /// <summary>
        /// 优惠明细
        /// </summary>
        OrderPromotionDetailRepository orderPromotionDetailRep
        {
            get { return RepositoryContainer.Resolve<OrderPromotionDetailRepository>(); }
        }

        /// <summary>
        /// 交易分账仓储
        /// </summary>
        TradeRebateRepository TradeRebateRep
        {
            get { return RepositoryContainer.Resolve<TradeRebateRepository>(); }
        }

        /// <summary>
        /// 交易分账退还仓储
        /// </summary>
        TradeRebateReturnRepository TradeRebateReturnRep
        {
            get { return RepositoryContainer.Resolve<TradeRebateReturnRepository>(); }
        }

        /// <summary>
        /// 交易分账明细仓储
        /// </summary>
        OrderDetailRebateRepository OrderDetailRebateRep
        {
            get { return RepositoryContainer.Resolve<OrderDetailRebateRepository>(); }
        }

        /// <summary>
        /// 订单自提明细
        /// </summary>
        OrderDetailPickUpRepository orderPickUpDetailRep
        {
            get { return RepositoryContainer.Resolve<OrderDetailPickUpRepository>(); }
        }

        /// <summary>
        /// 消费积分任务
        /// </summary>
        ConsumeTaskRepository consumeTaskRep
        {
            get { return RepositoryContainer.Resolve<ConsumeTaskRepository>(); }
        }

        /// <summary>
        /// 退款记录表
        /// </summary>
        ReturnOrderRecordRepository returnOrderRecordRep
        {
            get { return RepositoryContainer.Resolve<ReturnOrderRecordRepository>(); }
        }

        /// <summary>
        /// redis仓储
        /// </summary>
        ShoppingCMSRepository_Redis rep_Redis => RepositoryContainer.Resolve<ShoppingCMSRepository_Redis>();
        /// <summary>
        /// 商户地址库
        /// </summary>
        ShopAddressRepository shopAddressRep
        {
            get { return RepositoryContainer.Resolve<ShopAddressRepository>(); }
        }

        /// <summary>
        /// 退款退货时商家收货地址
        /// </summary>
        ReturnAddressRepository returnAddressRep
        {
            get { return RepositoryContainer.Resolve<ReturnAddressRepository>(); }
        }

        /// <summary>
        /// 退款拓展表
        /// </summary>
        ReturnOrderExpandRepository returnOrderExpandRep => RepositoryContainer.Resolve<ReturnOrderExpandRepository>();

        /// <summary>
        /// 售后单自动驳回任务
        /// </summary>
        RefundAutoRejectTaskRepository refundAutoRejectTaskRepository => RepositoryContainer.Resolve<RefundAutoRejectTaskRepository>();

        /// <summary>
        /// 自提记录
        /// </summary>
        DeliveryLogsRepository deliveryLogsRep => RepositoryContainer.Resolve<DeliveryLogsRepository>();

        ShopShowConfigRepository shopShowConfigRep => RepositoryContainer.Resolve<ShopShowConfigRepository>();

        /// <summary>
        /// 定制单
        /// </summary>
        CustomOrderRepository customOrderRep => RepositoryContainer.Resolve<CustomOrderRepository>();

        /// <summary>
        /// 定制单明细
        /// </summary>
        CustomOrderDetailRepository customOrderDetailRep => RepositoryContainer.Resolve<CustomOrderDetailRepository>();

        /// <summary>
        /// 订单拓展表
        /// </summary>
        OrderExpandRepository orderExpandRep => RepositoryContainer.Resolve<OrderExpandRepository>();
        CouponOrderThawTaskRepository couponOrderThawTaskRep => RepositoryContainer.Resolve<CouponOrderThawTaskRepository>();

        DrpSubAccountRepository drpSubAccountRep => RepositoryContainer.Resolve<DrpSubAccountRepository>();

        /// <summary>
        /// 第三方订单匹配关系
        /// </summary>
        OrderSkuMappingRepository orderSkuMappingRep
        {
            get { return RepositoryContainer.Resolve<OrderSkuMappingRepository>(); }
        }

        private static TradeRebateRepository tradeRebateRep => RepositoryContainer.Resolve<TradeRebateRepository>();

        private static TradeRebateThawTaskRepository thawTaskRep => RepositoryContainer.Resolve<TradeRebateThawTaskRepository>();

        private OrderDetailExpandRepository orderDetailExpandRep => RepositoryContainer.Resolve<OrderDetailExpandRepository>();

        CouponOrderDetailRepository couponOrderDetailRep => RepositoryContainer.Resolve<CouponOrderDetailRepository>();
        private XGCouponDetailRepository xGCouponDetailRep => RepositoryContainer.Resolve<XGCouponDetailRepository>();

        TiktokAppletRefundRepository tiktokAppletRefundRep => RepositoryContainer.Resolve<TiktokAppletRefundRepository>();


        private JDCPTReturnAddressTaskRepository jdcptReturnAddressTaskRep => RepositoryContainer.Resolve<JDCPTReturnAddressTaskRepository>();

        private GeneralBrokerageShareTaskRepository generalBrokerageShareTaskRep => RepositoryContainer.Resolve<GeneralBrokerageShareTaskRepository>();

        private TiktokAppletConfigRepository tiktokAppletConfigRep => RepositoryContainer.Resolve<TiktokAppletConfigRepository>();
        #endregion

        /// <summary>
        /// 退单列表查询
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public Result<ReturnOrderDomain> Search(ReturnOrderSearch search, bool isExport, CMSUserSModel currentCMSUser)
        {
            using (var context = new OrderUnitOfWork())
            {
                Result<ReturnOrderDomain> result = new Result<ReturnOrderDomain>()
                {
                    Data = new ReturnOrderDomain()
                };
                var authRes = MallConfigBusiness.GetInstance.GetAccountAuthShopIdList(currentCMSUser, search.MallID, Enum.Config.BusinessModule.OrderModule);

                //无权限
                if (authRes.Code != CodeEnum.Success)
                {
                    return result;
                }
                //无授权
                if (authRes.Data != null && authRes.Data.Count == 0)
                {
                    return result;
                }
                search.ShopIDList = authRes.Data;

                try
                {
                    IQueryable<ReturnOrder> query = GetReturnOrderQueryable(search, context);
                    //if (search.Platform == 2)
                    //{
                    //    query = SortBuilder.OrderBy<ReturnOrder>(query, "UpdateTime", "desc");
                    //}
                    //else
                    //{
                    //    query = SortBuilder.OrderBy<ReturnOrder>(query, "CreateTime", "");
                    //}
                    query = query.OrderByDescending(x => x.CreateTime);
                    var skip = (search.PageIndex - 1) * search.PageSize;
                    var entitys = query.Skip(skip).Take(search.PageSize).ToList();

                    var ReturnOrders = entitys;
                    if (entitys.Count == 0)
                    {
                        result.Data.ReturnOrderCount = query.Count();
                        return result;
                    }
                    var orderIds = entitys.Select(r => r.OrderID).ToList();
                    var returnOrderDetailIds = entitys.Select(r => r.ReturnOrderDetailID).ToList();
                    var orders = context.OrderRep.GetList(A => orderIds.Contains(A.ID), readPreference: EntityFramework.Repository.ReadPreference.Secondary);
                    var ordersDic = orders.ToDictionary(x => x.ID);

                    //支持退单老逻辑获取退款单明细
                    var orderDetailsList = context.OrderDetailRep.GetList(r => orderIds.Contains(r.OrderID) && r.OrderMode == OrderMode.Order, readPreference: EntityFramework.Repository.ReadPreference.Secondary).ToList();
                    var orderDetails = orderDetailsList.GroupBy(x => x.OrderID).ToDictionary(x => x.Key);

                    //新逻辑 获取退款单明细
                    var orderDetailsReturnList = context.OrderDetailRep.GetList(r => returnOrderDetailIds.Contains(r.ID) && r.OrderMode == OrderMode.ReplenishOrder, readPreference: EntityFramework.Repository.ReadPreference.Secondary).ToList();
                    var orderDetailsReturn = orderDetailsReturnList.GroupBy(x => x.ID).ToDictionary(x => x.Key);

                    #region 获取商场及商户信息

                    Dictionary<long, List<long>> orderGroupByMalls = new Dictionary<long, List<long>>();
                    entitys.GroupBy(A => A.MallID).ForEach(x =>
                    {
                        orderGroupByMalls.Add(x.Key, x.Select(s => s.ShopID).ToList());
                    });

                    result.Data.Shops = MallShopBusiness.GetInstance.GetShopForReturnOrder(orderGroupByMalls);

                    #endregion

                    #region 公共商品库逻辑块
                    if (search.IsPCL == 1)
                    {
                        var orderDetailSelected = new List<OrderDetail>();
                        orderDetailSelected.AddRange(orderDetailsList);
                        orderDetailSelected.AddRange(orderDetailsReturnList);

                        var productIds = orderDetailSelected.Select(x => x.ProductID).ToList();
                        var protucts = context.ProductRep.GetList(x => productIds.Contains(x.ID), readPreference: EntityFramework.Repository.ReadPreference.Secondary);
                        var productDic = protucts.ToDictionary(x => x.ID);

                        var channelIds = protucts.Select(x => x.ChannelID).ToList();
                        var channels = context.ProductChannelRep.GetList(x => channelIds.Contains(x.ID), readPreference: EntityFramework.Repository.ReadPreference.Secondary);
                        var channelDic = channels.ToDictionary(x => x.ID);

                        foreach (var orderdetail in orderDetailSelected)
                        {
                            var product = productDic.ContainsKey(orderdetail.ProductID) ? productDic[orderdetail.ProductID] : null;

                            var channel = product != null && channelDic.ContainsKey(product.ChannelID) ? channelDic[product.ChannelID] : null;

                            result.Data.OrderDetailChannel.Add(orderdetail.ID, channel != null ? channel.Name : "");
                        }
                    }
                    #endregion

                    var orderDetail_Ids = ReturnOrders.Select(x => x.OrderDetailID).ToList();

                    var orderPickUpDetails = orderPickUpDetailRep.GetList(x => orderIds.Contains(x.OrderID) && orderDetail_Ids.Contains(x.OrderDetailID));

                    var deliveryLogs = deliveryLogsRep.GetList(x => orderIds.Contains(x.OrderID) && orderDetail_Ids.Contains(x.OrderDetailID));

                    var returnOrderIds = ReturnOrders.Select(o => o.ID).ToList();
                    var returnOrderPromtionDetail = orderPromotionDetailRep.GetList(o => returnOrderIds.Contains(o.ReturnOrderID) && o.Type == OrderPromotionDetailType.OrderBack);
                    var orderOrderPromotionList = GetReturnOrderPromotionDetail(returnOrderPromtionDetail);
                    var orderOrderPromotionDic = orderOrderPromotionList.GroupBy(x => x.ReturnOrderId).ToDictionary(x => x.Key);
                    var returnOrderExpands = returnOrderExpandRep.GetList(x => returnOrderIds.Contains(x.ReturnOrderId));

                    //获取退单对应的商家回寄地址
                    List<ReturnAddress> returnAddressList = returnAddressRep.GetListByReturnOrders(returnOrderIds);

                    var returnOrderRoot = new ReturnOrderRoot();
                    foreach (var returnOrder in ReturnOrders)
                    {
                        returnOrderRoot = new ReturnOrderRoot();

                        returnOrderRoot.ReturnOrder = returnOrder;
                        returnOrderRoot.Order = ordersDic[returnOrder.OrderID];
                        returnOrderRoot.Order.DesensitizeFilter(currentCMSUser, isExport: isExport, isMc: search.Platform == 2);
                        returnOrderRoot.OrderDetailInfo = orderDetailsList.FirstOrDefault(x => x.ID == returnOrder.OrderDetailID) ?? new OrderDetail();
                        if (returnOrder.ReturnOrderDetailID > 0)
                        {
                            returnOrderRoot.OrderDetails = orderDetailsReturn[returnOrder.ReturnOrderDetailID].ToList();
                            var orderDetailIds = returnOrderRoot.OrderDetails.Select(x => x.ID).ToList();
                            returnOrderRoot.OrderDetailPickUp = orderPickUpDetails.FirstOrDefault(x => x.OrderID == returnOrder.OrderID && returnOrder.OrderDetailID == x.OrderDetailID) ?? new OrderDetailPickUp();
                            returnOrderRoot.DeliveryLogs = deliveryLogs.Where(x => x.OrderID == returnOrder.OrderID && returnOrder.OrderDetailID == x.OrderDetailID).OrderByDescending(x => x.OperationTime).ToList();
                        }
                        else//支持老退单逻辑展示
                        {
                            returnOrderRoot.OrderDetails = orderDetails[returnOrder.OrderID].ToList();
                        }

                        //退款优惠
                        returnOrderRoot.PromotionItems = orderOrderPromotionDic.ContainsKey(returnOrder.ID) ? orderOrderPromotionDic[returnOrder.ID].ToList() : new List<PromotionItemModel>();
                        returnOrderRoot.AutoRefund = returnOrderExpands.FirstOrDefault(x => x.ReturnOrderId == returnOrder.ID)?.AutoRefund ?? false;
                        result.Data.ReturnOrderRoot.Add(returnOrderRoot);

                        //退单对应的商家回寄地址
                        ReturnAddress returnAddress = returnAddressList.FirstOrDefault(x => x.ReturnOrderID == returnOrder.ID);
                        if (returnAddress != null)
                        {
                            returnOrderRoot.ReturnAddressDetail = UserInfoUtil.GetDetailAddressAndMobile(returnAddress);
                        }
                    }

                    result.Data.ReturnOrderCount = query.Count();

                    #region 获取订单购买商品对应的默认图片
                    if (orderDetailsList != null && orderDetailsList.Any() && isExport == false)
                    {
                        var ids = orderDetailsList.Select(x => x.ProductID).ToList();

                        result.Data.PhotoUrls = this.photoRep.GetList(r => ids.Contains(r.RID) && r.Type == ShoppingMall.Enum.PhotoType.ProductPhoto && r.IsDefault == true);
                    }
                    #endregion
                }
                catch (Exception ex)
                {
                    result.SetException(ex);
                }

                return result;
            }
        }

        // <summary>
        /// 获取退单的queryaale
        /// </summary>
        /// <param name="search"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        private IQueryable<ReturnOrder> GetReturnOrderQueryable(ReturnOrderSearch search, OrderUnitOfWork context)
        {
            var predicate = GetSearchWhere(search, context);
            var returnQuery = context.ReturnOrderRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(predicate);

            if (search.MallID > 0)
            {
                var predicate1 = GetSearchWhere(search, context, true);
                var returnQuery1 = context.ReturnOrderRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(predicate1);
                returnQuery = returnQuery.Concat(returnQuery1);
            }
            var orderPerdicate = GetOrderPerdicate(search, context);
            var query = from a in returnQuery
                        join b in context.OrderRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(orderPerdicate)
                        on a.OrderID equals b.ID
                        select a;
            return query;
        }

        /// <summary>
        /// 订单筛选条件
        /// </summary>
        /// <param name="search"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        private Expression<Func<Order, bool>> GetOrderPerdicate(ReturnOrderSearch search, OrderUnitOfWork context)
        {
            var predicate = PredicateBuilder.True<Order>().And(r => r.Status == Status.Normal && r.OrderProcessState == (OrderProcessState.Processed | OrderProcessState.Succes));
            //if (search.ShopID > 0)
            //{
            //    //predicate = predicate.And(r => r.ShopID == search.ShopID || r.SourceShopID == search.ShopID).And(x => x.MallID == search.MallID || x.SourceMallID == search.MallID);
            //    predicate = predicate.And(r => r.ShopID == search.ShopID).And(x => x.MallID == search.MallID);
            //}
            //if (search.MallID > 0)
            //{
            //    predicate = predicate.And(r => r.MallID == search.MallID || r.SourceMallID == search.MallID);
            //}
            long.TryParse(search.SearchWords, out long searchUID);
            if (searchUID > 0)
            {
                predicate = predicate.And(r => r.UID == searchUID);
            }
            else if (!string.IsNullOrWhiteSpace(search.SearchWords))
            {
                predicate = predicate.And(r => r.Mobile == search.SearchWords);
            }
            var payTypePredicate = OrderBusiness.GetInstance.UpdatePayTypePredicate(predicate, search.OwnPayType);
            if (payTypePredicate != null && payTypePredicate.Item1)
            {
                predicate = payTypePredicate.Item2;
            }
            return predicate;
        }


        /// <summary>
        /// 退款列表优惠信息
        /// </summary>
        /// <param name="orderPromotionDetails"></param>
        /// <returns></returns>
        private List<PromotionItemModel> GetReturnOrderPromotionDetail(List<OrderPromotionDetail> orderPromotionDetails)
        {
            var query = new List<PromotionItemModel>();
            foreach (var item in orderPromotionDetails)
            {

                item.PromotionItems?.ForEach(x =>
                {
                    var PromotionCatetory = OrderBusiness.GetInstance.GetPromotionCatetory(x.Type);
                    query.Add(new PromotionItemModel
                    {

                        OrderDetailId = item.OrderDetailId,
                        OrderId = item.OrderID,
                        ReturnOrderId = item.ReturnOrderID,
                        PromotionPrice = x.BackPromotionPrice,
                        PromotionType = PromotionCatetory,
                        PromotionName = PromotionCatetory.GetDescription(),
                        PromotionPoints = x.BackPromotionPoints,
                    });
                });

            }
            var res = from q in query
                      group q by new { q.ReturnOrderId, q.PromotionType } into gp
                      select new PromotionItemModel
                      {
                          OrderId = gp.Select(o => o.OrderId).FirstOrDefault(),
                          ReturnOrderId = gp.Key.ReturnOrderId,
                          OrderDetailId = gp.Select(o => o.OrderDetailId).FirstOrDefault(),
                          PromotionType = gp.Key.PromotionType,
                          PromotionPrice = gp.Sum(o => o.PromotionPrice),
                          PromotionName = gp.Select(o => o.PromotionName).FirstOrDefault(),
                          PromotionPoints = gp.Sum(o => o.PromotionPoints)
                      };


            return res.ToList();
        }

        /// <summary>
        /// 退单列表数量查询
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public Result<int> SearchCount(ReturnOrderSearch search, CMSUserSModel currentCMSUser)
        {
            Result<int> result = new Result<int>();
            var authRes = MallConfigBusiness.GetInstance.GetAccountAuthShopIdList(currentCMSUser, search.MallID, Enum.Config.BusinessModule.OrderModule);

            //无权限
            if (authRes.Code != CodeEnum.Success)
            {
                return result;
            }
            //无授权
            if (authRes.Data != null && authRes.Data.Count == 0)
            {
                return result;
            }
            search.ShopIDList = authRes.Data;
            using (var context = new OrderUnitOfWork())
            {
                var query = GetReturnOrderQueryable(search, context);
                result.Data = query.Count();
            }

            return result;
        }

        #region 退款订单导出
        /// <summary>
        /// 退款订单导出 - 添加异步导出任务
        /// </summary>
        /// <param name="search"></param>
        /// <param name="user"></param>
        /// <param name="search_Minute"></param>
        /// <returns></returns>
        public async Task<Result> OrderExportTask(ReturnOrderSearch search, CMSUserSModel user, int search_Minute)
        {
            Result result = new Result();
            var authRes = MallConfigBusiness.GetInstance.GetAccountAuthShopIdList(user, search.MallID, Enum.Config.BusinessModule.OrderModule);

            //无权限
            if (authRes.Code != CodeEnum.Success)
            {
                return Result.Error(CodeEnum.PermissionDenied, "无权限");
            }
            //无授权
            if (authRes.Data != null && authRes.Data.Count == 0)
            {
                return Result.Error(CodeEnum.Error, "暂无数据，无法导出");
            }
            search.ShopIDList = authRes.Data;


            //创建一条导出任务
            var downloadType = DownLoadrHelper.GetDownLoadType(search.IsGroup, 2);

            #region 刚刚是否已经导出过
            bool exportFlag = await DownLoadBusiness.GetInstance.GetByTimeSlot(user.ID, DownLoadBusiness.GetInstance.GetDownLoadTaskFilterExp(search), search_Minute, downloadType);
            if (exportFlag)
            {
                result.SetError(search_Minute + "分钟内已导出过");
                return result;
            }
            #endregion

            //添加一条排队中的导出任务
            await DownLoadBusiness.GetInstance.CreateDownLoadTask(search.MallID, search.ShopID, user.ID, user.Name, downloadType, DownLoadStatus.Queue, search, groupID: search.GroupID);

            return new Result() { Code = CodeEnum.Success, Message = "请等待一段时间后去下载页面下载" };
        }

        /// <summary>
        /// 退款订单导出 - 导出excel
        /// </summary>
        /// <param name="search"></param>
        /// <param name="user"></param>
        /// <param name="exportMaxCount"></param>
        /// <param name="uploadUrl"></param>
        /// <param name="uploadBaseKey"></param>
        /// <returns></returns>
        public async Task<Result> OrderExportExcel(DownLoadTask exportExcel)
        {
            Result result = new Result();

            DateTime nowTime = DateTime.Now;

            ReturnOrderSearch search = Newtonsoft.Json.JsonConvert.DeserializeObject<ReturnOrderSearch>(exportExcel.FilterExp);

            #region 获取需要导出的数量
            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/returnorder/" + exportExcel.UID + "/" + Guid.NewGuid().ToString("N") + "/";
            try
            {
                var cmsUser = Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.GetCmsUserByID(exportExcel.UID);
                using (var work = new OrderUnitOfWork())
                {

                    #region 获取需要导出的数据总数量

                    var query = GetReturnOrderQueryable(search, work);

                    int totalCount = query.Count();

                    if (totalCount <= 0)
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = "暂无数据，无法导出Excel";
                        await DownLoadTaskRep.ExportFail(exportExcel.ID, result.Message, exportExcel.DownLoadType);
                        return result;
                    }

                    #endregion


                    //文件名动态生成，
                    string fileName = string.Empty;

                    #region 按批次循环导出
                    int batchCount = (int)totalCount / BusinessConfig.Export_MaxCount + 1;

                    for (int i = 0; i < batchCount; i++)
                    {
                        fileName = string.Format("{0}-[{1}].xls", nowTime.ToString("yyyyMMddHHmmss"), i);

                        search.PageIndex = i + 1;
                        search.PageSize = BusinessConfig.Export_MaxCount;

                        var searchResult = this.Search(search, true, cmsUser);

                        if (searchResult.Code != CodeEnum.Success)
                        {
                            throw new Exception("获取订单数据异常");
                        }

                        if (searchResult == null || searchResult.Data.ReturnOrderCount == 0)
                        {
                            continue;
                        }

                        OrderToExcel(searchResult, tempFilePath, fileName);
                    }
                    //将生成的多个文件打包成一个压缩包并上传到文件服务器上
                    var downloadUrl = DownLoadBusiness.GetInstance.ZipAndUpload(exportExcel.UID, tempFilePath, BusinessConfig.UploadUrl, BusinessConfig.UploadBaseKey, nowTime, "returnorder");

                    //将导出任务置为成功
                    await DownLoadTaskRep.ExportSuccess(exportExcel.ID, downloadUrl, exportExcel.DownLoadType);

                    //删除临时目录
                    Core.FileUtil.Delete(tempFilePath);
                    #endregion
                }
            }
            catch (Exception ex)
            {
                //将导出任务置为失败
                await DownLoadTaskRep.ExportFail(exportExcel.ID, ex.Message.ToString(), exportExcel.DownLoadType);
                result.SetException(ex);
                //删除临时目录
                Core.FileUtil.Delete(tempFilePath);
                return result;
            }
            #endregion

            return result;
        }


        private Expression<Func<ReturnOrder, bool>> GetSearchWhere(ReturnOrderSearch search, OrderUnitOfWork work, bool isSource = false)
        {
            var predicate = PredicateBuilder.True<ReturnOrder>();
            predicate = predicate.And(r => r.Status == Status.Normal);
            //var predicate_returnOrderDetail = PredicateBuilder.True<OrderDetail>();
            //predicate_returnOrderDetail = predicate_returnOrderDetail.And(r => r.Status == Status.Normal);
            //long.TryParse(search.SearchWords, out long searchUID);
            //List<long> userIDs = new List<long>();
            //if (searchUID > 0)
            //{
            //    userIDs.Add(searchUID);
            //}
            //if (!string.IsNullOrWhiteSpace(search.SearchWords))
            //{
            //    search.SearchWords = search.SearchWords.Trim();
            //    userIDs = work.OrderRep.GetList(x => x.Mobile == search.SearchWords).Select(x => x.UID).Distinct().ToList();
            //    if (userIDs.Count == 0)
            //    {
            //        userIDs.Add(0L);
            //    }
            //}
            //if (userIDs.Count > 0)
            //{
            //    predicate = predicate.And(r => userIDs.Contains(r.UID));
            //}
            if (search.GroupID > 0)
            {
                predicate = predicate.And(r => r.GroupID == search.GroupID);
            }
            else if (search.ShopID > 0)
            {
                //predicate = predicate.And(r => r.ShopID == search.ShopID || r.SourceShopID == search.ShopID);
                if (isSource)
                {
                    predicate = predicate.And(r => r.SourceShopID == search.ShopID);
                }
                else
                {
                    predicate = predicate.And(r => r.ShopID == search.ShopID);
                }
                //predicate_returnOrderDetail = predicate_returnOrderDetail.And(r => r.ShopID == search.ShopID || r.SourceShopID == search.ShopID);
                //predicate_returnOrderDetail = predicate_returnOrderDetail.And(r => r.ShopID == search.ShopID);
            }
            else if (search.MallID > 0)
            {
                List<long> mallids = new List<long> { search.MallID };
                if (search.IsGroup)
                {
                    var malls = Mc.Mall.Client.APIClient.GetInstance.GetGroupMallList(new GetGroupMallRequest { MallID = search.MallID }).GetAwaiter().GetResult();
                    if (malls.Code == 1)
                    {
                        mallids = malls.Data.List.Select(o => o.MallID).ToList();
                    }
                    else
                    {
                        throw new Exception("获取集团下的商场出错");
                    }
                }
                //predicate = predicate.And(r => mallids.Contains(r.MallID) || r.SourceMallID == search.MallID);
                predicate = predicate.And(r => mallids.Contains(r.MallID));
                if (isSource)
                {
                    predicate = predicate.And(r => r.SourceMallID == search.MallID);
                }
                else
                {
                    predicate = predicate.And(r => mallids.Contains(r.MallID));
                }
                //predicate_returnOrderDetail = predicate_returnOrderDetail.And(r => mallids.Contains(r.MallID) || mallids.Contains(r.SourceShopID));
                //predicate_returnOrderDetail = predicate_returnOrderDetail.And(r => mallids.Contains(r.MallID));
            }



            if (!string.IsNullOrWhiteSpace(search.OrderNo))
            {
                predicate = predicate.And(r => r.OrderNo == search.OrderNo);
            }

            #region 关键字查询
            if (!string.IsNullOrWhiteSpace(search.Keyword))
            {
                //predicate_returnOrderDetail = predicate_returnOrderDetail.And(r => r.OrderMode == OrderMode.ReplenishOrder && r.ProductName.Contains(search.Keyword));
                //订单编号查询
                if (search.Keyword.IndexOf("smo") == 0)
                {
                    predicate = predicate.And(r => r.OrderNo == search.Keyword);
                }
                //else //可能是商品名称查询
                //{
                //    var orderIDs = work.OrderDetailRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(predicate_returnOrderDetail).Select(r => r.OrderID).ToList();
                //    predicate = predicate.And(r => orderIDs.Contains(r.OrderID) || r.OrderNo == search.Keyword);
                //}
            }
            #endregion

            #region 退款状态查询
            if (search.ReturnOrderStatus > 0)
            {
                //已完成（包含退款完成和退款驳回）
                if (search.ReturnOrderStatus == 97)
                {
                    predicate = predicate.And(r => r.ReturnOrderStatus == ReturnOrderStatus.Returned || r.ReturnOrderStatus == ReturnOrderStatus.Reject);
                }
                else if (search.ReturnOrderStatus == 6 && search.Platform == 2)
                { //猫管家 查询处理中的订单 传的是6审核通过(7退货中、5退货失败 、3打款中 也是在处理中的状态)
                    predicate = predicate.And(r => r.ReturnOrderStatus == ReturnOrderStatus.Approved || r.ReturnOrderStatus == ReturnOrderStatus.Delivering || r.ReturnOrderStatus == ReturnOrderStatus.ReturnFail || r.ReturnOrderStatus == ReturnOrderStatus.WaitReturn);
                }
                else
                {
                    var status = (ReturnOrderStatus)search.ReturnOrderStatus;
                    predicate = predicate.And(r => r.ReturnOrderStatus == status);
                }
            }
            #endregion

            if (search.StartTime.HasValue)
            {
                predicate = predicate.And(r => r.CreateTime >= search.StartTime.Value);
            }
            if (search.EndTime.HasValue)
            {
                var time = search.EndTime.Value.AddDays(1).AddSeconds(-1);
                predicate = predicate.And(r => r.CreateTime <= time);
            }

            #region 退款完成时间
            if (search.ReturnedTimeStart.HasValue)
            {
                predicate = predicate.And(r => r.ReturnedTime >= search.ReturnedTimeStart.Value);
            }
            if (search.ReturnedTimeEnd.HasValue)
            {
                var time = search.ReturnedTimeEnd.Value.AddDays(1).AddSeconds(-1);
                predicate = predicate.And(r => r.ReturnedTime <= time);
            }
            #endregion

            #region 订单层级类别
            if (search.OrderLevel > 0 && search.GroupID == 0)
            {
                switch (search.OrderLevel)
                {
                    case 1: //公共库商品订单
                        predicate = predicate.And(r => r.ShopID == BusinessConfig.VirtulShopID);
                        break;
                    case 2: //商场自建商品订单
                        predicate = predicate.And(r => r.ShopID != BusinessConfig.VirtulShopID);
                        break;
                }
            }
            else if (search.OrderLevel > 0 && search.GroupID > 0)
            {
                switch (search.OrderLevel)
                {
                    case 1: //集团自建商品订单
                        predicate = predicate.And(r => r.SourceMallID == 0);
                        break;
                    case 2: //商场同步商品订单
                        predicate = predicate.And(r => r.SourceMallID > 0 && r.SourceShopID > 0);
                        break;
                }
            }
            #endregion

            if (search.ShopIDList != null)
            {
                predicate = predicate.And(r => search.ShopIDList.Contains(r.ShopID));
            }
            return predicate;
        }

        private void OrderToExcel(Result<ReturnOrderDomain> result, string path, string fileName, string tableName = "Sheet1")
        {

            var workbook = new HSSFWorkbook();
            ISheet worksheet = workbook.CreateSheet();

            #region 设置Excel表格标题
            IRow headerRow = worksheet.CreateRow(0);
            headerRow.CreateCell(0).SetCellValue("订单编号");
            headerRow.CreateCell(1).SetCellValue("第三方退款单号");
            headerRow.CreateCell(2).SetCellValue("商场名称");
            headerRow.CreateCell(3).SetCellValue("商户名称");
            headerRow.CreateCell(4).SetCellValue("收货方式");
            headerRow.CreateCell(5).SetCellValue("支付方式");
            headerRow.CreateCell(6).SetCellValue("储值卡退款金额（元）");
            headerRow.CreateCell(7).SetCellValue("退款金额（元）");
            headerRow.CreateCell(8).SetCellValue("退款积分");
            headerRow.CreateCell(9).SetCellValue("退款原因");
            headerRow.CreateCell(10).SetCellValue("退款说明");
            headerRow.CreateCell(11).SetCellValue("申请时间");
            headerRow.CreateCell(12).SetCellValue("审核时间");
            headerRow.CreateCell(13).SetCellValue("完成时间");
            headerRow.CreateCell(14).SetCellValue("订单状态");
            headerRow.CreateCell(15).SetCellValue("退款状态");
            headerRow.CreateCell(16).SetCellValue("驳回/失败原因");
            headerRow.CreateCell(17).SetCellValue("收货人信息");
            headerRow.CreateCell(18).SetCellValue("自提商品核销");

            #endregion

            var index = 1;

            foreach (var orderRoot in result.Data.ReturnOrderRoot)
            {
                var dataRow = worksheet.CreateRow(index);

                try
                {
                    dataRow.CreateCell(0).SetCellValue(orderRoot.Order.OrderNo);
                    dataRow.CreateCell(1).SetCellValue(orderRoot.ReturnOrder?.TransactionId);

                    var shop = result.Data.Shops.FirstOrDefault(A => A.ShopID == orderRoot.OrderDetails.FirstOrDefault().ShopID && A.MallID == orderRoot.Order.MallID);
                    dataRow.CreateCell(2).SetCellValue(shop?.MallName);
                    dataRow.CreateCell(3).SetCellValue(shop?.ShopName);
                    dataRow.CreateCell(4).SetCellValue(orderRoot.Order.DeliverType.GetDescription());
                    dataRow.CreateCell(5).SetCellValue(getPayDesc(orderRoot));
                    if (orderRoot.Order.PayType == PayType.XinHeValueCard)
                    {
                        dataRow.CreateCell(6).SetCellValue(orderRoot.ReturnOrder.ReturnAmount.ToString("F2"));
                    }
                    else
                    {
                        dataRow.CreateCell(6).SetCellValue("");
                    }

                    dataRow.CreateCell(7).SetCellValue(orderRoot.ReturnOrder.ReturnAmount.ToString("F2"));
                    dataRow.CreateCell(8).SetCellValue(orderRoot.ReturnOrder.ReturnBonus.ToString("F0"));
                    dataRow.CreateCell(9).SetCellValue(orderRoot.ReturnOrder.ReturnReason);
                    dataRow.CreateCell(10).SetCellValue(orderRoot.ReturnOrder.ReturnNote);
                    dataRow.CreateCell(11).SetCellValue(orderRoot.ReturnOrder.ApplyReturnTime.ToString("yyyy-MM-dd HH:mm:ss"));
                    dataRow.CreateCell(12).SetCellValue(orderRoot.ReturnOrder.CheckReturnTime?.ToString("yyyy-MM-dd HH:mm:ss"));
                    dataRow.CreateCell(13).SetCellValue(orderRoot.ReturnOrder.ReturnedTime?.ToString("yyyy-MM-dd HH:mm:ss"));
                    dataRow.CreateCell(14).SetCellValue(orderRoot.Order.OrderStatus.GetDescription());
                    dataRow.CreateCell(15).SetCellValue(orderRoot.ReturnOrder.ReturnOrderStatus.GetDescription());

                    if (orderRoot.ReturnOrder.ReturnOrderStatus == ShoppingMall.Enum.ReturnOrderStatus.ReturnFail)
                    {
                        dataRow.CreateCell(16).SetCellValue(orderRoot.ReturnOrder.ReturnFailReason);
                    }
                    else
                        dataRow.CreateCell(16).SetCellValue(orderRoot.ReturnOrder.RejectReason);

                    var dec = string.Empty;
                    if (orderRoot.Order != null)
                    {
                        if (!string.IsNullOrWhiteSpace(orderRoot.Order.Receiver))
                        {
                            dec += orderRoot.Order.Receiver;

                        }
                        if (!string.IsNullOrWhiteSpace(orderRoot.Order.ReceiverPhone))
                        {
                            dec += orderRoot.Order.ReceiverPhone;
                        }
                    }
                    dataRow.CreateCell(17).SetCellValue(dec);
                    if (orderRoot.Order.DeliverType != DeliverType.StorePickup)
                    {
                        dataRow.CreateCell(18).SetCellValue("--");
                    }
                    else
                    {
                        var pickUp = orderRoot.OrderDetailPickUp;
                        if (pickUp.PickUpRecords == null)
                        {
                            pickUp.PickUpRecords = new List<ShoppingMall.Entity.PickUpRecord>();
                        }
                        pickUp.PickUpRecords = pickUp.PickUpRecords.OrderByDescending(x => x.CreateTime).ToList();
                        var pickUpDesc = (pickUp.PickUpRecords.Count > 0 ? pickUp.PickUpRecords.OrderByDescending(x => x.CreateTime).FirstOrDefault().Quantity : 0) + "/" + orderRoot.OrderDetailInfo.Quantity;
                        dataRow.CreateCell(18).SetCellValue(pickUpDesc);
                    }
                    index++;
                }
                catch (Exception ex)
                {
                    dataRow.CreateCell(1).SetCellValue(ex.Message);
                }
            }

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            FileStream fileStream = new FileStream(path + fileName, FileMode.OpenOrCreate);
            workbook.Write(fileStream);
            fileStream.Flush();
            fileStream.Close();
        }

        private string getPayDesc(ReturnOrderRoot orderRoot)
        {
            string payDesc = string.Empty;
            if (orderRoot.Order != null)
            {
                if (orderRoot.Order.OrderPayStatus == OrderPayStatus.Unpay)
                {
                    payDesc = "";
                }

                if (orderRoot.Order.PayType > 0 && orderRoot.Order.MemberPay)
                {
                    payDesc = string.Format("{0}+会员积分", orderRoot.Order.PayType.GetDescription());
                }
                else if (orderRoot.Order.PayType > 0)
                {
                    payDesc = orderRoot.Order.PayType.GetDescription();
                }
                else
                {
                    payDesc = "会员积分";
                }
            }
            return payDesc;

        }
        private string getPriceDesc(decimal price, decimal points)
        {
            string priceDesc = string.Empty;

            price = Math.Round(price, 2);
            points = Math.Ceiling(points);
            if (price > 0)
            {
                priceDesc += string.Format("{0}元", price);
            }
            if (price > 0 && points > 0)
            {
                priceDesc += "+";
            }
            if (points > 0)
            {
                priceDesc += string.Format("{0}积分", points);
            }
            if (string.IsNullOrEmpty(priceDesc))
            {
                priceDesc = "0";
            }
            return priceDesc;
        }

        #endregion

        /// <summary>
        /// 根据订单Id集合获取对应的退单集合
        /// </summary>
        /// <param name="orderIds">订单Id集合</param>
        /// <returns></returns>
        public List<ReturnOrder> GetListByOrderIds(IEnumerable<long> orderIds)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.ReturnOrderRep.GetListByOrderIds(orderIds).ToList();
            }
        }

        /// <summary>
        /// 审核通过  - 新逻辑， 对单商品支持退单
        /// </summary>
        /// <param name="id"></param>
        /// <param name="user"></param>
        /// <param name="isForce">是否强制退款（true：强制）</param>
        /// <returns></returns>
        public async Task<Result> Approve(long id, long mallId, bool isForce, CMSUserSModel user, long shopAddressID = 0, long groupId = 0)
        {
            var result = new Result();
            var locked = rep_Redis.LockeTake(id.ToString(), "OrderReturn");
            if (!locked)
            {
                result.Code = CodeEnum.Error;
                result.SetException(new Exception("正在处理，请稍后"));
                return result;
            }
            try
            {
                using (var context = new EFContext())
                {
                    #region 基础数据获取和校验
                    ReturnOrder orderReturn = context.ReturnOrders.Where(r => r.ID == id).FirstOrDefault();

                    if (orderReturn == null || orderReturn.ReturnOrderStatus != ReturnOrderStatus.Request)
                    {
                        throw new Exception("抱歉，未找到指定退款单，或该退款单不处于“申请退款中”状态");
                    }
                    if (mallId > 0 && orderReturn.MallID == mallId && orderReturn.SourceMallID == mallId)
                    {
                        throw new Exception("抱歉，未找到指定退款单，或该退款单不处于“申请退款中”状态");
                    }
                    if (groupId > 0 && (orderReturn.GroupID != groupId || orderReturn.SourceMallID > 0))
                    {
                        throw new Exception("抱歉，当前无权操作");
                    }
                    var order = context.Orders.Where(x => x.ID == orderReturn.OrderID).FirstOrDefault();
                    if (order == null)
                    {
                        throw new Exception("抱歉，未找到对应订单");
                    }
                    var orderTrade = context.OrderTrades.FirstOrDefault(x => x.ID == order.OrderTradeID);
                    var orderDetails = context.OrderDetails.Where(r => r.SourceOrderDetailID == orderReturn.OrderDetailID &&
                                                                      r.OrderMode == OrderMode.ReplenishOrder &&
                                                                      r.ID == orderReturn.ReturnOrderDetailID &&
                                                                      r.OrderDetailStatus == OrderDetailStatus.Refunding &&
                                                                      r.Status == Mc.Mall.Enum.Status.Normal).ToList();

                    if (orderDetails.Count == 0)
                    {
                        throw new Exception("没有退款中的商品");
                    }

                    if (!CheckReturnOrderValid(context, orderReturn, order))
                    {
                        throw new Exception("有一笔未处理完成的退单申请");
                    }

                    #endregion

                    #region 京东售后单审核通过
                    if (order.ProductSource3TP == ProductSource3TP.JD)
                    {
                        //未确认收获前校验
                        if (order.OrderStatus != OrderStatus.Accomplished)
                        {
                            result.Code = CodeEnum.Error;
                            result.Message = "京东商品订单仅支持确认收货后可退款，请驳回";
                            return result;
                        }

                        var refund3tpMappings = Refund3TPMappingRep.GetList(x => x.ReturnOrderID == orderReturn.ID);

                        #region 校验是否可审核通过

                        foreach (var refund3tpMapping in refund3tpMappings)
                        {
                            SaleDetailInfoRequest saleDetailInfoRequest = new SaleDetailInfoRequest(order.UID)
                            {
                                serviceId = refund3tpMapping.ServiceID
                            };

                            var saleDetailInfoRes = JDOrderService.GetInstance.InvokeJDAPI<SaleDetailInfoResponse>(saleDetailInfoRequest, JDUrlConfig.SaleDetailInfo);

                            if (saleDetailInfoRes.success == false)
                            {
                                throw new Exception("当前京东售后单查询失败，请重试");
                            }

                            if (saleDetailInfoRes.value.serviceStep == "20")
                            {
                                throw new Exception("第三方售后单已经驳回，请驳回");
                            }

                            if (saleDetailInfoRes.value.serviceStep == "60")
                            {
                                throw new Exception("第三方售后单已取消，请驳回");
                            }

                            if (saleDetailInfoRes.value.serviceStep == "10")
                            {
                                throw new Exception("第三方售后单还未审核，请稍后处理");
                            }
                        }

                        #endregion

                        foreach (var refund3tpMapping in refund3tpMappings)
                        {
                            Refund3TPMappingRep.UpdateOne(x => x.ID == refund3tpMapping.ID, u => u.Set(x => x.ThirdPartyReturnOrderStatus, ThirdPartyReturnOrderStatus.Approve));
                        }

                        orderReturn.ThirdPartyReturnOrderStatus = ThirdPartyReturnOrderStatus.Approve;
                    }

                    #endregion

                    #region 开普勒售后单审核通过
                    if (order.ProductSource3TP == ProductSource3TP.JDCPT)
                    {
                        var refund3tpMappings = Refund3TPMappingRep.GetList(x => x.ReturnOrderID == orderReturn.ID);
                        if (refund3tpMappings.Any(x => string.IsNullOrEmpty(x.ServiceID)))
                        {
                            throw new Exception("第三方售后单数据还未准备完全，请稍后重试");
                        }

                        List<int> approveResultList = new List<int>();//审核结果：目前仅支持客户发货
                        foreach (var refund3tpMapping in refund3tpMappings)
                        {

                            #region 校验是否可审核通过

                            CPT_GetAfsServiceDetailRequest serviceDetailRequest = new CPT_GetAfsServiceDetailRequest()
                            {
                                ctpProtocol = JDCPTService.GetInstance.GetProtocol(ThirdApiType.JDCPT),
                                afsServiceDetailParam = new AfsServiceDetailParam()
                                {
                                    pin = System.Configuration.ConfigurationManager.AppSettings["JDCPTOrder_Pin"],
                                    afsServiceId = Convert.ToInt64(refund3tpMapping.ServiceID)
                                }
                            };

                            var response = GetAfsServiceDetailService.GetInstance.InvokeSync(serviceDetailRequest, order.MallID, refund3tpMapping.ServiceID, ThirdApiType.JDCPT);

                            if (response.code != "0" || response.result.success == false)
                            {
                                throw new Exception("当前京东售后单查询失败，请重试");
                            }

                            if (response.result.data.afsServiceStep == 20)
                            {
                                throw new Exception("第三方售后单已经驳回，请驳回");
                            }

                            if (response.result.data.afsServiceStep == 60)
                            {
                                throw new Exception("第三方售后单已取消，请驳回");
                            }

                            if (response.result.data.afsServiceStep == 10)
                            {
                                throw new Exception("第三方售后单还未审核，请稍后处理");
                            }

                            #endregion

                            approveResultList.Add(response.result.data.approveResult);
                        }

                        if (approveResultList.Distinct().ToList().Count > 1)
                        {
                            throw new Exception("审核结果存在两种情况，系统暂不支持，请联系管理员");
                        }
                        if (approveResultList.FirstOrDefault() == 33)
                        {
                            //审核结果为客户发货时，需要添加一条ReturnAddress数据
                            JDCPTBusiness.GetInstance.CreateReturnAddress(orderReturn, refund3tpMappings.FirstOrDefault().ServiceID);
                        }

                        foreach (var refund3tpMapping in refund3tpMappings)
                        {
                            //第三方退单 状态已经变更 不需要再去调用接口校验是否审核通过
                            if (refund3tpMapping.ThirdPartyReturnOrderStatus == ThirdPartyReturnOrderStatus.Returned)
                            {
                                continue;
                            }
                            Refund3TPMappingRep.UpdateOne(x => x.ID == refund3tpMapping.ID, u => u.Set(x => x.ThirdPartyReturnOrderStatus, ThirdPartyReturnOrderStatus.Approve));
                        }

                        //开普勒审核通过不作处理，否则会影响用户回寄
                        //如果审核是客户发货，则有通知MQ处理逻辑中自动审核通过
                        orderReturn.ThirdPartyReturnOrderStatus = ThirdPartyReturnOrderStatus.Approve;
                    }

                    #endregion

                    #region VOP售后单审核通过
                    if (order.ProductSource3TP == ProductSource3TP.JDVOP)
                    {
                        //有消息通知回写ThirdPartyReturnOrderStatus状态
                        if (orderReturn.ThirdPartyReturnOrderStatus == ThirdPartyReturnOrderStatus.Reject)
                        {
                            throw new Exception("第三方售后单已取消，请驳回");
                        }
                        if (orderReturn.ThirdPartyReturnOrderStatus != ThirdPartyReturnOrderStatus.Approve)
                        {
                            throw new Exception("第三方售后单未审核通过，请稍等");
                        }

                        var skuMapping = orderSkuMappingRep.Get(x => x.OrderID == order.ID && x.OrderDetailID == orderReturn.OrderDetailID && x.ProductSource3TP == ProductSource3TP.JDVOP);
                        long jdOrderId = Convert.ToInt64(skuMapping.ThirdPartyOrderNo);

                        //添加一条ReturnAddress数据
                        JDVOPBusiness.GetInstance.CreateReturnAddress(orderReturn, jdOrderId);
                    }

                    #endregion



                    //曾经新增消费积分的记录，退款时需要退还
                    ReturnConsume(isForce, order, orderReturn, orderTrade);

                    orderReturn.ReturnOrderStatus = ReturnOrderStatus.Approved;
                    orderReturn.CheckReturnTime = DateTime.Now;
                    orderReturn.UpdatorID = user.ID;
                    orderReturn.Updator = user.Name;
                    orderReturn.UpdateTime = DateTime.Now;
                    context.Update<ReturnOrder>(orderReturn);

                    context.SaveChanges();

                    #region 保存退款退货时商家收货地址

                    if (shopAddressID > 0)
                    {
                        var shopAddress = shopAddressRep.Get(shopAddressID);//退货地址选择，暂不作强校验，因为猫管家还不支持选择地址

                        if (shopAddress != null)
                        {
                            returnAddressRep.InsertByShopAddress(orderReturn, shopAddress);
                        }
                    }

                    #endregion

                    #region 售后单自动驳回任务，仅针对 物流订单 + 售后订单
                    if (order.DeliverType == DeliverType.Logistics && orderReturn.ReturnOrderType == ReturnOrderType.ReturnProduct)
                    {
                        //仅支持猫酷订单
                        if ((order.ProductSource3TP == ProductSource3TP.MallCoo || order.ProductSource3TP == ProductSource3TP.None))
                        {
                            var refundAutoRejectTask = refundAutoRejectTaskRepository.Get(x => x.ReturnOrderID == orderReturn.ID && x.Status == Status.Normal);

                            if (refundAutoRejectTask == null)
                            {
                                refundAutoRejectTask = new RefundAutoRejectTask()
                                {
                                    ReturnOrderID = orderReturn.ID,
                                    Reason = "超过用户退回货品时效，您可以重新发起退款申请",
                                    AutoRejectTime = DateTime.Now.AddDays(7),//默认七天
                                };

                                refundAutoRejectTaskRepository.Insert(refundAutoRejectTask);
                            }
                            else
                            {
                                refundAutoRejectTaskRepository.UpdateOne(x => x.ID == refundAutoRejectTask.ID, u => u.Set(x => x.AutoRejectTime, DateTime.Now.AddDays(7)));
                            }

                            #region  接入Hangfire SDK. Send推送任务

                            var request = new StagingRequestString()
                            {
                                Data = refundAutoRejectTask.ID,
                                MallID = orderReturn.MallID,
                                RouteUrl = "/ReturnOrder/AutoRejectTask",
                                Suffix = "RefundAutoReject",//如果有不同的RouteUrl， 建议使用不同的Suffix
                                DelayTime = refundAutoRejectTask.AutoRejectTime,
                                IsDelay = true
                            };
                            var hangFireSend = StagingServiceFactory.Instance.SendAsync(request);

                            #endregion
                        }
                    }
                    #endregion

                    #region 消息推送
                    //只针对售后订单
                    if (orderReturn.ReturnOrderType == ReturnOrderType.ReturnProduct)
                    {
                        ClientMessageTaskBusiness.GetInstance.AddTaskForAfterSaleApprove(order, orderReturn, orderDetails);
                    }
                    #endregion

                    //抖音小程序订单 审核成功后自动确认退款
                    if (order.DataSource == DataSource.TiktokApplet)
                    {
                        Delivered(id, mallId, user);
                    }
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            rep_Redis.LockRelease(id + "", "OrderReturn");
            return result;
        }


        /// <summary>
        /// 抖音退款审核
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderReturn"></param>
        /// <param name="isPass"></param>
        /// <exception cref="NotImplementedException"></exception>
        private async Task<Result> TiktokRefundApprove(Order order, ReturnOrder orderReturn, bool isPass)
        {
            if (order.DataSource != DataSource.TiktokApplet)
            {
                return Result.Success();
            }
            var ttRefundId = tiktokAppletRefundRep.Get(x => x.RefundOrderID == orderReturn.ID)?.PayRefundOrderID ?? "";
            TiktokAppletConfig config = TiktokAppletGeneralService.GetInstance.GetClientToken(order.MallID);
            if (config == null)
            {
                return Result.Error(CodeEnum.ParamError, "请检查抖音相关配置");
            }
            var res = await RefundAuditSyncService.GetInstance.Execute(new RefundAuditSyncRequest
            {
                OutRefundNo = ttRefundId,
                DenyMessage = orderReturn.RejectReason ?? "",
                RefundAuditStatus = isPass ? 1 : 2
            }, order.MallID, config.ClientToken, orderReturn.RefundNo);
            if (!res.Data.IsSuccess())
            {
                return Result.Error(CodeEnum.Error, res.Data.Description);
            }
            return Result.Success();
        }

        /// <summary>
        /// 重置审核通过
        /// </summary>
        /// <param name="id"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result ApproveReset(long id, long mallId, CMSUserSModel user)
        {
            var result = new Result();
            var locked = rep_Redis.LockeTake(id.ToString(), "OrderReturn");
            if (!locked)
            {
                result.Code = CodeEnum.Error;
                result.SetException(new Exception("正在处理，请稍后"));
                return result;
            }
            try
            {
                var historyBusiness = new OrderHistoryBusiness();
                using (var context = new EFContext())
                {
                    #region 基础数据获取和校验

                    var orderReturn = context.ReturnOrders.Where(r => r.ID == id && r.MallID == mallId).FirstOrDefault();

                    if (orderReturn == null || orderReturn.ReturnOrderStatus != ReturnOrderStatus.Approved)
                    {
                        throw new Exception("抱歉，未找到指定退款单，或该退款单不处于“审核通过”状态");
                    }
                    var order = context.Orders.Where(x => x.ID == orderReturn.OrderID).FirstOrDefault();
                    if (order == null)
                    {
                        throw new Exception("抱歉，未找到对应订单");
                    }
                    if (order.ProductSource3TP != ProductSource3TP.JDCPT)
                    {
                        throw new Exception("抱歉，目前仅开普勒订单支持重置审核");
                    }
                    if (order.DataSource == DataSource.TiktokApplet)
                    {
                        throw new Exception("当前未抖音小程序订单，不支持重置审核");
                    }
                    #endregion

                    #region 开普勒售后单审核通过
                    if (order.ProductSource3TP == ProductSource3TP.JDCPT)
                    {
                        var refund3tpMappings = Refund3TPMappingRep.GetList(x => x.ReturnOrderID == orderReturn.ID);

                        foreach (var refund3tpMapping in refund3tpMappings)
                        {
                            Refund3TPMappingRep.UpdateOne(x => x.ID == refund3tpMapping.ID, u => u.Set(x => x.ThirdPartyReturnOrderStatus, ThirdPartyReturnOrderStatus.Request));
                        }
                        orderReturn.ThirdPartyReturnOrderStatus = ThirdPartyReturnOrderStatus.Request;
                    }

                    #endregion

                    orderReturn.ReturnOrderStatus = ReturnOrderStatus.Request;
                    orderReturn.CheckReturnTime = null;
                    orderReturn.UpdatorID = user.ID;
                    orderReturn.Updator = user.Name;
                    orderReturn.UpdateTime = DateTime.Now;
                    context.Update<ReturnOrder>(orderReturn);
                    context.SaveChanges();

                    historyBusiness.AddOneOrderHistory(order.ID, user.ID, user.Name, "重置审核通过", OrderOperateType.ApproveReset);
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            rep_Redis.LockRelease(id + "", "OrderReturn");
            return result;
        }

        /// <summary>
        /// 重新获取商家退货地址
        /// </summary>
        /// <param name="orderID">订单ID</param>
        /// <param name="returnOrderID">退单ID</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public Result RegainShopAddress(long orderID, long returnOrderID, long mallId, CMSUserSModel user)
        {
            if (orderID <= 0 || returnOrderID <= 0)
            {
                return new Result() { Code = CodeEnum.ParamError, Message = "参数错误" };
            }

            JDCPTReturnAddressTask jdcptReturnAddressTask = jdcptReturnAddressTaskRep.ResetByReturnOrder(orderID, returnOrderID);
            if (jdcptReturnAddressTask == null)
            {
                return new Result() { Code = CodeEnum.DataError, Message = "未找到对应任务，无法重新获取" };
            }

            return new Result() { Code = CodeEnum.Success, Message = "操作成功" };
        }

        /// <summary>
        /// 退款时，进行消费积分退还
        /// </summary>
        /// <param name="isForce">是否强制退款（true：强制）</param>
        /// <param name="order">订单实体</param>
        /// <param name="orderReturn">退单实体</param>
        public void ReturnConsume(bool isForce, Order order, ReturnOrder orderReturn, OrderTrade orderTrade)
        {
            if (!order.IsConsumed || orderReturn.ReturnAmount <= 0)
            {
                return;
            }
            //获取消费任务记录
            decimal SerialNumberWeak_Amount = order.TotalPrice;
            var consumeTask = consumeTaskRep.GetList(o => o.OrderID == order.ID).OrderByDescending(o => o.UpdateTime).FirstOrDefault();
            if (consumeTask != null && consumeTask.TotalPrice != 0)
            {
                SerialNumberWeak_Amount = consumeTask.TotalPrice;
            }
            //调用消费积分接口，进行消费积分退还
            ReturnConsumeForOpenRequest request2 = new ReturnConsumeForOpenRequest()
            {
                SerialNumberWeak = new SerialNumberWeak()
                {
                    MallID = order.MallID,
                    ShopID = order.ShopID,
                    TradeSerialNo = orderTrade.PayOrderID,
                    TradeTime = orderTrade.PayDateTime.Value,
                    Amount = Convert.ToDouble(SerialNumberWeak_Amount),
                },
                ReturnAmount = Convert.ToDouble(orderReturn.ReturnAmount),
                ReturnSerialNo = orderReturn.RefundNo,
                Channel = Mc.ClientUser.Enum.ReturnChannelType.BonusMall,
                IsAmountDifference = true,
            };

            ReturnConsumeResponse ReturnConsumeResponse = Mc.ClientUser.Service.Client.APIClient.GetInstance.ReturnConsumeForOpen(request2);

            if (ReturnConsumeResponse.Code != 1 && !isForce)
            {
                throw new Exception("该用户存在线上消费积分，退款需扣除已发放积分，请尽快与商场联系(Code:" + ReturnConsumeResponse.Code + ")");
            }
        }

        /// <summary>
        /// 后台确认收货  - 新逻辑， 对单商品支持退单
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallId"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<Result> Delivered(long id, long mallId, CMSUserSModel user, long groupId = 0)
        {
            var result = new Result();
            var locked = rep_Redis.LockeTake(id.ToString(), "OrderReturn");
            if (!locked)
            {
                result.Code = CodeEnum.Error;
                result.SetException(new Exception("正在处理，请稍后"));
                return result;
            }
            try
            {
                using (var context = new EFContext())
                {
                    #region 基础数据获取和校验
                    var orderReturn = context.ReturnOrders.Where(r => r.ID == id).FirstOrDefault();
                    if (orderReturn == null || (orderReturn.ReturnOrderStatus != ReturnOrderStatus.Approved && orderReturn.ReturnOrderStatus != ReturnOrderStatus.Delivering))
                    {
                        throw new Exception("抱歉，未找到指定退款单，或该退款单不处于“审核通过”状态");
                    }
                    if (groupId > 0 && orderReturn.GroupID != groupId)
                    {
                        throw new Exception("抱歉，当前无权操作");
                    }
                    if (orderReturn.MallID != mallId && (orderReturn.SourceMallID > 0 && orderReturn.SourceMallID != mallId))
                    {
                        throw new Exception("抱歉，未找到指定退款单");
                    }
                    var order = context.Orders.FirstOrDefault(x => x.ID == orderReturn.OrderID);

                    var orderDetails = context.OrderDetails.Where(r => r.SourceOrderDetailID == orderReturn.OrderDetailID &&
                                                                      r.OrderID == order!.ID &&
                                                                      r.OrderMode == OrderMode.ReplenishOrder &&
                                                                      r.ID == orderReturn.ReturnOrderDetailID &&
                                                                      r.OrderDetailStatus == OrderDetailStatus.Refunding &&
                                                                      r.Status == Mc.Mall.Enum.Status.Normal).ToList();
                    var orderDetailOrl = context.OrderDetails.FirstOrDefault(r => r.ID == orderReturn.OrderDetailID);

                    if (orderDetails.Count == 0)
                    {
                        throw new Exception("没有退款中的商品");
                    }

                    if (!CheckReturnOrderValid(context, orderReturn, order))
                    {
                        throw new Exception("有一笔未处理完成的退单申请");
                    }

                    var orderTrade = context.OrderTrades.FirstOrDefault(x => x.ID == order.OrderTradeID);

                    if (orderTrade == null)
                    {
                        throw new Exception("未找到对应支付单");
                    }

                    #endregion

                    #region 京东订单确认售后
                    if (order.ProductSource3TP == ProductSource3TP.JD)
                    {
                        var refund3tpMappings = Refund3TPMappingRep.GetList(x => x.ReturnOrderID == orderReturn.ID);

                        #region 校验是否已经完成

                        foreach (var refund3tpMapping in refund3tpMappings)
                        {
                            SaleDetailInfoRequest saleDetailInfoRequest = new SaleDetailInfoRequest(order.UID)
                            {
                                serviceId = refund3tpMapping.ServiceID
                            };

                            var saleDetailInfoRes = JDOrderService.GetInstance.InvokeJDAPI<SaleDetailInfoResponse>(saleDetailInfoRequest, JDUrlConfig.SaleDetailInfo);

                            if (saleDetailInfoRes.success == false)
                            {
                                throw new Exception("当前京东售后单查询失败，请重试");
                            }
                            //申请阶段(10),审核不通过(20),客服审核(21),商家审核(22),京东收货(31),商家收货(32), 京东处理(33),商家处理(34), 用户确认(40),完成(50), 取消(60);
                            if (saleDetailInfoRes.value.serviceStep == "20")
                            {
                                throw new Exception("当前京东售后单审核不通过，请重置审核，并驳回");
                            }

                            if (saleDetailInfoRes.value.serviceStep != "40" && saleDetailInfoRes.value.serviceStep != "50")
                            {
                                throw new Exception("当前第三方订单状态(" + saleDetailInfoRes.value.serviceStepName + ")" + "不支持退款，请稍后重试");
                            }
                        }
                        #endregion

                        #region 京东订单，确认售后
                        foreach (var refund3tpMapping in refund3tpMappings)
                        {
                            SaleConfirmRequest saleConfirmRequest = new SaleConfirmRequest(order.UID)
                            {
                                serviceId = refund3tpMapping.ServiceID,
                                orderNo = refund3tpMapping.ThirdPartyOrderNo
                            };

                            var saleConfirmRes = JDOrderService.GetInstance.InvokeJDAPI<SaleConfirmResponse>(saleConfirmRequest, JDUrlConfig.SaleConfirm);

                            Refund3TPMappingRep.UpdateOne(x => x.ID == refund3tpMapping.ID, u => u.Set(x => x.ThirdPartyReturnOrderStatus, ThirdPartyReturnOrderStatus.Returned));
                        }

                        orderReturn.ThirdPartyReturnOrderStatus = ThirdPartyReturnOrderStatus.Returned;

                        #endregion
                    }

                    #endregion

                    #region 开普勒售后单审核通过
                    if (order.ProductSource3TP == ProductSource3TP.JDCPT)
                    {
                        //未确认收获前校验
                        if (order.OrderStatus != OrderStatus.Accomplished)
                        {
                            throw new Exception("京东商品订单仅支持确认收货后可退款，请驳回");
                        }

                        var refund3tpMappings = Refund3TPMappingRep.GetList(x => x.ReturnOrderID == orderReturn.ID);

                        var isAllReturned = refund3tpMappings.All(x => x.ThirdPartyReturnOrderStatus == ThirdPartyReturnOrderStatus.Returned);
                        if (isAllReturned == false)
                        {
                            var isAllFailed = refund3tpMappings.All(x => x.ThirdPartyReturnOrderStatus == ThirdPartyReturnOrderStatus.ReturnFail);
                            if (isAllFailed)
                            {
                                throw new Exception("开普勒售后退款失败，请驳回");
                            }
                            else
                            {
                                throw new Exception("开普勒售后单状态未全部同步，请稍后重试");
                            }
                        }

                        orderReturn.ThirdPartyReturnOrderStatus = ThirdPartyReturnOrderStatus.Returned;
                    }
                    #endregion

                    #region VOP售后单审核通过
                    if (order.ProductSource3TP == ProductSource3TP.JDVOP)
                    {
                        //未确认收获前校验
                        if (order.OrderStatus != OrderStatus.Accomplished)
                        {
                            throw new Exception("京东商品订单仅支持确认收货后可退款，请驳回");
                        }
                        if (orderReturn.ThirdPartyReturnOrderStatus == ThirdPartyReturnOrderStatus.ReturnFail || orderReturn.ThirdPartyReturnOrderStatus == ThirdPartyReturnOrderStatus.Reject)
                        {
                            throw new Exception("VOP售后退款失败，请驳回");
                        }
                        if (orderReturn.ThirdPartyReturnOrderStatus != ThirdPartyReturnOrderStatus.Returned)
                        {
                            throw new Exception("VOP售后还未退款成功，请稍后重试");
                        }
                    }
                    #endregion

                    #region 判断是否为最后一笔退款

                    var isLastReturnOrder = IsAllRefunded(context, orderReturn, order, orderDetails, false);

                    #endregion

                    #region 昂捷商品退款/退货
                    RMISAfterSale(context, order, orderReturn, isLastReturnOrder, orderDetails, orderDetailOrl);
                    #endregion

                    #region 享库存 售后
                    if (order.ProductSource3TP == ProductSource3TP.XKCUN)
                    {

                        var refund3tpMappings = Refund3TPMappingRep.GetList(x => x.ReturnOrderID == orderReturn.ID);

                        var isAllReturned = refund3tpMappings.All(x => x.ThirdPartyReturnOrderStatus == ThirdPartyReturnOrderStatus.Returned);
                        if (isAllReturned == false)
                        {
                            var isAllFailed = refund3tpMappings.All(x => x.ThirdPartyReturnOrderStatus == ThirdPartyReturnOrderStatus.ReturnFail);
                            if (isAllFailed)
                            {
                                throw new Exception("享库存售后退款失败，请驳回");
                            }
                            else
                            {
                                throw new Exception("享库存售后单状态未全部同步，请稍后重试");
                            }
                        }
                    }
                    #endregion

                    //抖音退单审核
                    result = await TiktokRefundApprove(order, orderReturn, true);
                    if (result.Code != CodeEnum.Success)
                    {
                        return result;
                    }

                    //西瓜券退款
                    result = await RefundXGCoupon(order, orderReturn, orderDetailOrl);
                    if (result.Code != CodeEnum.Success)
                    {
                        return result;
                    }
                    #region 退运费
                    //每次确认退款时，需要判断判断是否已经全部退款，如果全部退款的情况下，退运费
                    //普通订单未发货时(即没有expressNumber)，如果该订单下所有商品都已退货，则退还运费
                    //京东速配订单未发货后：1.如果是被用户拒收了而导致的未发货成功，则不退还运费
                    bool isReturnPostFee = false;
                    if (isLastReturnOrder && order.DeliverType == DeliverType.Logistics && order.PostFee > 0)
                    {
                        if ((order.TransportFormType == TransportFormType.JDSend && order.JDSendStatus != JDSendStatus.Refused && order.JDSendStatus != JDSendStatus.Completed)
                            || (order.TransportFormType != TransportFormType.JDSend && string.IsNullOrEmpty(order.ExpressNumber)))
                        {
                            isReturnPostFee = true;
                            order.BackTotalPrice += order.PostFee;
                            order.BackPostFee += order.PostFee;//加入退运费逻辑
                            orderReturn.ReturnAmount += order.PostFee; //退还运费金额    
                            if (order.PostFeeToBonus.HasValue)//退还运费积分
                            {
                                orderReturn.ReturnBonus += order.PostFeeToBonus.Value;
                            }
                        }
                    }
                    #endregion

                    //享库存的商品跳过了 审核阶段 故需要再确认退款时 退还消费积分
                    if (order.ProductSource3TP == ProductSource3TP.XKCUN)
                    {
                        //曾经新增消费积分的记录，退款时需要退还
                        ReturnConsume(true, order, orderReturn, orderTrade);
                    }

                    //防止既创建了退款单，又去走退款流程（注：如果创建退款单的话，则在退款回调里面会走退款流程）
                    var haveCashPay = false;
                    //创建退款单（如果有进行过现金支付，且本次需要退还现金）
                    if (order.PayType != PayType.NoSelect && order.OrderPayStatus == OrderPayStatus.Payed && orderReturn.ReturnAmount > 0 && order.DataSource != DataSource.TiktokApplet)
                    {
                        haveCashPay = true;
                        CreateRefund(order, user, orderReturn, orderTrade, orderDetails.FirstOrDefault().BackQuantity, orderDetailOrl.BackQuantity, orderDetailOrl.Quantity, isReturnPostFee);
                    }

                    orderReturn.ReturnOrderStatus = ReturnOrderStatus.WaitReturn;

                    #region 为了防止并发，检查updateTime时间是否一致

                    var orderCheck = context.Orders.FirstOrDefault(x => x.ID == orderReturn.OrderID);

                    if (orderCheck.UpdateTime == order.UpdateTime)
                    {
                        order.UpdateTime = DateTime.Now;
                        order.UpdatorID = user.ID;
                        order.Updator = user.Name;
                        context.Update<Order>(order);
                        orderReturn.UpdatorID = user.ID;
                        orderReturn.Updator = user.Name;
                        orderReturn.UpdateTime = DateTime.Now;
                        context.Update<ReturnOrder>(orderReturn);
                    }
                    else
                    {
                        throw new Exception("当前订单正在处理，请稍后");
                    }

                    #endregion

                    foreach (var orderDetail in orderDetails)
                    {
                        orderDetail.OrderDetailStatus = OrderDetailStatus.RefundAudited;
                        orderDetail.Updator = user.Name;
                        orderDetail.UpdatorID = user.ID;
                        orderDetail.UpdateTime = DateTime.Now;
                        context.Update<OrderDetail>(orderDetail);
                    }
                    context.SaveChanges();

                    /**
                     *  如果仅用了积分支付，则在审核通过时，直接走退款成功流程，否则走创建退款单流程（废弃：因为已发货的订单是不退运费的）
                     *  只要没有走“申请退款单”流程，则一定会走“审核通过退款”的流程（表示只退积分、不退金额）
                     */
                    if (!haveCashPay && order.DataSource != DataSource.TiktokApplet)
                    {
                        var request = new RefundNotifyRequest()
                        {
                            RefundNo = orderReturn.RefundNo,
                            RefundTime = DateTime.Now,
                            Timestamp = DateTime.UtcNow.ToString(),
                            Success = true
                        };
                        request.Sign = SignAndValidateHelper.SignRequest(request, BusinessConfig.ShoppingMallService_Secret);

                        var response = ShoppingMall.Service.Client.APIClient.GetInstance.RefundNotifySigned(request);
                        if (response.Code != (int)CodeEnum.Success)
                        {
                            throw new Exception(response.Message);
                        }
                        // 退款成功更新优惠明细的 OrderTime值
                        orderPromotionDetailRep.UpdateOne(x => x.ReturnOrderID == orderReturn.ID && x.Type == OrderPromotionDetailType.OrderBack, x => x.Set(t => t.OrderTime, DateTime.Now));
                    }

                    #region 确认退款推送消息
                    ClientMessageTaskBusiness.GetInstance.AddTaskForRefundApprove(order, orderReturn, orderDetails);
                    #endregion

                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            rep_Redis.LockRelease(id + "", "OrderReturn");
            return result;
        }


        /// <summary>
        /// 西瓜券退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetail"></param>
        /// <returns></returns>
        private async Task<Result> RefundXGCoupon(Order order, ReturnOrder orderReturn, OrderDetail orderDetail)
        {
            var result = new Result();
            if (order.DeliverType != DeliverType.Coupon || orderDetail.ProductPlatform != ProductPlatformEnum.XGCoupon)
            {
                return result;
            }
            //西瓜券目前仅每次购买一个数量
            var couponOrderDetail = couponOrderDetailRep.GetList(x => x.OrderDetailID == orderDetail.ID && x.OrderID == order.ID).FirstOrDefault();
            var thirdCode = McCouponUtil.GetThirdVCode(couponOrderDetail.VCode);
            var xGCouponDetail = xGCouponDetailRep.Get(x => x.VCode == thirdCode);
            if (xGCouponDetail == null)
            {
                result.SetError("未获取到西瓜券相关信息");
                return result;
            }
            //免费券不需要退款
            if (xGCouponDetail.IsFree)
            {
                return result;
            }
            var config = XGCouponConfigBusiness.GetInstance.Get(order.MallID);
            var res = await CouponRefundService.GetInstance.Execute(new ThirdParty.Service.Impl.XGCoupon.Request.CouponRefundRequest
            {
                organizationRefId = config.OrganizationRefId,
                code = thirdCode,
                outBizNo = couponOrderDetail.VCode,
                refundAmount = orderReturn.ReturnAmount.ToString(),
                templateRefId = xGCouponDetail.CouponCode,
                refundTime = TimeStampHelper.GetNowTimeStamp().ToString()
            }, config, thirdCode);
            if (!res.isSuccess())
            {
                result.SetError("西瓜券退款失败:" + res.message);
            }
            return result;
        }

        /// <summary>
        /// 验证当前退款单是否是合理的退单
        /// </summary>
        /// <param name="context"></param>
        /// <param name="orderReturn"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        private bool CheckReturnOrderValid(EFContext context, ReturnOrder orderReturn, Order order)
        {
            var valid = true;
            var returnOrderS = new ReturnOrder();
            var validReturnOrders = context.ReturnOrders.Where(x => x.OrderDetailID == orderReturn.OrderDetailID
                                                && x.ID != orderReturn.ID && x.OrderID == orderReturn.OrderID
                                                && x.ReturnOrderStatus != ReturnOrderStatus.Canceled
                                                && x.ReturnOrderStatus != ReturnOrderStatus.Reject
                                                && x.ReturnOrderStatus != ReturnOrderStatus.ReturnFail).OrderByDescending(x => x.ID).ToList();
            if (order.OrderStatus == OrderStatus.Payed || order.OrderStatus == OrderStatus.Accepted || order.OrderStatus == OrderStatus.Send)
            {
                returnOrderS = validReturnOrders.Where(x => x.ReturnOrderType == ReturnOrderType.ReturnAmount).OrderByDescending(x => x.ID).FirstOrDefault();
            }
            else
            {
                returnOrderS = validReturnOrders.Where(x => x.ReturnOrderType == ReturnOrderType.ReturnProduct).OrderByDescending(x => x.ID).FirstOrDefault();
            }
            if (returnOrderS != null && returnOrderS.ID > 0 && order.DeliverType != DeliverType.Coupon)
            {
                valid = false;
            }
            return valid;
        }

        /// <summary>
        /// 创建退款单
        /// </summary>
        /// <param name="orderTradeNo"></param>
        /// <param name="user"></param>
        /// <param name="orderReturn"></param>
        /// <param name="orderReturn"></param>
        private void CreateRefund(Order order, CMSUserSModel user, ReturnOrder orderReturn, OrderTrade orderTrade, int backQuantity = 0, int backTotalQuantiy = 0, int quantity = 0, bool isReturnPostFee = false)
        {
            var initRebateRefundDataRes = InitRebateRefundData(order, orderReturn, orderTrade, backQuantity, backTotalQuantiy, quantity, isReturnPostFee, user);
            List<NewRefundRequest> newRefundRequests = new List<NewRefundRequest>();
            //支付中心退款单号
            List<string> payCenterRefundIds = new List<string>();
            foreach (var item in initRebateRefundDataRes.Data.Item1)
            {
                var refundResponse = Mc.PayCenter.Client.PayService.Instance.Refund(item);
                if (refundResponse.Code != (int)CodeEnum.Success)
                {
                    throw new Exception(refundResponse.Message);
                }
                newRefundRequests.Add(item);
                payCenterRefundIds.Add(refundResponse.Data.RefundId);

            }
            //创建退款退款生成的退款单记录
            AddReturnOrderRetry(order.MallID, order.ShopID, orderReturn.ID, newRefundRequests, payCenterRefundIds, user);

            if (initRebateRefundDataRes.Code == CodeEnum.Success)
            {
                if (initRebateRefundDataRes.Data.Item2.Count > 0)
                {
                    TradeRebateReturnRep.InsertBatch(initRebateRefundDataRes.Data.Item2);
                }
                if (initRebateRefundDataRes.Data.Item3.Count > 0)
                {
                    OrderDetailRebateRep.InsertBatch(initRebateRefundDataRes.Data.Item3);
                }
            }
        }

        /// <summary>
        /// 初始化退款时 分账退还记录，状态为Apply, 需要等退款回调通知时，才从TradeRebate中减掉退还金额
        /// </summary>
        /// <param name="order"></param>
        /// <param name="returnAmount"></param>
        /// <param name="isReturnPostFee"></param>
        /// <param name="refundRequest"></param>
        /// <returns></returns>
        private Result<Tuple<List<NewRefundRequest>, List<TradeRebateReturn>, List<OrderDetailRebate>>> InitRebateRefundData(Order order, ReturnOrder returnOrder, OrderTrade orderTrade, int backQuantity, int backTotalQuantiy, int quantity, bool isReturnPostFee, CMSUserSModel user)
        {
            Result<Tuple<List<NewRefundRequest>, List<TradeRebateReturn>, List<OrderDetailRebate>>> res = new Result<Tuple<List<NewRefundRequest>, List<TradeRebateReturn>, List<OrderDetailRebate>>>();

            List<NewRefundRequest> NewRefundRequestList = new List<NewRefundRequest>();
            List<TradeRebateReturn> TradeRebateReturnList = new List<TradeRebateReturn>();
            List<OrderDetailRebate> OrderDetailRebateList = new List<OrderDetailRebate>();

            var isCombinePay = orderTrade.IsCombinePay;//是否合单支付的

            var returnAmountTotal = returnOrder.ReturnAmount;
            var returnedJDSendPostFee = order.TransportFormType == TransportFormType.JDSend && isReturnPostFee ? order.PostFee : 0;//退还的京东速配运费
            var returnedShopPostFee = order.TransportFormType != TransportFormType.JDSend && isReturnPostFee ? order.PostFee : 0;//退还的普通运费

            var refundRequest = new NewRefundRequest()
            {
                RefundNo = returnOrder.RefundNo,
                OrderNo = isCombinePay ? order.TradeRebateNo : order.OrderTradeNo,//如果是合单支付，那么这里应该取合单支付的单号
                Amount = isCombinePay ? returnAmountTotal - returnedJDSendPostFee : returnAmountTotal,//如果是合单支付，京东速配运费需要单独退
                OperatorUserId = user.ID,
                OperatorName = user.Name,
                RefundDes = returnOrder.ReturnReason
            };

            //退款金额必须大于0
            if (refundRequest.Amount > 0)
            {
                NewRefundRequestList.Add(refundRequest);
            }

            #region 基础数据校验
            if (order.OrderType == OrderType.Custom || order.OrderType == OrderType.CustomCreation)
            {
                NewRefundRequestList = CustomRefundData(orderTrade, returnOrder, backQuantity, quantity, backTotalQuantiy, user);
                if (NewRefundRequestList.Count == 0)
                {
                    NewRefundRequestList.Add(refundRequest);
                }
                res.Data = new Tuple<List<NewRefundRequest>, List<TradeRebateReturn>, List<OrderDetailRebate>>(NewRefundRequestList, TradeRebateReturnList, OrderDetailRebateList);
                return res;
            }

            var tradeRebate = TradeRebateRep.Get(x => x.TradeRebateNo == order.TradeRebateNo && x.TradeRebateType == TradeRebateType.Shop);
            if (tradeRebate == null)
            {
                res.Data = new Tuple<List<NewRefundRequest>, List<TradeRebateReturn>, List<OrderDetailRebate>>(NewRefundRequestList, TradeRebateReturnList, OrderDetailRebateList);
                return res;
            }

            #endregion

            #region 合单时，保存一条TradeRebateReturn合单退还数据

            var TRReturnNo = AutoIncrementedRep.GetTRReturnNo(order.MallID, order.ShopID);
            refundRequest.SharingReturnNo = TRReturnNo;

            #region 计算补差回退金额

            var orderPromotionDetails = orderPromotionDetailRep.Get(x => x.ReturnOrderID == returnOrder.ID && x.Type == OrderPromotionDetailType.OrderBack);

            decimal scBackAmount = 0;
            if (orderPromotionDetails != null && orderPromotionDetails.PromotionItems.Count > 0)
            {
                scBackAmount = orderPromotionDetails.PromotionItems.Sum(x => x.BackSCAmount);
            }

            if (scBackAmount > 0)
            {
                var SubsibyReturnNo = AutoIncrementedRep.GetSubsibyReturnNo(order.MallID, order.ShopID);
                refundRequest.SubsidyReturnEntity = new SubsidyReturnEntity()
                {
                    SubsidyReturnNo = SubsibyReturnNo,
                    SubsidyReturnAmount = scBackAmount,
                    ReturnAmountFromProportion = false,//电商补差回退金额不能交由支付中心来计算，因为电商的补差回退与退款的金额不存在绝对的关联
                    SubsidyReturnDescription = "电商补差回退"
                };
            }

            #endregion

            TradeRebateReturn tradeRebateReturn = new TradeRebateReturn()
            {
                TRReturnNo = TRReturnNo,
                MallID = order.MallID,
                ShopID = order.ShopID,
                OrderID = order.ID,
                OrderReturnID = returnOrder.ID,
                OrderDetailID = returnOrder.OrderDetailID,
                RefundNo = returnOrder.RefundNo,
                TradeRebateID = tradeRebate.ID,
                ReturnAmount = returnAmountTotal - returnedJDSendPostFee,
                TRReturnStatus = TRReturnStatus.Apply,
                TRReturnType = TRReturnType.Shop
            };

            if (tradeRebateReturn.ReturnAmount > 0)
            {
                TradeRebateReturnList.Add(tradeRebateReturn);
            }

            #endregion

            #region 分账时，分账退还逻辑块

            List<SharingReturn> sharingReturnDataList = new List<SharingReturn>();//退还分账使用

            var isShared = false;//是否分佣过

            if (isShared)
            {
                #region 计算各分账账号退还金额

                var oDRebateList = OrderDetailRebateRep.GetList(x => x.OrderDetailID == returnOrder.OrderDetailID && x.RebateRecordType == RebateRecordType.Rebate);
                var ODRebateMain = oDRebateList.FirstOrDefault(x => x.IsMainAccount);

                var oDRebateReturnList = OrderDetailRebateRep.GetList(x => x.OrderDetailID == returnOrder.OrderDetailID && x.RebateRecordType == RebateRecordType.RebateReturn);

                foreach (var oDRebate in oDRebateList)
                {
                    var oDRebateReturnL = oDRebateReturnList.Where(x => x.SubMchId == oDRebate.SubMchId).ToList();

                    var returnRate = backQuantity / quantity * 100;//按数量计算分账退还比例
                    var returnAmount = Math.Floor(Convert.ToDecimal(oDRebate.Amount * Convert.ToDecimal(returnRate))) / 100;

                    if (backTotalQuantiy == quantity)
                    {
                        returnAmount = oDRebate.Amount - oDRebateReturnL.Sum(x => x.ReturnAmount);//如果是最后一笔退款，则直接将剩余分账金额全部退还
                    }

                    #region 生成一条sharingReturnData， 用户支付中心退款
                    SharingReturn sharingReturn = new SharingReturn()
                    {
                        MchId = oDRebate.SubMchId.ToString(),
                        ShopId = oDRebate.SubShopId,
                        ReturnAmount = returnAmount,
                    };

                    sharingReturnDataList.Add(sharingReturn);
                    #endregion

                    #region 记录一条类型为RebateReturn的交易分账明细数据
                    OrderDetailRebate orderDetailRebate = new OrderDetailRebate()
                    {
                        OrderDetailID = returnOrder.OrderDetailID,
                        TRReturnNo = TRReturnNo,
                        SubMchId = oDRebate.SubMchId,
                        SubShopId = oDRebate.SubShopId,
                        SubMchName = oDRebate.SubMchName,
                        Amount = oDRebate.Amount,
                        ReturnAmount = returnAmount,
                        IsMainAccount = oDRebate.IsMainAccount,
                        RebateRecordType = RebateRecordType.RebateReturn
                    };
                    OrderDetailRebateList.Add(orderDetailRebate);
                    #endregion
                }

                #endregion

                #region 退运费 仅包含普通运费， 京东速配的运费需要单独处理
                if (returnedShopPostFee > 0)
                {
                    //如果是普通物流运费，则需要计入到商户对应主账号退还
                    sharingReturnDataList.ForEach(x =>
                    {
                        if (x.MchId == ODRebateMain.SubMchId.ToString() && x.ShopId == ODRebateMain.SubShopId)
                        {
                            x.ReturnAmount += returnedShopPostFee;
                        }
                    });
                }

                #endregion
            }

            refundRequest.SharingReturnData = sharingReturnDataList;

            #endregion

            #region 合单时，京东速配运费退还

            //京东速配运费对应的交易分账记录
            var tradeRebate_JDPostFee = TradeRebateRep.Get(x => x.OrderTradeID == order.OrderTradeID && x.TradeRebateType == TradeRebateType.JDSendPostFee);

            if (returnedJDSendPostFee > 0)
            {
                var newRefndNo = _AutoIncrementedRep.GetRefundNo(returnOrder.MallID);
                var newTRReturnNo = AutoIncrementedRep.GetTRReturnNo(order.MallID, order.ShopID);

                #region 生成一条新的退款支付请求

                var refundRequest_JDPostFee = new NewRefundRequest()
                {
                    RefundNo = newRefndNo,
                    OrderNo = tradeRebate_JDPostFee.TradeRebateNo,//京东速配运费退还时，应该从支付时对应的收款账号
                    Amount = returnedJDSendPostFee,
                    OperatorUserId = user.ID,
                    OperatorName = user.Name,
                    RefundDes = "合单支付时，京东速配运费退还",
                    SharingReturnNo = newTRReturnNo
                };

                NewRefundRequestList.Add(refundRequest_JDPostFee);

                #endregion

                #region 生成一条新的退款记录

                TradeRebateReturn tradeRebateReturn_JDPostFee = new TradeRebateReturn()
                {
                    TRReturnNo = newTRReturnNo,
                    MallID = order.MallID,
                    ShopID = order.ShopID,
                    OrderID = order.ID,
                    OrderReturnID = returnOrder.ID,
                    RefundNo = newRefndNo,
                    RefRefundNo = returnOrder.RefundNo,
                    TradeRebateID = tradeRebate_JDPostFee.ID,
                    ReturnAmount = returnedJDSendPostFee,
                    TRReturnStatus = TRReturnStatus.Apply,
                    TRReturnType = TRReturnType.JDSendPostFee
                };

                TradeRebateReturnList.Add(tradeRebateReturn_JDPostFee);

                #endregion
            }

            #endregion

            res.Data = new Tuple<List<NewRefundRequest>, List<TradeRebateReturn>, List<OrderDetailRebate>>(NewRefundRequestList, TradeRebateReturnList, OrderDetailRebateList);

            return res;
        }

        private List<NewRefundRequest> CustomRefundData(OrderTrade orderTrade, ReturnOrder returnOrder, int backQuantity, int quantity, int backTotalQuantiy, CMSUserSModel user)
        {
            List<NewRefundRequest> requests = new List<NewRefundRequest>();
            var subAccounts = drpSubAccountRep.GetList(x => x.OrderTradeID == orderTrade.ID);
            using (UnitOfWork work = new UnitOfWork())
            {
                var orderDetail = work.OrderDetailRep.Get(x => x.ID == returnOrder.OrderDetailID);
                //var returnOrderDetail = work.OrderDetailRep.Get(x => x.ID == returnOrder.ReturnOrderDetailID);
                var drpOrderItems = work.DrpOrderItemRep.GetList(x => x.RefOrderID == orderDetail.OrderID && x.RefOrderItemID == orderDetail.ID).ToList();
                var orderItemIds = drpOrderItems.Select(x => x.ID).ToList();
                var allDrpCharges = work.DrpChargeRep.GetList(x => orderItemIds.Contains(x.OrderItemID)).ToList();
                var drpCharges = allDrpCharges.Where(x => x.Side == DrpFinanceType.Income).ToList();
                var refund_DrpCharges = allDrpCharges.Where(x => x.Side != DrpFinanceType.Income).ToList();

                //var drpOrderItemList = drpOrderItems.Where(x => x.SkuID > 0).OrderBy(x => x.StockItemID).ToList();
                //drpOrderItemList.AddRange(drpOrderItems.Where(x => x.SkuID == 0).ToList());
                List<DrpCharge> drpChargeTemp = new List<DrpCharge>();
                int tempBackQuantity = backQuantity;
                decimal tempBackPrice = 0;
                decimal serviceFee = 0;
                decimal returnAmount = 0;
                if (backTotalQuantiy == quantity)
                {
                    serviceFee = drpCharges.Where(x => x.Type == DrpChargeType.StoreServiceFee && x.Side == DrpFinanceType.Income).Sum(x => x.Amount) - drpCharges.Where(x => x.Type == DrpChargeType.StoreServiceFee && x.Side != DrpFinanceType.Income).Sum(x => x.Amount);
                    returnAmount = returnOrder.ReturnAmount - serviceFee;
                }
                else
                {
                    serviceFee = drpCharges.Where(x => x.Type == DrpChargeType.StoreServiceFee && x.Side == DrpFinanceType.Income).Sum(x => x.Amount);
                    returnAmount = returnOrder.ReturnAmount - Math.Floor(backQuantity * serviceFee * 100 / quantity) / 100M;
                }

                var drpOrder = work.DrpOrderRep.Get(x => x.TradeID == orderTrade.ID);
                foreach (var item in drpOrderItems)
                {

                    if (tempBackQuantity == 0) { break; }
                    if (item.Quantity - item.ReturnQuantity == 0) { continue; }
                    decimal _returnAmount = item.Amount - item.ReturnAmount;
                    if (_returnAmount > returnAmount)
                    {
                        _returnAmount = returnAmount;
                    }
                    returnAmount -= _returnAmount;
                    var drpChargeList = drpCharges.Where(x => x.OrderItemID == item.ID).ToList();
                    var refundDrpChargesList = refund_DrpCharges.Where(x => x.OrderItemID == item.ID).ToList();
                    if (item.Quantity - item.ReturnQuantity >= tempBackQuantity)
                    {
                        drpChargeTemp.AddRange(GetChargeData(drpChargeList, refundDrpChargesList, item, tempBackQuantity, _returnAmount, returnOrder.ReturnOrderType, drpOrder));
                        break;
                    }

                    tempBackQuantity -= (item.Quantity - item.ReturnQuantity);
                    decimal backPrice = _returnAmount;
                    if (tempBackQuantity == 0) { backPrice = _returnAmount - tempBackPrice; }
                    tempBackPrice += backPrice;
                    drpChargeTemp.AddRange(GetChargeData(drpChargeList, refundDrpChargesList, item, item.Quantity - item.ReturnQuantity, backPrice, returnOrder.ReturnOrderType, drpOrder));
                }


                var gp = (from a in drpChargeTemp
                          group a by a.ShopID into pp
                          select new
                          {
                              shopId = pp.Key,
                              amount = pp.Sum(x => x.Amount)
                          }).ToList();
                foreach (var item in gp)
                {
                    var dprSubAccount = subAccounts.FirstOrDefault(x => x.ShopID == item.shopId);
                    if (dprSubAccount == null)
                    {
                        continue;
                    }
                    requests.Add(new NewRefundRequest
                    {
                        RefundNo = returnOrder.RefundNo,
                        OrderNo = dprSubAccount.TradeRebateNo,//如果是合单支付，那么这里应该取合单支付的单号
                        Amount = item.amount,//如果是合单支付，京东速配运费需要单独退
                        OperatorUserId = user.ID,
                        OperatorName = user.Name,
                        RefundDes = returnOrder.ReturnReason
                    });
                }
                return requests;
            }

        }

        private List<DrpCharge> GetChargeData(List<DrpCharge> drpChargeList, List<DrpCharge> refundDrpChargesList, DrpOrderItem item, int backquantity, decimal backPrice, ReturnOrderType returnOrderType, DrpOrder drpOrder)
        {
            var list = new List<DrpCharge>();
            //是否是最后数量
            bool isLast = item.Quantity - item.ReturnQuantity == backquantity;
            //拥挤
            decimal brokerage = 0;
            //寄存服务费
            GetSearviceFee(drpChargeList, refundDrpChargesList, backquantity, list, returnOrderType, item);

            // 佣金
            brokerage += GetBrokerage(drpChargeList, refundDrpChargesList, item, backquantity, DrpChargeType.Brokerage, backPrice, isLast, list, returnOrderType, drpOrder.OrderType == 4);
            //上级佣金
            brokerage += GetBrokerage(drpChargeList, refundDrpChargesList, item, backquantity, DrpChargeType.SuperiorBkge, backPrice, isLast, list, returnOrderType, drpOrder.OrderType == 4);
            //平台包装费
            brokerage += GetBrokerage(drpChargeList, refundDrpChargesList, item, backquantity, DrpChargeType.PlatformPkgFee, backPrice, isLast, list, returnOrderType, drpOrder.OrderType == 4);
            //平台抽成 
            brokerage += GetBrokerage(drpChargeList, refundDrpChargesList, item, backquantity, DrpChargeType.PlatformSvcFee, backPrice, isLast, list, returnOrderType, drpOrder.OrderType == 4);
            //平台复购抽成
            brokerage += GetBrokerage(drpChargeList, refundDrpChargesList, item, backquantity, DrpChargeType.PlatformReBkgeFee, backPrice, isLast, list, returnOrderType, drpOrder.OrderType == 4);

            //货款
            GetPayment(drpChargeList, backPrice, brokerage, list, returnOrderType, drpOrder.OrderType == 4);
            return list;
        }

        private decimal GetSearviceFee(List<DrpCharge> drpChargeList, List<DrpCharge> refundDrpChargesList, int backquantity, List<DrpCharge> list, ReturnOrderType returnOrderType, DrpOrderItem item)
        {
            decimal brokerage = 0m;
            var incomeDrpCharge = drpChargeList.FirstOrDefault(x => x.Type == DrpChargeType.StoreServiceFee && x.Side == DrpFinanceType.Income);

            if (incomeDrpCharge == null) { return 0m; }

            var returnDrpCharges = refundDrpChargesList.Where(x => x.Type == DrpChargeType.StoreServiceFee && x.Side != DrpFinanceType.Income).ToList();

            brokerage = item.Quantity - item.ReturnQuantity == backquantity ? (incomeDrpCharge.Amount - returnDrpCharges.Sum(x => x.Amount)) : (Math.Floor(incomeDrpCharge.Amount * 100 * backquantity / item.Quantity) / 100);
            DrpCharge drpCharge = new DrpCharge(incomeDrpCharge.UID, incomeDrpCharge.ShopID, incomeDrpCharge.PayID
                , incomeDrpCharge.OrderID, incomeDrpCharge.OrderItemID, DrpChargeType.StoreServiceFee
                , returnOrderType == ReturnOrderType.ReturnAmount ? DrpFinanceType.Refund : DrpFinanceType.AfterSale, incomeDrpCharge.Rate, brokerage);
            list.Add(drpCharge);
            return brokerage;
        }

        private void GetPayment(List<DrpCharge> drpChargeList, decimal backPrice, decimal brokerage, List<DrpCharge> list, ReturnOrderType returnOrderType, bool selfBuy)
        {
            if (selfBuy) { return; }
            var incomeDrpCharge = drpChargeList.FirstOrDefault(x => x.Type == DrpChargeType.Payment && x.Side == DrpFinanceType.Income);
            if (incomeDrpCharge == null) { return; }
            DrpCharge drpCharge = new DrpCharge(incomeDrpCharge.UID, incomeDrpCharge.ShopID, incomeDrpCharge.PayID
               , incomeDrpCharge.OrderID, incomeDrpCharge.OrderItemID, DrpChargeType.Payment
               , returnOrderType == ReturnOrderType.ReturnAmount ? DrpFinanceType.Refund : DrpFinanceType.AfterSale, incomeDrpCharge.Rate, backPrice - brokerage);
            list.Add(drpCharge);
        }

        private decimal GetBrokerage(List<DrpCharge> drpChargeList, List<DrpCharge> refundDrpChargesList, DrpOrderItem item, int backquantity, DrpChargeType brokerageType, decimal backPrice, bool isLast, List<DrpCharge> list, ReturnOrderType returnOrderType, bool selfBuy)
        {
            decimal brokerage = 0m;
            var incomeDrpCharge = drpChargeList.FirstOrDefault(x => x.Type == brokerageType && x.Side == DrpFinanceType.Income);

            if (incomeDrpCharge == null) { return 0m; }

            var returnDrpCharges = refundDrpChargesList.Where(x => x.Type == brokerageType && x.Side != DrpFinanceType.Income).ToList();
            decimal _amount = (incomeDrpCharge.Amount - returnDrpCharges.Sum(x => x.Amount));
            brokerage = isLast ? (_amount) : Math.Floor(backPrice * incomeDrpCharge.Rate) / 100m;
            if (selfBuy)
            {
                brokerage = isLast ? _amount : (Math.Floor(_amount * 100 * backquantity) / (item.Quantity - item.ReturnQuantity) / 100);
            }

            long shopId = incomeDrpCharge.ShopID;
            if (!selfBuy)
            {
                DrpCharge paymentChage = drpChargeList.FirstOrDefault(x => x.Type == DrpChargeType.Payment);
                shopId = paymentChage.ShopID;
            }
            DrpCharge drpCharge = new DrpCharge(incomeDrpCharge.UID, shopId, incomeDrpCharge.PayID
                , incomeDrpCharge.OrderID, incomeDrpCharge.OrderItemID, brokerageType
                , returnOrderType == ReturnOrderType.ReturnAmount ? DrpFinanceType.Refund : DrpFinanceType.AfterSale, incomeDrpCharge.Rate, brokerage);
            list.Add(drpCharge);
            return brokerage;
        }

        /// <summary>
        /// 创建退款单 - old
        /// </summary>
        /// <param name="orderTradeNo"></param>
        /// <param name="user"></param>
        /// <param name="orderReturn"></param>
        private void CreateRefundOld(string orderTradeNo, CMSUserSModel user, ReturnOrder orderReturn)
        {
            var refundRequest = new Mc.PayCenter.Protocol.Std.RefundRequest()
            {
                RefundNo = orderReturn.RefundNo,
                OrderNo = orderTradeNo,
                Amount = orderReturn.ReturnAmount,
                OperatorUserId = user.ID,
                OperatorName = user.Name,
                RefundDes = orderReturn.ReturnReason
            };
            var refundResponse = Mc.PayCenter.Client.PayService.Instance.Refund(refundRequest);
            if (refundResponse.Code != (int)CodeEnum.Success)
            {
                throw new Exception(refundResponse.Message);
            }
        }

        /// <summary>
        /// 驳回
        /// </summary>
        /// <param name="id"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<Result> Reject(long id, long mallId, string reason, CMSUserSModel user, long groupId = 0)
        {
            var result = new Result();
            result.Message = "驳回成功";
            try
            {
                var historyBusiness = new OrderHistoryBusiness();
                using (var context = new EFContext())
                {

                    var orderReturn = context.ReturnOrders.Where(r => r.ID == id && (r.MallID == mallId)).FirstOrDefault();
                    if (orderReturn == null)
                    {
                        return Result.Error(CodeEnum.ParamError, "参数错误未查询到退单数据");
                    }
                    if (groupId > 0 && orderReturn.GroupID != groupId)
                    {
                        return Result.Error(CodeEnum.Error, "，当前无权操作");
                    }
                    if (orderReturn != null && orderReturn.ReturnOrderStatus == ReturnOrderStatus.Request)
                    {
                        orderReturn.ThirdPartyReturnOrderStatus = ThirdPartyReturnOrderStatus.Reject;
                        orderReturn.ReturnOrderStatus = ReturnOrderStatus.Reject;
                        orderReturn.CheckReturnTime = DateTime.Now;
                        orderReturn.UpdatorID = user.ID;
                        orderReturn.Updator = user.Name;
                        orderReturn.RejectReason = reason;
                        orderReturn.UpdateTime = DateTime.Now;
                        context.Update<ReturnOrder>(orderReturn);
                        var order = context.Orders.Where(r => r.ID == orderReturn.OrderID).FirstOrDefault();
                        var orderDetail = context.OrderDetails.Where(r => r.ID == orderReturn.OrderDetailID).FirstOrDefault();
                        var returnOrderDetails = context.OrderDetails.Where(r => r.SourceOrderDetailID == orderReturn.OrderDetailID &&
                                                                           r.OrderMode == OrderMode.ReplenishOrder &&
                                                                           r.ID == orderReturn.ReturnOrderDetailID &&
                                                                           r.OrderDetailStatus == OrderDetailStatus.Refunding &&
                                                                           r.Status == Mc.Mall.Enum.Status.Normal).ToList();
                        if (order == null)
                        {
                            throw new Exception("退款订单不存在");
                        }
                        if (returnOrderDetails.Count == 0)
                        {
                            throw new Exception("没有退款中的商品");
                        }

                        #region 先取消京东江湖售后单

                        if (order.ProductSource3TP == ProductSource3TP.JD)
                        {
                            var refund3TPMappings = Refund3TPMappingRep.GetList(x => x.ReturnOrderID == id);

                            if (refund3TPMappings != null && refund3TPMappings.Count > 0)
                            {
                                foreach (var refund3TPMapping in refund3TPMappings)
                                {
                                    #region 取消售后单

                                    SaleCancelRequest saleCancelRequest = new SaleCancelRequest(order.UID)
                                    {
                                        serviceId = refund3TPMapping.ServiceID
                                    };
                                    var saleCancelRes = JDOrderService.GetInstance.InvokeJDAPI<SaleCancelResponse>(saleCancelRequest, JDUrlConfig.SaleCancel);

                                    Refund3TPMappingRep.UpdateOne(x => x.ID == refund3TPMapping.ID, u => u.Set(x => x.ThirdPartyReturnOrderStatus, ThirdPartyReturnOrderStatus.Reject));

                                    #endregion
                                }
                            }
                        }

                        #endregion

                        #region 取消京东开普勒售后单
                        if (order.ProductSource3TP == ProductSource3TP.JDCPT)
                        {
                            var refund3TPMappings = Refund3TPMappingRep.GetList(x => x.ReturnOrderID == id);

                            if (refund3TPMappings != null && refund3TPMappings.Count > 0)
                            {
                                foreach (var refund3TPMapping in refund3TPMappings)
                                {
                                    #region 取消开普勒售后单
                                    CPT_CancelAfsServiceRequest cancelAfsServiceRequest = new CPT_CancelAfsServiceRequest()
                                    {
                                        ctpProtocol = JDCPTService.GetInstance.GetProtocol(ThirdApiType.JDCPT),
                                        cancelAfsServiceParam = new CancelAfsServiceParam()
                                        {
                                            pin = System.Configuration.ConfigurationManager.AppSettings["JDCPTOrder_Pin"],
                                            afsServiceId = Convert.ToInt64(refund3TPMapping.ServiceID)
                                        }
                                    };
                                    var saleCancelRes = CancelAfsServiceService.GetInstance.InvokeSync(cancelAfsServiceRequest, order.MallID, refund3TPMapping.ServiceID, ThirdApiType.JDCPT);

                                    Refund3TPMappingRep.UpdateOne(x => x.ID == refund3TPMapping.ID, u => u.Set(x => x.ThirdPartyReturnOrderStatus, ThirdPartyReturnOrderStatus.Reject));

                                    #endregion
                                }
                            }
                        }

                        #endregion

                        #region 取消京东VOP售后单
                        if (order.ProductSource3TP == ProductSource3TP.JDVOP)
                        {
                            var skuMapping = orderSkuMappingRep.Get(x => x.OrderID == order.ID && x.OrderDetailID == orderDetail.ID && x.ProductSource3TP == ProductSource3TP.JDVOP);
                            long jdOrderId = Convert.ToInt64(skuMapping.ThirdPartyOrderNo);
                            var cancelRes = JDVOPService.GetInstance.VopAfsCancelAfsApply(order.MallID, orderReturn.ID.ToString(), jdOrderId);
                            if (cancelRes.ResultCode != "604110" && (!cancelRes.Success || !cancelRes.Result))
                            {
                                throw new Exception("VOP售后单驳回失败，请联系系统管理员");
                            }
                        }

                        #endregion

                        //抖音退单审核
                        var res = await TiktokRefundApprove(order, orderReturn, false);
                        if (res.Code != CodeEnum.Success)
                        {
                            return res;
                        }


                        historyBusiness.AddOld(orderReturn.OrderID, user);

                        #region 判断是否订单是否还有其它正在退款的退款单

                        var allOtherReturnOrder = context.ReturnOrders.Where(x => x.OrderID == order.ID && x.ID != id &&
                                        (x.ReturnOrderStatus == ReturnOrderStatus.Approved
                                        || x.ReturnOrderStatus == ReturnOrderStatus.Delivering
                                        || x.ReturnOrderStatus == ReturnOrderStatus.Request
                                        || x.ReturnOrderStatus == ReturnOrderStatus.WaitReturn)).ToList();

                        if (allOtherReturnOrder.Count > 0)
                        {
                            order.IsRefunding = true;
                        }
                        else
                        {
                            order.IsRefunding = false;
                        }

                        #endregion
                        var backParkingFee = returnOrderDetails.Sum(x => x.BackParkingFee);
                        order.UpdatorID = user.ID;
                        order.Updator = user.Name;
                        order.UpdateTime = DateTime.Now;

                        order.TotalPoints2 = order.TotalPoints2 + Convert.ToDecimal(returnOrderDetails.Sum(r => r.BackPoints));
                        order.BackTotalPoints -= Convert.ToDecimal(returnOrderDetails.Sum(r => r.BackPoints));
                        order.BackTotalPrice -= Convert.ToDecimal(returnOrderDetails.Sum(r => r.BackPrice));
                        order.TotalPoints2 = order.TotalPoints - order.BackTotalPoints;
                        order.TotalPoints3 = order.TotalPoints2 + order.PostFeeToBonus;
                        order.TotalPrice2 = order.TotalPrice - order.BackTotalPrice;
                        order.TotalPrice3 = order.TotalPrice2 + order.PostFee;
                        order.BackParkingFee -= backParkingFee;
                        context.Update<Order>(order);

                        orderDetail.IsRefunding = false;
                        orderDetail.BackQuantity -= returnOrderDetails.Sum(x => x.BackQuantity);
                        orderDetail.BackPrice -= Convert.ToDouble(returnOrderDetails.Sum(x => x.BackPrice));
                        orderDetail.BackPoints -= Convert.ToDouble(returnOrderDetails.Sum(x => x.BackPoints));
                        orderDetail.SubTotalPrice2 = Convert.ToDouble(orderDetail.SubTotalPrice - Convert.ToDecimal(orderDetail.BackPrice));
                        orderDetail.SubTotalPoints2 = Convert.ToDouble(orderDetail.SubTotalPoints - Convert.ToDecimal(orderDetail.BackPoints));
                        orderDetail.BackParkingFee -= Convert.ToDecimal(returnOrderDetails.Sum(x => x.BackParkingFee));
                        context.Update<OrderDetail>(orderDetail);

                        foreach (var item in returnOrderDetails)
                        {
                            item.Status = Mc.Mall.Enum.Status.Deleted;
                            item.OrderDetailStatus = OrderDetailStatus.SystemClose;
                            item.Updator = user.Name;
                            item.UpdatorID = user.ID;
                            item.UpdateTime = DateTime.Now;
                            context.Update<OrderDetail>(item);
                        }
                        if (order.BackTotalPrice < 0 || order.BackTotalPoints < 0)
                        {
                            throw new Exception("驳回金额计算异常");
                        }
                        context.SaveChanges();
                        historyBusiness.AddNew();
                        foreach (var item in returnOrderDetails)
                        {
                            CancelOrderPromotionDetail(orderDetail, item, orderReturn);
                        }

                        historyBusiness.AddOneOrderHistory(order.ID, user.ID, user.Name, "驳回猫酷退款单", OrderOperateType.Refund_Reject);

                        #region 如果是自提的订单 sku全退 驳回需要 修改自提明细订单的状态
                        if (order.DeliverType == DeliverType.StorePickup)
                        {
                            UpdateOrderPickUpDetailStatus(order, orderDetail);
                        }
                        #endregion

                        #region 如果是电子券订单，需要解冻CouponOrderDetail

                        if (orderDetail.ProductPrepaidType == ProductPrepaidType.Coupon)
                        {
                            ProductCouponBusiness.GetInstance.ThawCouponByOrderDetailId(order.MallID, order.UID, order.UserName, (int)order.DataSource, orderDetail.ID);
                            var orderExpand = orderExpandRep.Get(x => x.OrderID == order.ID) ?? new OrderExpand();
                            if (orderExpand.ThawType == ThawTypeEnum.CouponVerify)
                            {
                                couponOrderThawTaskRep.InsertTask(order.MallID, order.ID, DateTime.Now, orderExpand.ThawType);
                            }
                        }

                        #endregion

                        //定制单
                        CancelCustomOrder(orderReturn, order, orderDetail, returnOrderDetails.FirstOrDefault(), user.ID, user.Name);

                        if (order.DeliveryMethod == DeliveryMethodEnum.Online_WxMini)
                        {
                            result.Message = "友情提示：退单驳回后，如果已经线上叫快递，则需要重新下快递单；";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        /// <summary>
        /// 如果是定制单 需要处理定制单
        /// </summary>
        /// <param name="orderReturn"></param>
        /// <param name="order"></param>
        /// <param name="orderDetail1"></param>
        /// <param name="orderDetail2"></param>
        private void CancelCustomOrder(ReturnOrder returnOrder, Order order, OrderDetail orderDetail, OrderDetail returnOrderDetail, long uid, string uName)
        {
            if (!CustomHelper.IsCustomOrder(order.OrderType)) { return; }
            var customOrder = customOrderRep.Get(x => x.OrderID == order.ID && x.OrderNo == order.OrderNo);
            var customOrderDetails = customOrderDetailRep.GetList(x => x.OrderID == order.ID && (x.COrderDetailStatus == COrderDetailStatus.Refunding || x.COrderDetailStatus == COrderDetailStatus.SaleAftering));

            double backServiceFee = Convert.ToDouble(Convert.ToDecimal(customOrder.BackServiceFee) - returnOrderDetail.BackServiceFee);
            double subTotalPrice = Convert.ToDouble(Convert.ToDecimal(customOrder.SubTotalPrice) + returnOrder.ReturnAmount);
            var currCOrderDetail = customOrderDetails.FirstOrDefault(x => x.OrderDetailID == orderDetail.ID);

            //只有是最后一笔才修改订单状态
            if (customOrderDetails.Count == 1)
            {
                COrderStatus customOrderStatus = returnOrder.ReturnOrderType == ReturnOrderType.ReturnAmount ? COrderStatus.UnCustom : COrderStatus.Accomplished;
                customOrderRep.UpdateOne(x => x.ID == customOrder.ID, x => x.Set(t => t.COrderStatus, customOrderStatus)
                .Set(t => t.SubTotalPrice, subTotalPrice).Set(t => t.BackServiceFee, backServiceFee)
                .Set(t => t.UpdatorID, uid).Set(t => t.Updator, uName).Set(t => t.UpdateTime, DateTime.Now));
            }
            else
            {
                customOrderRep.UpdateOne(x => x.ID == customOrder.ID, x => x
                   .Set(t => t.SubTotalPrice, subTotalPrice).Set(t => t.BackServiceFee, backServiceFee)
                   .Set(t => t.UpdatorID, uid).Set(t => t.Updator, uName).Set(t => t.UpdateTime, DateTime.Now));
            }
            double backServiceFee1 = Convert.ToDouble(Convert.ToDecimal(currCOrderDetail.BackServiceFee) - returnOrderDetail.BackServiceFee);
            double subTotalPrice1 = Convert.ToDouble(Convert.ToDecimal(currCOrderDetail.SubTotalPrice) + returnOrder.ReturnAmount);
            COrderDetailStatus corderDetailStatus = returnOrder.ReturnOrderType == ReturnOrderType.ReturnAmount ? COrderDetailStatus.UnCustom : COrderDetailStatus.Customed;

            customOrderDetailRep.UpdateOne(x => x.OrderDetailID == orderDetail.ID && x.OrderID == order.ID, x => x.Set(t => t.COrderDetailStatus, corderDetailStatus)
              .Set(t => t.SubTotalPrice, subTotalPrice1).Set(t => t.BackServiceFee, backServiceFee1)
              .Inc(t => t.BackQuantity, -returnOrderDetail.BackQuantity)
              .Set(t => t.UpdatorID, uid).Set(t => t.Updator, uName).Set(t => t.UpdateTime, DateTime.Now));


        }

        /// <summary>
        /// sku全退的情况 需要修改自提明细的状态
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="orderDetail"></param>
        private void UpdateOrderPickUpDetailStatus(Order order, OrderDetail orderDetail)
        {
            var pickUp = orderPickUpDetailRep.Get(o => o.OrderID == order.ID && o.OrderDetailID == orderDetail.ID && o.PickUpStatus == PickUpStatusEnum.NoUse);
            if (pickUp != null && pickUp.PickUpStatus != PickUpStatusEnum.Used)// 核销过后 不做调整
            {
                pickUp.PickUpStatus = PickUpStatusEnum.UnUse;
                orderPickUpDetailRep.UpdateOne(o => o.ID == pickUp.ID, pickUp);
                // 申请驳回 有自提有效期时修改提货提醒任务
                if (pickUp.Time > 0)
                {
                    ClientPickUpRemindMsgTaskBusiness.GetInstance.UpdateTask(order.MallID, order.ID, orderDetail.ID);
                }
            }

        }
        /// <summary>
        /// 取消退款 更新订单优惠明细
        /// </summary>
        /// <param name="orderDetail"></param>
        /// <param name="returnOrderDetail"></param>
        private void CancelOrderPromotionDetail(OrderDetail orderDetail, OrderDetail returnOrderDetail, ReturnOrder returnOrder)
        {
            var orderPromotionDetail = orderPromotionDetailRep.Get(o => o.OrderDetailId == orderDetail.ID && o.OrderID == orderDetail.OrderID && o.Type == OrderPromotionDetailType.Order);
            if (orderPromotionDetail == null || orderPromotionDetail.PromotionItems == null)
            {
                return;
            }
            var returnOrderPromotionDetail = orderPromotionDetailRep.Get(o => o.OrderDetailId == returnOrderDetail.ID && o.ReturnOrderID == returnOrder.ID && o.Type == OrderPromotionDetailType.OrderBack);
            if (returnOrderPromotionDetail == null || returnOrderPromotionDetail.PromotionItems == null)
            {
                return;
            }
            orderPromotionDetail.PromotionItems.ForEach(x =>
            {
                var info = returnOrderPromotionDetail.PromotionItems.FirstOrDefault(o => o.CouponCode == x.CouponCode && o.Type == x.Type && o.VCode == x.VCode);
                if (info != null)
                {
                    x.SubPromotionPrice += info.BackPromotionPrice;
                    x.SubPromotionPoints += info.BackPromotionPoints;
                    x.BackPromotionPrice -= info.BackPromotionPrice;
                    x.BackPromotionPoints -= info.BackPromotionPoints;
                    x.SubSCAmount += info.BackSCAmount;
                    x.BackSCAmount -= info.BackSCAmount;
                }
            });
            orderPromotionDetailRep.UpdateOne(o => o.ID == orderPromotionDetail.ID, orderPromotionDetail);
        }

        #region 退款

        /// <summary>
        ///  交易分账退还通知
        /// 是否已全额退款
        /// </summary>
        /// <param name="context"></param>
        /// <param name="orderReturn"></param>
        /// <param name="order"></param>
        public Result RebateRefundNotify(string TRReturnNo, string updateName = "支付中心")
        {
            //1.根据TRReturnNo找到 - TradeRebateReturn
            //2.根据TradeRebateReturn.OrderDetail 找到 RebateRecordType=RebateReturn的OrderDetailRebateR
            //3.根据OrderDetail找到RebateRecordType=Rebate的OrderDetailRebateOrl
            //3.根据RebateReturn的OrderDetailRebateR中的ReturnAmount加入到OrderDetailRebateOrl中的ReturnAmount中
            //5.设置TradeRebateReturn.TRReturnStatus=Returned
            Result result = new Result();

            #region 基础数据获取和校验

            var tradeRebateReturn = TradeRebateReturnRep.Get(x => x.TRReturnNo == TRReturnNo);

            if (tradeRebateReturn == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "未找到分账退还数据";
                return result;
            }

            if (tradeRebateReturn.TRReturnStatus == TRReturnStatus.Returned)
            {
                result.Code = CodeEnum.Error;
                result.Message = "对应分账退还已经完成";
                return result;
            }
            var orderDetailRebate_orl = OrderDetailRebateRep.GetList(x => x.OrderDetailID == tradeRebateReturn.OrderDetailID && x.RebateRecordType == RebateRecordType.Rebate);
            var orderDetailRebate_return = OrderDetailRebateRep.GetList(x => x.OrderDetailID == tradeRebateReturn.OrderDetailID && x.RebateRecordType == RebateRecordType.RebateReturn && x.TRReturnNo == TRReturnNo);

            #endregion

            List<OrderDetailRebate> toUpdateODRList = new List<OrderDetailRebate>();
            foreach (var oDRebateReturn in orderDetailRebate_return)
            {
                var oDRebate = orderDetailRebate_orl.FirstOrDefault(x => x.SubMchId == oDRebateReturn.SubMchId);

                if (oDRebate == null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "未找到分账记录RebateRecord数据，商户ID：" + oDRebateReturn.SubMchId;
                    return result;
                }
                if (oDRebate.ReturnAmount + oDRebateReturn.ReturnAmount > oDRebate.Amount)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "分账退还总金额不能大于分账金额，商户ID：" + oDRebateReturn.SubMchId;
                    return result;
                }
                oDRebate.ReturnAmount = oDRebate.ReturnAmount + oDRebateReturn.ReturnAmount;

                toUpdateODRList.Add(oDRebate);
            }

            foreach (var item in toUpdateODRList)
            {
                OrderDetailRebateRep.FindOneAndUpdate(x => x.ID == item.ID, u => u.Set(x => x.ReturnAmount, item.ReturnAmount));
            }

            //更新交易分账退还表
            TradeRebateReturnRep.FindOneAndUpdate(x => x.ID == tradeRebateReturn.ID, u => u
                .Set(x => x.Updator, updateName)
                .Set(x => x.UpdateTime, DateTime.Now)
                .Set(x => x.TRReturnStatus, TRReturnStatus.Returned));

            return result;
        }

        /// <returns></returns>
        /// 是否已全额退款
        /// </summary>
        /// <param name="context"></param>
        /// <param name="orderReturn"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        private bool IsAllRefunded(EFContext context, ReturnOrder orderReturn, Order order, List<OrderDetail> returnOrderDetailList, bool isNotify = false)
        {
            var isLastReturnOrder = false;
            //获取所有已经退款成功的退款单
            var orderAllDetails = context.OrderDetails.Where(r => r.OrderID == order.ID && r.OrderMode == OrderMode.Order &&
                                                                     r.Status == Mc.Mall.Enum.Status.Normal);

            var returnOrderDetails = context.OrderDetails.Where(r => r.OrderID == order.ID && r.OrderMode == OrderMode.ReplenishOrder &&
                                                              (r.OrderDetailStatus == OrderDetailStatus.Refunded || (!isNotify && r.OrderDetailStatus == OrderDetailStatus.RefundAudited)) &&
                                                              r.Status == Mc.Mall.Enum.Status.Normal);
            var returnCount = returnOrderDetails.ToList().Sum(o => o.BackQuantity) + returnOrderDetailList.ToList().Sum(o => o.BackQuantity);
            //根据数量判断是否时最后一笔
            if (returnCount == orderAllDetails.Sum(o => o.Quantity))
            {
                isLastReturnOrder = true;
            }

            return isLastReturnOrder;
        }

        /// <summary>
        /// 退款成功后，将退款订单信息保存在订单推送表中
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderReturn"></param>
        /// <param name="orderDetails"></param>
        private void KeepOrderRecorded(Order order, ReturnOrder orderReturn, List<OrderDetail> orderDetails)
        {
            //退款成功后将退款订单信息保存在订单推送表中（储值卡订单不会有退货，不要推储值卡订单数据给线下）
            if (order.IsPrepaidCard)
            {
                return;
            }
            Result aResult = AddOrderRecorded(orderReturn, order, orderDetails);
        }

        /// <summary>
        /// 添加 销售单上传任务
        /// </summary>
        /// <param name="order"></param>
        /// <param name="shopCode"></param>
        /// <param name="vipCode"></param>
        private void PostSaleTaskAdd(Order order, string shopCode, string vipCode)
        {
            Entity.Inventory.PostSalesTask pstModel = new Entity.Inventory.PostSalesTask()
            {
                CreateTime = DateTime.Now,
                ExecuteCount = 0,
                MallID = order.MallID,
                ShopID = order.ShopID,
                ShopCode = shopCode,
                OrderMode = OrderMode.ReplenishOrder,//退单
                OrderID = order.ID,
                OrderNo = order.OrderNo,
                ThirdType = order.InventoryThirdType.HasValue ? order.InventoryThirdType.Value : InventoryThirdType.Mall,
                VipCode = vipCode
            };
            PostSalesTaskRep.Insert(pstModel);
        }

        #endregion

        #region 退款成功后将退款订单信息保存在订单推送表中，ec.api中也有个类似的保存订单记录的方法
        /// <summary>
        /// 退款成功后将退款订单信息保存在订单推送表中
        /// </summary>
        /// <param name="roModel">退单实体</param>
        /// <param name="order">订单实体</param>
        /// <param name="orderDetails">对应的所有退单详情</param>
        /// <returns></returns>
        public Result AddOrderRecorded(ReturnOrder roModel, Order order, List<OrderDetail> orderDetails)
        {
            Result result = new Result();
            try
            {
                string posNum = "";

                //获取该商场设置的POS机号（注：一起提交的订单肯定都属于同一个商场）
                MallConfig mc = MallConfigRep.GetByMallID(order.MallID);
                if (mc != null && mc.ID > 0)
                {
                    posNum = mc.OrderNoPrefix;
                }

                //第三方流水号
                OpenEntity.AutoIncremented autoIncremented = AutoIncrementedRep.FindModifyOrAdd("OrderRecorded", "TPOrderNo", 1, order.MallID, 1);
                //不足9999则前面补0凑成4位，超过9999则直接累积
                string autoIncrementedTPOrderNo = autoIncremented.IncrementID > 9999 ? autoIncremented.IncrementID.ToString() : autoIncremented.IncrementID.ToString().PadLeft(4, '0');
                //{日期}{POS机号}{顺序号}
                string TpOrderDefNo = string.Format("{0}{1}{2}", autoIncremented.RelationValue, posNum, autoIncrementedTPOrderNo);

                OrderRecorded orderRecorded = new OrderRecorded();
                {
                    #region 订单详情
                    orderRecorded.OrderID = order.ID;
                    orderRecorded.OrderNo = order.OrderNo;
                    orderRecorded.OrderTradeNo = order.OrderTradeNo;
                    orderRecorded.UID = order.UID;
                    orderRecorded.TransportFormType = order.TransportFormType;
                    orderRecorded.DeliverType = order.DeliverType;
                    orderRecorded.SendAddress = order.SendAddress;
                    orderRecorded.Receiver = order.Receiver;
                    orderRecorded.ReceiverPhone = order.ReceiverPhone;
                    orderRecorded.Province = order.Province;
                    orderRecorded.City = order.City;
                    orderRecorded.District = order.District;
                    orderRecorded.ReceiveAddress = order.ReceiveAddress;
                    orderRecorded.ZipCode = order.ZipCode;
                    orderRecorded.UserRemark = order.UserRemark;
                    orderRecorded.InvoiceIssuedType = order.InvoiceIssuedType;
                    orderRecorded.InvoiceTitleType = order.InvoiceTitleType;
                    orderRecorded.InvoiceTitle = order.InvoiceTitle;
                    orderRecorded.InvoiceContent = order.InvoiceContent;
                    orderRecorded.InvoiceNO = order.InvoiceNO;
                    orderRecorded.ExpressComCode = order.ExpressComCode;
                    orderRecorded.ExpressComName = order.ExpressComName;
                    orderRecorded.ExpressNumber = order.ExpressNumber;
                    orderRecorded.TotalPrice = order.TotalPrice;
                    orderRecorded.PostFee = order.PostFee;
                    orderRecorded.TotalPrice3 = order.TotalPrice3;
                    orderRecorded.BackTotalPrice = roModel.ReturnAmount;
                    orderRecorded.OrderMode = OrderMode.ReplenishOrder;
                    orderRecorded.PayType = order.PayType;
                    orderRecorded.PayTime = order.PayTime;
                    orderRecorded.MallID = order.MallID;
                    orderRecorded.ShopID = order.ShopID;
                    orderRecorded.CreateTime = roModel.CreateTime;
                    orderRecorded.UpdateTime = roModel.UpdateTime;
                    orderRecorded.Status = roModel.Status;
                    orderRecorded.PayTypeName = DataDict.PayTypeDict[order.PayType];
                    //第三方流水号
                    orderRecorded.TPOrderNo = TpOrderDefNo;
                    //该订单是否为储值卡订单
                    orderRecorded.IsPrepaidCard = order.IsPrepaidCard;
                    //真实姓名和身份证号
                    orderRecorded.IdentityName = order.IdentityName;
                    orderRecorded.IdentityNo = order.IdentityNo;
                    //订单流水号前缀（POS机号）
                    orderRecorded.OrderNoPrefix = posNum;
                    #endregion
                };
                orderRecorded.OrderDetailRecordedList = orderDetails.Select(x => new OrderDetailRecorded
                {
                    #region 订单商品详情
                    OrderDetailID = x.ID,
                    OrderNo = x.OrderNo,
                    OrderTradeNo = x.OrderTradeNo,
                    UID = x.UID,
                    ProductID = x.ProductID,
                    ProductName = x.ProductName,
                    ProductSpecCode = x.ProductSpecCode,
                    PropertyIds = x.PropertyValueIds,
                    PropertyNames = x.PropertyNames,
                    PropertyValueIds = x.PropertyValueIds,
                    PropertyValueNames = x.PropertyValueNames,
                    SalePrice = x.SalePrice,
                    //市场价
                    MarketPrice = x.MarketPrice,
                    Quantity = x.Quantity,
                    SubTotalPrice = x.SubTotalPrice,
                    BackQuantity = x.BackQuantity,
                    BackPrice = x.BackPrice,
                    ClientRemark = x.ClientRemark,
                    ExpensesType = x.ExpensesType,
                    OrderMode = x.OrderMode,
                    MallID = x.MallID,
                    ShopID = x.ShopID,
                    //是否为储值卡商品
                    ProductPrepaidType = x.ProductPrepaidType,
                    ProductRemark1 = x.ProductRemark1,
                    ProductRemark2 = x.ProductRemark2,
                    CreateTime = x.CreateTime,
                    UpdateTime = x.UpdateTime
                    #endregion
                }).ToList();
                OrderRecordedRep.AddOrderRecorded(orderRecorded);
                result.Code = CodeEnum.Success;
                result.Message = "添加订单记录成功";
            }
            catch (Exception)
            {
                result.Code = CodeEnum.Error;
                result.Message = "添加订单记录出错";
            }
            return result;
        }

        #endregion


        /// <summary>
        /// 后台退款重试
        /// </summary>
        /// <param name="id"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result ReDelivered(long id, long mallId, CMSUserSModel user, long groupId = 0)
        {
            var result = new Result();

            bool locked = rep_Redis.LockeTake(id + "", "ReDelivered_");
            if (!locked)
            {
                result.Code = CodeEnum.Error;
                result.SetException(new Exception("正在处理，请稍后"));
                return result;
            }
            try
            {
                using (var context = new EFContext())
                {
                    #region 基础数据获取和校验
                    var orderReturn = context.ReturnOrders.Where(r => r.ID == id).FirstOrDefault();
                    if (orderReturn == null || orderReturn.ReturnOrderStatus != ReturnOrderStatus.ReturnFail)
                    {
                        rep_Redis.LockRelease(id + "", "ReDelivered_");
                        result.Code = CodeEnum.Error;
                        result.SetException(new Exception("抱歉，未找到指定退款单，或该退款单不可以重复退款"));
                        return result;
                    }
                    if (mallId > 0 && (orderReturn.MallID != mallId && orderReturn.SourceMallID != mallId))
                    {
                        rep_Redis.LockRelease(id + "", "ReDelivered_");
                        result.Code = CodeEnum.Error;
                        result.SetException(new Exception("当前无权限操作"));
                        return result;
                    }
                    if (groupId > 0 && (orderReturn.GroupID != groupId || orderReturn.SourceMallID > 0))
                    {
                        rep_Redis.LockRelease(id + "", "ReDelivered_");
                        result.Code = CodeEnum.Error;
                        result.SetException(new Exception("当前无权限操作"));
                        return result;
                    }
                    var order = context.Orders.FirstOrDefault(x => x.ID == orderReturn.OrderID);
                    var orderTrade = context.OrderTrades.FirstOrDefault(x => x.ID == order.OrderTradeID);

                    if (orderTrade == null)
                    {
                        rep_Redis.LockRelease(id + "", "ReDelivered_");
                        result.Code = CodeEnum.Error;
                        result.SetException(new Exception("未找到对应支付单"));
                        return result;
                    }

                    #endregion

                    //创建退款退款生成的退款单记录
                    var returnOrderRetry = returnOrderRecordRep.Get(x => x.ReturnOrderId == orderReturn.ID && x.Status == ReturnOrderRecordStatus.RefundFail);
                    if (returnOrderRetry == null)
                    {
                        rep_Redis.LockRelease(id + "", "ReDelivered_");
                        result.Code = CodeEnum.Error;
                        result.SetException(new Exception("没有找到 退款历史记录"));
                        return result;
                    }
                    //添加退款重试记录 
                    List<NewRefundRequest> newRefundRequests = new List<NewRefundRequest>();

                    NewRefundRequest request = JsonConvert.DeserializeObject<NewRefundRequest>(returnOrderRetry.ReqJson);
                    //需要重新赋值 returNO与补差单号 SubsidyReturnNo
                    request.RefundNo = _AutoIncrementedRep.GetRefundNo(order.MallID);
                    request.SharingReturnNo = string.IsNullOrWhiteSpace(request.SharingReturnNo) ? "" : AutoIncrementedRep.GetTRReturnNo(order.MallID, order.ShopID);
                    request.SubsidyReturnEntity.SubsidyReturnNo = string.IsNullOrWhiteSpace(request.SubsidyReturnEntity.SubsidyReturnNo) ? "" : AutoIncrementedRep.GetSubsibyReturnNo(order.MallID, order.ShopID);
                    var resultRefund = Mc.PayCenter.Client.PayService.Instance.Refund(request);
                    if (resultRefund.Code != 1)
                    {
                        throw new Exception(resultRefund.Message);
                    }
                    newRefundRequests.Add(request);

                    if (newRefundRequests.Count > 0)
                    {
                        //先删除历史
                        DelReturnOrderRetry(order.MallID, order.ShopID, orderReturn.ID);

                        AddReturnOrderRetry(order.MallID, order.ShopID, orderReturn.ID, newRefundRequests, new List<string> { resultRefund.Data.RefundId }, user);

                        orderReturn.ReturnOrderStatus = ReturnOrderStatus.WaitReturn;
                        orderReturn.UpdateTime = DateTime.Now;
                        orderReturn.Updator = user.Name;
                        orderReturn.UpdatorID = user.ID;
                        context.Update(orderReturn);
                        context.SaveChanges();
                    }

                }

                rep_Redis.LockRelease(id + "", "ReDelivered_");
            }
            catch (Exception ex)
            {
                rep_Redis.LockRelease(id + "", "ReDelivered_");
                result.SetException(ex);
            }
            return result;
        }


        /// <summary>
        /// 获取当前商户账户 判断余额是否足够
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <param name="payType"></param>
        /// <param name="amount"></param>
        /// <returns></returns>
        private Result<bool> JudgeShopBalance(long mallId, long shopId, PayType payType, decimal amount)
        {
            var result = new Result<bool>();
            result.Data = true;
            var respone = Mc.PayCenter.Client.PayService.Instance.FundBalanceQuery(new FundBalanceQueryRequest
            {
                MallId = mallId,
                ShopId = shopId,//ShopId 与MchId  二选一
                Channel = (int)payType,

            });
            //判断是否可以读取账户信息
            if (respone.Code == 1)
            {
                var balance = respone.Data.ChannelBalance.FirstOrDefault(x => x.Channel == (int)payType);

                //判断CanGetAmount是否可以获取账号余额
                if (balance != null && balance.CanGetAmount && amount > balance.AccountBalance)
                {
                    result.Data = false;
                }

            }
            return result;
        }

        /// <summary>
        /// 添加退款记录
        /// </summary>
        private void AddReturnOrderRetry(long mallId, long shopId, long returnOrderId, List<NewRefundRequest> requests, List<string> payCenterRefundIds, CMSUserSModel user)
        {
            List<ReturnOrderRecord> records = new List<ReturnOrderRecord>();
            int index = 0;
            foreach (var request in requests)
            {
                var returnOrderRetry = new ReturnOrderRecord();
                returnOrderRetry.MallId = mallId;
                returnOrderRetry.ShoppId = shopId;
                returnOrderRetry.ReturnNo = request.RefundNo;
                returnOrderRetry.ReturnOrderId = returnOrderId;
                returnOrderRetry.PayCenterRefundId = payCenterRefundIds[index];
                returnOrderRetry.SharingReturnNo = request.SharingReturnNo;
                returnOrderRetry.SubsidyReturnNo = request.SubsidyReturnEntity?.SubsidyReturnNo ?? "";
                returnOrderRetry.ReqJson = JsonConvert.SerializeObject(request);
                returnOrderRetry.Creator = user.Name;
                returnOrderRetry.CreatorId = user.ID;
                records.Add(returnOrderRetry);
                index++;
            }
            if (records.Count > 0)
            {
                returnOrderRecordRep.InsertBatch(records);
            }
        }

        /// <summary>
        /// 删除退款记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <param name="returnOrderId"></param>
        private void DelReturnOrderRetry(long mallId, long shopId, long returnOrderId)
        {
            returnOrderRecordRep.UpdateMany(x => x.MallId == mallId && x.ShoppId == shopId && x.ReturnOrderId == returnOrderId && x.Status == ReturnOrderRecordStatus.RefundFail, t => t.Set(x => x.Status, ReturnOrderRecordStatus.Delete).Set(x => x.UpdateTime, DateTime.Now));
        }

        /// <summary>
        /// 退款单标记已完成
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result RefundRemark(ReturnRemarkRequest request, CMSUserSModel user)
        {
            var result = new Result();
            if (request.ReturnOrderId == 0)
            {
                result.SetError("参数错误");
                return result;
            }
            if (string.IsNullOrWhiteSpace(request.DealMethod))
            {
                result.SetError("请输入处理方式");
                return result;
            }
            if (request.DealTime == null || request.DealTime == default(DateTime))
            {
                result.SetError("请选择处理时间");
                return result;
            }
            //加锁 此处的锁需要与退款重试保持一致
            bool locked = rep_Redis.LockeTake(request.ReturnOrderId + "", "ReDelivered_");
            if (!locked)
            {
                result.Code = CodeEnum.Error;
                result.SetException(new Exception("正在处理，请稍后"));
                return result;
            }
            var returnOrder = new ReturnOrder();
            var order = new Order();
            using (var context = new UnitOfWork())
            {
                returnOrder = context.ReturnOrderRep.Get(x => x.ID == request.ReturnOrderId);
                if (returnOrder != null)
                {
                    order = context.OrderRep.Get(x => x.ID == returnOrder.OrderID);
                }
            }
            if (returnOrder == null || returnOrder.ReturnOrderStatus != ReturnOrderStatus.ReturnFail)
            {
                rep_Redis.LockRelease(request.ReturnOrderId + "", "ReDelivered_");
                result.SetError("没有找到退款单");
                return result;
            }
            if (request.MallID > 0 && (returnOrder.MallID != request.MallID && returnOrder.SourceMallID != request.MallID))
            {
                rep_Redis.LockRelease(request.ReturnOrderId + "", "ReDelivered_");
                result.Code = CodeEnum.Error;
                result.SetException(new Exception("当前无权限操作"));
                return result;
            }
            if (request.GroupID > 0 && (returnOrder.GroupID != request.GroupID || returnOrder.SourceMallID > 0))
            {
                rep_Redis.LockRelease(request.ReturnOrderId + "", "ReDelivered_");
                result.Code = CodeEnum.Error;
                result.SetException(new Exception("当前无权限操作"));
                return result;
            }
            var returnRescord = returnOrderRecordRep.Get(x => x.ReturnOrderId == request.ReturnOrderId && x.Status == ReturnOrderRecordStatus.RefundFail);
            var refundNo = returnOrder.RefundNo;
            if (returnRescord != null)
            {
                refundNo = returnRescord.ReturnNo;
            }
            var req = new RefundNotifyRequest()
            {
                RefundNo = refundNo,
                RefundTime = DateTime.Now,
                Timestamp = DateTime.UtcNow.ToString(),
                Success = true,
                IsOffline = true
            };
            SaveRefundRemark(request, returnOrder, user);
            try
            {
                req.Sign = SignAndValidateHelper.SignRequest(req, BusinessConfig.ShoppingMallService_Secret);

                var response = Service.Client.APIClient.GetInstance.RefundNotifySigned(req);
                if (response.Code != (int)CodeEnum.Success)
                {
                    rep_Redis.LockRelease(request.ReturnOrderId + "", "ReDelivered_");
                    result.SetError($"标记失败：{response.Message}");
                    return result;
                }

                //添加解冻任务
                SaveThawTask(order);
            }
            catch (Exception e)
            {
                rep_Redis.LockRelease(request.ReturnOrderId + "", "ReDelivered_");
                result.SetError($"标记失败：{e.Message}");
                return result;
            }

            rep_Redis.LockRelease(request.ReturnOrderId + "", "ReDelivered_");
            return result;

        }

        /// <summary>
        ///退款失败标记后，该订单需要立即解冻
        /// </summary>
        /// <param name="order"></param>
        private void SaveThawTask(Order order)
        {
            if (string.IsNullOrEmpty(order.TradeRebateNo))
            {
                return;
            }
            var tradeRebat = tradeRebateRep.Get(x => x.OrderTradeID == order.OrderTradeID && x.ShopID == order.ShopID);
            if (tradeRebat == null) { return; }
            var task = thawTaskRep.Get(x => x.OrderTradeID == order.OrderTradeID && x.TradeRebateNo == tradeRebat.TradeRebateNo, readPreference: ReadPreference.PrimaryPreferred);
            if (task != null) { return; }
            #region 分账交易单解冻

            using (UnitOfWork work = new UnitOfWork())
            {
                //找到该商户维度下 没有确认收货且没有全额退款的 订单
                var unDisposeOrders = work.OrderRep.Get(x => x.TradeRebateNo == order.TradeRebateNo
                && (x.ReceiptTime.HasValue == false && x.LogisticsStatus != LogisticsStatus.Received && x.IsAllRefund == false));

                //如果不存在未确认收货且没有全额退款的订单，则表示所有订单都已经处理，需要解冻
                if (unDisposeOrders == null && order.DeliverType != DeliverType.Coupon)
                {
                    #region 创建一条解冻任务
                    TradeRebateThawTask thawTask = new TradeRebateThawTask()
                    {
                        TradeRebateNo = order.TradeRebateNo,
                        OrderTradeID = order.OrderTradeID,
                    };
                    thawTaskRep.Insert(thawTask);
                    #endregion
                }
            }
            #endregion
        }


        /// <summary>
        /// 获取退款单线下处理内容
        /// </summary>
        /// <param name="returnOrderId"></param>
        /// <returns></returns>
        public Result<GetRefundRemarkDomain> GetRefundRemark(long returnOrderId, long mallId)
        {
            var result = new Result<GetRefundRemarkDomain>();
            var entity = returnOrderExpandRep.Get(x => x.ReturnOrderId == returnOrderId);
            result.Data = new GetRefundRemarkDomain();
            if (entity != null)
            {
                result.Data.DealMethod = entity.DealMethod;
                result.Data.DealTime = entity.DealTime.ToString("yyyy-MM-dd HH:mm");
            }
            return result;
        }


        /// <summary>
        /// 保存下线退款内容
        /// </summary>
        /// <param name="request"></param>
        /// <param name="returnOrder"></param>
        /// <param name="user"></param>
        private void SaveRefundRemark(ReturnRemarkRequest request, ReturnOrder returnOrder, CMSUserSModel user)
        {
            var expand_entity = returnOrderExpandRep.Get(x => x.ReturnOrderId == returnOrder.ID);
            if (expand_entity == null)
            {
                var expand = new ReturnOrderExpand();
                expand.MallId = returnOrder.MallID;
                expand.ShoppId = returnOrder.ShopID;
                expand.ReturnNo = returnOrder.RefundNo;
                expand.ReturnOrderId = returnOrder.ID;
                expand.DealTime = request.DealTime;
                expand.DealMethod = request.DealMethod;
                expand.CreatorId = user.ID;
                expand.Creator = user.Name;
                returnOrderExpandRep.Insert(expand);
            }
            else
            {
                returnOrderExpandRep.UpdateOne(x => x.ReturnOrderId == returnOrder.ID,
                    x => x.Set(t => t.DealTime, request.DealTime)
                    .Set(t => t.DealMethod, request.DealMethod)
                    .Set(t => t.CreateTime, DateTime.Now)
                    .Set(t => t.Creator, user.Name)
                    .Set(t => t.CreatorId, user.ID));
            }
        }


        /// <summary>
        /// 退款订单手动处理(退款完成) 
        /// </summary>
        /// <param name="returnOrderId"></param>
        /// <returns></returns>
        public Result DealReturnOrderByHand(long returnOrderId)
        {
            var result = new Result();
            var returnOrder = new ReturnOrder();
            using (var context = new UnitOfWork())
            {
                returnOrder = context.ReturnOrderRep.Get(x => x.ID == returnOrderId);
            }
            if (returnOrder == null || returnOrder.ReturnOrderStatus != ReturnOrderStatus.WaitReturn)
            {
                result.SetError("没有找到退款单");
                return result;
            }
            var req = new RefundNotifyRequest()
            {
                RefundNo = returnOrder.RefundNo,
                RefundTime = DateTime.Now,
                Timestamp = DateTime.UtcNow.ToString(),
                Success = true,
                IsOffline = false
            };
            try
            {
                req.Sign = SignAndValidateHelper.SignRequest(req, BusinessConfig.ShoppingMallService_Secret);

                var response = Service.Client.APIClient.GetInstance.RefundNotifySigned(req);
                if (response.Code != (int)CodeEnum.Success)
                {
                    result.SetError($"手动处理失败：{response.Message}");
                    return result;
                }

            }
            catch (Exception e)
            {
                result.SetError($"手动处理失败：{e.Message}");
                return result;
            }

            return result;
        }

        #region Test Methods

        public Result<List<string>> GetCPTSaleOrder(long orderId)
        {
            var result = new Result<List<string>>();
            try
            {
                using (var context = new EFContext())
                {
                    #region 基础数据获取和校验
                    var order = context.Orders.Where(x => x.ID == orderId).FirstOrDefault();

                    var orderReturn = context.ReturnOrders.Where(r => r.OrderID == order.ID).OrderByDescending(x => x.ID).FirstOrDefault();

                    if (orderReturn == null)
                    {
                        throw new Exception("抱歉，未找到指定退款单");
                    }
                    if (order == null)
                    {
                        throw new Exception("抱歉，未找到对应订单");
                    }

                    #endregion

                    #region 开普勒售后单审核通过
                    if (order.ProductSource3TP == ProductSource3TP.JDCPT)
                    {
                        var refund3tpMappings = Refund3TPMappingRep.GetList(x => x.ReturnOrderID == orderReturn.ID);

                        if (refund3tpMappings.Any(x => string.IsNullOrEmpty(x.ServiceID)))
                        {
                            throw new Exception("第三方售后单数据还未准备完全，请稍后重试");
                        }

                        List<string> approveResultList = new List<string>();
                        foreach (var refund3tpMapping in refund3tpMappings)
                        {

                            CPT_GetAfsServiceDetailRequest serviceDetailRequest = new CPT_GetAfsServiceDetailRequest()
                            {
                                ctpProtocol = JDCPTService.GetInstance.GetProtocol(ThirdApiType.JDCPT),
                                afsServiceDetailParam = new AfsServiceDetailParam()
                                {
                                    pin = System.Configuration.ConfigurationManager.AppSettings["JDCPTOrder_Pin"],
                                    afsServiceId = Convert.ToInt64(refund3tpMapping.ServiceID)
                                }
                            };

                            var response = GetAfsServiceDetailService.GetInstance.InvokeSync(serviceDetailRequest, order.MallID, refund3tpMapping.ServiceID, ThirdApiType.JDCPT);

                            approveResultList.Add(response.apiResult);
                        }

                        result.Data = approveResultList;
                    }

                    #endregion

                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        #endregion

        /// <summary>
        /// 京东开普勒订单 第三方接口创建订单失败 手动给用户退款
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result JDOrderRefundByHand(JDOrderRefundByHandRequest request)
        {
            var result = new Result();

            //加锁 防止重复调用
            string lockKey = $"{request.OrderId}";
            string keyPreFix = "JDOrderRefundByHand";
            bool locked = rep_Redis.LockeTake(lockKey, keyPreFix);
            if (!locked)
            {
                result.SetError("正在处理，请稍后");
                return result;
            }
            Order order = null;
            List<OrderDetail> orderDetails = new List<OrderDetail>();
            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.Get(x => request.OrderId == x.ID);
                orderDetails = work.OrderDetailRep.GetList(x => request.OrderId == x.OrderID).ToList();
            }
            Result checkResult = CheckData(request, order, orderDetails);
            if (checkResult.Code != CodeEnum.Success)
            {
                rep_Redis.LockRelease(lockKey, keyPreFix);
                return checkResult;
            }

            foreach (var item in orderDetails)
            {
                if (item.Quantity == item.BackQuantity) continue;
                var req = new AutoRefundRequest()
                {
                    Timestamp = DateTime.UtcNow.ToString(),
                    MallID = order.MallID,
                    OrderID = request.OrderId,
                    OrderDetailID = item.ID,
                    ShopID = order.ShopID,
                    UID = order.UID,
                    UName = "System",
                    ReturnReason = request.RefundReason,
                    ReturnNote = "",
                    BackQuantity = item.Quantity - item.BackQuantity,
                    IsForce = true
                };
                req.Sign = SignAndValidateHelper.SignRequest(req, "shoppingmall");
                var res = ShoppingMall.Service.Client.APIClient.GetInstance.AutoRefundSigned(req);
                if (res.Code != 1)
                {
                    rep_Redis.LockRelease(lockKey, keyPreFix);
                    result.SetError("自动退款失败");
                    break;
                }
            }
            //设置order订单状态为已支付
            using (UnitOfWork work = new UnitOfWork())
            {
                var _order = work.OrderRep.Get(x => x.ID == request.OrderId);
                _order.OrderStatus = OrderStatus.Payed;
                work.OrderRep.Update(_order);
                work.Save();
            }
            rep_Redis.LockRelease(lockKey, keyPreFix);
            return result;


        }

        /// <summary>
        /// 可以手动退款的第三方渠道类别
        /// </summary>
        private readonly List<ProductSource3TP> canRefundByHandSource3TPList = new List<ProductSource3TP>() {
         ProductSource3TP.JDCPT,ProductSource3TP.JDVOP,
         ProductSource3TP.JDWorldwide
        };

        /// <summary>
        /// 可以手动退款的第三方订单状态
        /// </summary>
        private readonly List<ThirdPartyOrderStatus> canRefundByHandTpoStatusList = new List<ThirdPartyOrderStatus>() {
         ThirdPartyOrderStatus.CreateFailed,ThirdPartyOrderStatus.PayFailed
        };
        /// <summary>
        /// 数据校验
        /// </summary>
        /// <param name="request"></param>
        /// <param name="order"></param>
        /// <param name="orderDetails"></param>
        /// <returns></returns>
        private Result CheckData(JDOrderRefundByHandRequest request, Order order, List<OrderDetail> orderDetails)
        {
            var result = new Result();
            if (string.IsNullOrWhiteSpace(request.RefundReason))
            {
                result.SetError("请输入退款说明");
                return result;
            }
            if (order == null)
            {
                result.SetError("没有找到对应的订单");
                return result;
            }
            if (!canRefundByHandSource3TPList.Contains(order.ProductSource3TP))
            {
                result.SetError("仅支持 京东开普勒/京东全球购 订单");
                return result;
            }
            if (!canRefundByHandTpoStatusList.Contains(order.ThirdPartyOrderStatus))
            {
                result.SetError("第三方订单状态有更新，请核对后重试");
                return result;
            }
            if (orderDetails.Count == 0)
            {
                result.SetError("没有找到订单对应商品信息，请核信息对后重试");
                return result;
            }
            if (order.IsRefunding)
            {
                result.SetError("订单正在退款中，请稍后重试");
                return result;
            }
            if (order.IsAllRefund)
            {
                result.SetError("订单已全部退款，请核信息对后重试");
                return result;
            }
            return result;
        }

        /// <summary>
        /// 昂捷售后
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderReturn"></param>
        /// <param name="isLastReturnOrder"></param>
        private void RMISAfterSale(EFContext context, Order order, ReturnOrder orderReturn, bool isLastReturnOrder, List<OrderDetail> orderDetails, OrderDetail orderDetailOrl)
        {
            if (order.ProductSource3TP != ProductSource3TP.RMIS)
            {
                return;
            }

            //售后退货
            if (orderReturn.ReturnOrderType == ReturnOrderType.ReturnProduct)
            {
                RMISReturn(order, orderReturn, orderDetails);

            }
            //未发货前退款
            else
            {
                //昂捷自提订单 如已发货 需要走售后流程
                if (order.DeliverType == DeliverType.StorePickup && order.ThirdPartyOrderStatus == ThirdPartyOrderStatus.Send)
                {
                    RMISReturn(order, orderReturn, orderDetails);
                }
                else
                {
                    RMISRefund(context, order, orderDetailOrl, isLastReturnOrder);
                }
            }

        }

        /// <summary>
        /// 昂捷退货
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderReturn"></param>
        /// <param name="orderDetails"></param>
        private void RMISReturn(Order order, ReturnOrder orderReturn, List<OrderDetail> orderDetails)
        {
            var orderExpand = orderExpandRep.Get(x => x.OrderID == order.ID);
            //先调用【2.7.4增加销售退单接口】
            List<OrderPromotionDetail> orderPromotionDetails = orderPromotionDetailRep.GetList(x => x.OrderID == order.ID);
            var orderDetailExpandList = orderDetailExpandRep.GetList(x => x.OrderID == order.ID);
            MallConfig mallConfig = MallConfigRep.Get(x => x.MallID == order.MallID);
            var addRMISReturnOrderRes = RMIS_OrderService.GetInstance.RMIS_AddReturnSalesOrder<object>(orderReturn, order, mallConfig, orderExpand, orderDetails, MallConfigRep.GetByMallID, orderPromotionDetails, orderDetailExpandList);
            if (!addRMISReturnOrderRes.IsSuccess)
            {
                throw new Exception("昂捷增加销售退单失败：" + addRMISReturnOrderRes.Message);
            }

            //再调用【2.8.1商品销售单退货入库】
            var salesOrderEntryRes = RMIS_OrderService.GetInstance.RMIS_SalesOrderEntry<object>(orderReturn.MallID, orderReturn.RefundNo);
            if (!salesOrderEntryRes.IsSuccess)
            {
                throw new Exception("昂捷退货入库失败：" + salesOrderEntryRes.Message);
            }
        }

        /// <summary>
        /// 昂捷退款
        /// </summary>
        /// <param name="context"></param>
        /// <param name="order"></param>
        /// <param name="orderDetailOrl"></param>
        /// <param name="isLastReturnOrder"></param>
        private void RMISRefund(EFContext context, Order order, OrderDetail orderDetailOrl, bool isLastReturnOrder)
        {

            if (isLastReturnOrder)
            {
                //未发货全部退款，调用【2.7.3取消销售订单】
                var returnSalesOrderRes = RMIS_OrderService.GetInstance.ReturnSalesOrder<object>(order);
                if (!returnSalesOrderRes.IsSuccess)
                {
                    throw new Exception("昂捷取消销售订单失败：" + returnSalesOrderRes.Message);
                }
            }
            else
            {
                var orderExpand = orderExpandRep.Get(x => x.OrderID == order.ID);
                var orderDetailExpandList = orderDetailExpandRep.GetList(x => x.OrderID == order.ID);
                //未发货部分退款，调用【2.7.2修改销售订单】
                var orderAllDetails = context.OrderDetails.Where(r => r.OrderID == order.ID && r.OrderMode == OrderMode.Order &&
                                                     r.Status == Mc.Mall.Enum.Status.Normal).ToList();
                List<OrderPromotionDetail> orderPromotionDetails = orderPromotionDetailRep.GetList(x => x.OrderID == order.ID && x.Type == OrderPromotionDetailType.Order);
                var returnOrderDetailIds = context.ReturnOrders.Where(x => x.OrderID == order.ID && (x.ReturnOrderStatus != ReturnOrderStatus.Canceled && x.ReturnOrderStatus != ReturnOrderStatus.WaitReturn && x.ReturnOrderStatus != ReturnOrderStatus.Returned)).Select(x => x.ReturnOrderDetailID).ToList();
                var returnOrderDetails = context.OrderDetails.Where(x => x.OrderID == order.ID && x.OrderMode == OrderMode.ReplenishOrder && returnOrderDetailIds.Contains(x.ID)).ToList();
                List<OrderPromotionDetail> returnOrderPromotionDetails = orderPromotionDetailRep.GetList(x => x.OrderID == order.ID && x.Type == OrderPromotionDetailType.OrderBack && returnOrderDetailIds.Contains(x.OrderDetailId));
                MallConfig mallConfig = MallConfigRep.Get(x => x.MallID == order.MallID);
                var updateSalesOrderRes = RMIS_OrderService.GetInstance.UpdateSalesOrder<object>(order, mallConfig, orderExpand, orderAllDetails, orderDetailOrl, MallConfigRep.GetByMallID, orderPromotionDetails, orderDetailExpandList, returnOrderDetails, returnOrderPromotionDetails);
                if (!updateSalesOrderRes.IsSuccess)
                {
                    throw new Exception("昂捷修改销售订单失败：" + updateSalesOrderRes.Message);
                }
            }
        }



        /// <summary>
        /// 手动退款 仅内部人员使用
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        public async Task<Result> RefundByHand(RefundByHandReuqest reuqest)
        {
            var result = new Result();
            if (string.IsNullOrWhiteSpace(reuqest.OrderNo))
            {
                result.SetError("订单号不能为空");
                return result;
            }
            if (string.IsNullOrWhiteSpace(reuqest.Reason))
            {
                result.SetError("退款原因不能");
                return result;
            }
            if (reuqest.OrderDetailId <= 0)
            {
                result.SetError("请选择退款商品");
                return result;
            }
            if (reuqest.Qty <= 0)
            {
                result.SetError("商品数量必须大于0");
                return result;
            }

            Order order = null;
            OrderDetail orderDetail = null;
            Product product;
            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.Get(x => x.OrderNo == reuqest.OrderNo);
                if (order == null)
                {
                    result.SetError("订单号有误");
                    return result;
                }
                if (order.OrderStatus == OrderStatus.Unpay || order.OrderStatus == OrderStatus.SystemClose || order.OrderStatus == OrderStatus.AuditClose)
                {
                    result.SetError("订单不可退款，请检查");
                    return result;
                }
                //if (order.OrderStatus == OrderStatus.Send)
                //{
                //    result.SetError("订单已发货，请确认收货后重试");
                //    return result;
                //}
                if (order.IsRefunding)
                {
                    result.SetError("订单正在退款，请稍后执行");
                    return result;
                }

                if (order.IsAllRefund)
                {
                    result.SetError("订单已经全退款，请勿重复操作");
                    return result;
                }
                orderDetail = work.OrderDetailRep.Get(x => x.OrderID == order.ID && reuqest.OrderDetailId == x.ID && !x.IsAllRefund && x.OrderMode == OrderMode.Order);
                if (orderDetail == null)
                {
                    result.SetError("无可退商品，请检查");
                    return result;
                }
                product = work.ProductRep.Get(orderDetail.ProductID);
            }
            if (reuqest.Qty > orderDetail.Quantity - orderDetail.BackQuantity)
            {
                result.SetError("不能超过可退数量");
                return result;
            }
            if (orderDetail.Quantity - orderDetail.BackQuantity == 0)
            {
                result.SetError("无可退商品，请检查");
                return result;
            }

            //如果是海库的订单需要先取消海库的发货单
            result = await CancelHKOrder(order, product, reuqest.Reason);
            if (result.Code != CodeEnum.Success)
            {
                return result;
            }
            var request = new AutoRefundRequest()
            {
                Timestamp = DateTime.UtcNow.ToString(),
                MallID = order.MallID,
                OrderID = order.ID,
                OrderDetailID = orderDetail.ID,
                ShopID = order.ID,
                UID = 0,
                UName = "系统自动退款",
                ReturnReason = reuqest.Reason,
                ReturnNote = "",
                BackQuantity = reuqest.Qty,
                IsForce = true
            };
            request.Sign = SignAndValidateHelper.SignRequest(request, "shoppingmall");
            var res = ShoppingMall.Service.Client.APIClient.GetInstance.AutoRefundSigned(request);
            if (res.Code != 1)
            {
                result.SetError(res.Message);
                return result;
            }
            return result;
        }

        public async Task<Result> CancelHKOrder(Order order, Product product, string reason)
        {
            if (order.ProductSource3TP != ProductSource3TP.JDInternational) { return Result.Success(); }
            var hkCancelRequest = new ThirdParty.Service.Impl.HKECM.Request.HKECMOrderCancelRequest()
            {
                WarehouseCode = product.WarehouseCode,
                OrderCode = order.OrderNo,
                OrderType = "JYCK",
                CancelReason = reason
            };
            HKECMOrderCancelResponse hkCancelResponse = await HKECMOrderCancelService.GetInstance.Execute(hkCancelRequest, order.MallID, order.ID + "").ConfigureAwait(false);
            if (!hkCancelResponse.IsSuccess)
            {
                return Result.Error(CodeEnum.Error, $"海库发货单取消失败:{hkCancelResponse.ErrorCode}-{hkCancelResponse.ErrorMsg}");
            }
            return Result.Success();
        }

        /// <summary>
        /// 根据订单号获取订单商品信息
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        public Result GetOrderProduct(string orderNo)
        {
            var result = new Result<List<GetOrderProductDto>>();
            using (UnitOfWork work = new UnitOfWork())
            {
                var data = work.OrderDetailRep.GetList(x => x.OrderNo == orderNo && x.OrderMode == OrderMode.Order).Select(x => new GetOrderProductDto
                {
                    OrderDetailId = x.ID,
                    ProductName = x.ProductName,
                    ProductCode = x.ProductCode,
                    ProductSpecCode = x.ProductSpecCode,
                    PropertyValueNames = x.PropertyValueNames,
                    Qty = x.Quantity - x.BackQuantity
                }).ToList();
                result.Data = data;
            }
            return result;
        }


        #region 退运费
        /// <summary>
        /// 手动退运费 仅内部人员使用
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        public Result RefundPostFee(RefundByHandReuqest reuqest)
        {
            var result = new Result();
            if (string.IsNullOrWhiteSpace(reuqest.OrderNo))
            {
                result.SetError("订单号不能为空");
                return result;
            }
            if (string.IsNullOrWhiteSpace(reuqest.Reason))
            {
                result.SetError("退款原因不能");
                return result;
            }
            if (reuqest.OrderDetailId <= 0)
            {
                result.SetError("请选择退款商品");
                return result;
            }

            Order order = null;
            OrderDetail orderDetail = null;
            OrderTrade orderTrade = null;
            ReturnOrder orderReturn = null;
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    order = work.OrderRep.Get(x => x.OrderNo == reuqest.OrderNo);
                    if (order == null)
                    {
                        result.SetError("订单号有误");
                        return result;
                    }
                    if (order.OrderStatus == OrderStatus.Unpay || order.OrderStatus == OrderStatus.SystemClose || order.OrderStatus == OrderStatus.AuditClose)
                    {
                        result.SetError("订单不可退款，请检查");
                        return result;
                    }
                    if (order.IsRefunding)
                    {
                        result.SetError("订单正在退款，请稍后执行");
                        return result;
                    }

                    orderDetail = work.OrderDetailRep.Get(x => x.OrderID == order.ID && reuqest.OrderDetailId == x.ID && x.OrderMode == OrderMode.Order);
                    if (orderDetail == null)
                    {
                        result.SetError("无可退商品，请检查");
                        return result;
                    }
                    if (order.PostFee - order.BackPostFee == 0)
                    {
                        result.SetError("无运费可退，请检查");
                        return result;
                    }

                    orderTrade = work.orderTradeRep.Get(x => x.ID == order.OrderTradeID);
                    orderReturn = GetRefund(work, order, orderDetail, reuqest.Reason);
                }

                CreateRefund(order, new CMSUserSModel
                {
                    ID = 0,
                    Name = "系统操作"
                }, orderReturn, orderTrade, 0, 0, 0, true);
            }
            catch (Exception ex)
            {
                result.SetError(ex.Message);
            }

            return result;
        }

        private ReturnOrder GetRefund(UnitOfWork work, Order order, OrderDetail orderDetail, string refundReason)
        {
            var nowTime = DateTime.Now;
            var shop = GetShop(order.MallID, order.ShopID);
            ReturnOrder returnOrder = new ReturnOrder()
            {
                ApplyReturnTime = nowTime,
                OrderID = order.ID,
                OrderDetailID = orderDetail.ID,
                OrderNo = order.OrderNo,
                RefundNo = AutoIncrementedBusiness.GetInstance.GetOrderRefundNo(order.MallID),
                ShopName = shop.ShopName,
                ReturnNote = "",
                ReturnReason = refundReason,
                Status = Status.Normal,
                ReturnOrderStatus = ReturnOrderStatus.WaitReturn,
                MallID = order.MallID,
                ShopID = order.ShopID,
                UID = order.UID,
                CreateTime = nowTime,
                UpdateTime = nowTime,
                Updator = "系统自动",
                UpdatorID = 0,
                ReturnAmount = 0,//退款金额需要在下面综合计算
                ReturnBonus = 0, //退还积分需要在下面综合计算
                ReturnOrderType = ReturnOrderType.ReturnProduct,//是受理前的申请退款，还是受理后的申请售后
                ThirdPartyReturnOrderStatus = ThirdPartyReturnOrderStatus.Request,
            };

            OrderDetail returnOrderDetail = GetReturnOrderDetail(work, order, orderDetail);
            order.BackTotalPrice += Convert.ToDecimal(returnOrderDetail.BackPrice);
            returnOrder.ReturnAmount = Convert.ToDecimal(returnOrderDetail.BackPrice);
            returnOrderDetail = work.OrderDetailRep.GetList(x => x.SourceOrderDetailID == orderDetail.ID && x.OrderMode == OrderMode.ReplenishOrder).OrderByDescending(x => x.CreateTime).FirstOrDefault();
            returnOrder.ReturnOrderDetailID = returnOrderDetail.ID;
            order.TotalPrice2 = order.TotalPrice - order.BackTotalPrice;
            order.TotalPrice3 = order.TotalPrice2 + order.PostFee;

            order.IsRefunding = true;//表示当前订单正在退款
            order.UpdateTime = DateTime.Now;
            order.Updator = "系统操作";
            OrderBusiness.GetInstance.AddOneOrderHistory(order.ID, 0, "系统操作", "创建猫酷退运费单", OrderOperateType.Refund_Create);
            //修改订单退单数据
            var res = work.OrderRep.Update(order);
            work.Save();
            orderDetail.BackPrice += returnOrderDetail.BackPrice;
            orderDetail.SubTotalPrice2 = Convert.ToDouble(orderDetail.SubTotalPrice - Convert.ToDecimal(orderDetail.BackPrice));
            orderDetail.UpdateTime = DateTime.Now;
            orderDetail.Updator = "系统操作";
            work.OrderDetailRep.Update(orderDetail);
            work.Save();

            order.BackTotalPrice += order.PostFee;
            order.BackPostFee += order.PostFee;
            returnOrder.ReturnAmount += order.PostFee; //退还运费金额    
            work.ReturnOrderRep.Insert(returnOrder);
            work.OrderRep.Update(order);
            work.Save();
            return returnOrder;
        }

        private OrderDetail GetReturnOrderDetail(UnitOfWork work, Order order, OrderDetail orderDetail)
        {
            var returnOrderDetail = new OrderDetail()
            {
                BackPoints = 0,
                BackPrice = 0,
                BackQuantity = orderDetail.Quantity - orderDetail.BackQuantity,
                ClientRemark = orderDetail.ClientRemark,
                DiscountPrice = orderDetail.DiscountPrice,
                ExpensesType = orderDetail.ExpensesType,
                InventoryThirdType = orderDetail.InventoryThirdType,
                MallID = orderDetail.MallID,
                MarketPrice = orderDetail.MarketPrice,
                OrderDetailStatus = OrderDetailStatus.RefundAudited,//自动退款时，直接将状态修改为退款已审核
                OrderID = orderDetail.OrderID,
                OrderMode = OrderMode.ReplenishOrder,
                OrderNo = orderDetail.OrderNo,
                OrderProcessState = orderDetail.OrderProcessState,
                OrderTradeID = 0,
                OrderTradeNo = "",
                Points = orderDetail.Points,
                Price = orderDetail.Price,
                ProductCode = orderDetail.ProductCode,
                ProductPrepaidType = orderDetail.ProductPrepaidType,
                ProductID = orderDetail.ProductID,
                ProductName = orderDetail.ProductName,
                ProductRemark1 = orderDetail.ProductRemark1,
                ProductRemark2 = orderDetail.ProductRemark2,
                ProductSpecCode = orderDetail.ProductSpecCode,
                PropertyIds = orderDetail.PropertyIds,
                PropertyNames = orderDetail.PropertyNames,
                PropertyValueIds = orderDetail.PropertyValueIds,
                PropertyValueNames = orderDetail.PropertyValueNames,
                Quantity = orderDetail.Quantity,
                SalePrice = orderDetail.SalePrice,
                ShopID = orderDetail.ShopID,
                SourceOrderDetailID = orderDetail.ID,
                Status = Mc.Mall.Enum.Status.Normal,
                SubTotalPoints = 0,
                SubTotalPoints2 = 0,
                SubTotalPrice = 0,
                SubTotalPrice2 = 0,
                UID = order.UID,
                VipCode = orderDetail.VipCode,
                OrlSalePoint = orderDetail.OrlSalePoint,
                OrlSalePrice = orderDetail.OrlSalePrice
            };
            work.OrderDetailRep.Insert(returnOrderDetail);
            work.Save();
            return returnOrderDetail;
        }

        public ShopShowConfig GetShop(long mallID, long shopID)
        {
            #region 兼容虚拟商户
            if (shopID == BusinessConfig.VirtulShopID)
            {
                var virtulShopName = ShopShowConfigBusiness.GetInstance.GetVirtulShopName(mallID);
                return new ShopShowConfig() { MallID = mallID, ID = BusinessConfig.VirtulShopID, ShopName = virtulShopName };
            }
            #endregion

            var shopShowConfig = shopShowConfigRep.Get(x => x.MallID == mallID && x.ShopID == shopID);

            return shopShowConfig;
        }
        #endregion


        /// <summary>
        /// 批量确认退款
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<Result> DeliveredBatch(BatchDeliveredRequest request, CMSUserSModel user)
        {
            Result result = new Result();
            if (request == null || request.IdList.Count == 0)
            {
                result.SetError("请选择退款单");
                return result;
            }

            //最多10条数据，由于退款单需要计算最后一笔（计算运费） 故需要排队处理 
            foreach (var id in request.IdList)
            {
                int index = request.IdList.IndexOf(id);
                result = await Delivered(id, request.MallID, user, groupId: request.GroupID);
                if (result.Code != CodeEnum.Success) { result.Message = $"第{index + 1}笔退单有误：{result.Message}"; }
            }

            return result;
        }



        /// <summary>
        /// C端接口地址
        /// </summary>
        public static readonly string Client_Base_Url = System.Configuration.ConfigurationManager.AppSettings[nameof(Client_Base_Url)];

        /// <summary>
        /// 抖音后台强制退款功能
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<Result> RefundForceForTiktok(RefundForceForTiktokRequest request, CMSUserSModel currentCMSUser)
        {
            Result result = new Result();
            Order order = null;
            OrderDetail orderDetail = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                order = await work.OrderRep.GetAsync(x => x.MallID == request.MallID && x.ID == request.OrderID);
                if (order != null)
                {
                    orderDetail = await work.OrderDetailRep.GetAsync(x => x.OrderID == order.ID && x.OrderMode == OrderMode.Order);
                }
            }
            if (order == null)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误，未查询到订单信息";
                return result;
            }
            string lockPrefix = "tt_r";
            var hadLock = rep_Redis.LockeTake(order.OrderNo, lockPrefix, 5);
            if (!hadLock)
            {
                result.Code = CodeEnum.Error;
                result.Message = "当前订单正在处理，请稍后";
                return result;
            }
            if (order.IsRefunding)
            {
                result.Code = CodeEnum.Error;
                result.Message = "当前正在退款中，请处理后操作";
                rep_Redis.LockRelease(order.OrderNo, lockPrefix);
                return result;
            }
            List<CouponOrderDetail> couponOrderDetails = new List<CouponOrderDetail>();
            if (order.OrderType == OrderType.TiktokCode)
            {
                couponOrderDetails = couponOrderDetailRep.GetList(x => x.OrderID == order.ID && x.OrderDetailID == orderDetail.ID && x.CancelSyncStatus == 1 && x.CODetailStatus == CODetailStatus.Used);
            }
            else
            {
                couponOrderDetails = couponOrderDetailRep.GetList(x => x.OrderID == order.ID && x.OrderDetailID == orderDetail.ID && x.CancelSyncStatus == 1 && x.CODetailStatus == CODetailStatus.Sent);
            }
            if (couponOrderDetails.Count == 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "暂无可退券";
                rep_Redis.LockRelease(order.OrderNo, lockPrefix);
                return result;
            }
            if (orderDetail.BackQuantity >= orderDetail.Quantity)
            {
                result.Code = CodeEnum.Error;
                result.Message = "暂无可退数量";
                rep_Redis.LockRelease(order.OrderNo, lockPrefix);
                return result;
            }
            int backQuantity = couponOrderDetails.Count;
            List<string> freezedBusIds = new List<string>();
            if (order.OrderType != OrderType.TiktokCode)
            {
                var allBusIds = couponOrderDetails.Select(x => x.BusinessID).ToList();
                var req = new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CheckCancelByBusinessIDsParam()
                {
                    MallID = request.MallID,
                    UID = order.UID,
                    BussinessIDs = allBusIds
                };

                var checkCancelRes = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CheckCancelByBusinessIDs(req);
                if (checkCancelRes.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "校验券是否可冻结接口失败:" + checkCancelRes.Message;
                    rep_Redis.LockRelease(order.OrderNo, lockPrefix);
                    return result;
                }
                if (checkCancelRes.Data.Count != allBusIds.Count)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "退单失败:可退券码数量不足";
                    rep_Redis.LockRelease(order.OrderNo, lockPrefix);
                    return result;
                }
                freezedBusIds = OrderCouponBusiness.GetInstance.FreezeCouponByBusinesIds(order.MallID, order.UID, order.UserName, (int)order.DataSource, allBusIds);
                if (freezedBusIds.Count != allBusIds.Count)
                {
                    //冻结数量不对，需要解冻已经冻结的券
                    OrderCouponBusiness.GetInstance.ThawCouponByBusinesIds(order.MallID, order.UID, order.UserName, (int)order.DataSource, freezedBusIds);
                    result.Code = CodeEnum.Error;
                    result.Message = "退单失败:券冻结失败";
                    rep_Redis.LockRelease(order.OrderNo, lockPrefix);
                    return result;
                }
            }
            var refundReq = new AutoRefundRequest();
            refundReq.BackQuantity = backQuantity;
            refundReq.UID = order.UID;
            refundReq.MallID = order.MallID;
            refundReq.OrderID = order.ID;
            refundReq.OrderDetailID = orderDetail.ID;
            refundReq.ShopID = order.ShopID;
            refundReq.ReturnNote = "后台退款";
            refundReq.ReturnReason = "协商一致退款";
            refundReq.Timestamp = DateTime.UtcNow.ToString();
            refundReq.Sign = SignAndValidateHelper.SignRequest(request, "shoppingmall");
            long returnOrderId = 0;
            try
            {
                var refundRes = Service.Client.APIClient.GetInstance.AddRefundOrderSigned(refundReq);
                if (refundRes.Code != 1)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = refundRes.Message;
                    rep_Redis.LockRelease(order.OrderNo, lockPrefix);
                    return result;
                }
                returnOrderId = refundRes.Data.ReturnOrderID;
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.Error;
                result.Message = "添加退单失败";
                //冻结数量不对，需要解冻已经冻结的券
                if (order.OrderType != OrderType.TiktokCode)
                {
                    OrderCouponBusiness.GetInstance.ThawCouponByBusinesIds(order.MallID, order.UID, order.UserName, (int)order.DataSource, freezedBusIds);
                }
                rep_Redis.LockRelease(order.OrderNo, lockPrefix);
                return result;
            }

            ReturnOrder orderReturn = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                orderReturn = await work.ReturnOrderRep.GetAsync(x => x.ID == returnOrderId);
            }
            if (orderReturn == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "获取退单失败";
                rep_Redis.LockRelease(order.OrderNo, lockPrefix);
                return result;
            }
            var config = tiktokAppletConfigRep.GetByMallID(order.MallID);
            Result<string> tiktokRefundRes = await TiktokRefund(order, couponOrderDetails, orderReturn, config);
            if (tiktokRefundRes.Code != CodeEnum.Success)
            {
                result.Code = CodeEnum.Error;
                result.Message = tiktokRefundRes.Message;
                rep_Redis.LockRelease(order.OrderNo, lockPrefix);
                return result;
            }
            if (order.OrderType == OrderType.TiktokCode)
            {
                var couponDetailIds = couponOrderDetails.Select(x => x.ID).ToList();
                couponOrderDetailRep.UpdateMany(x => couponDetailIds.Contains(x.ID), x => x.Set(t => t.CODetailStatus, CODetailStatus.Freezed)
                .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, currentCMSUser.Name).Set(t => t.UpdatorID, currentCMSUser.ID));
            }

            var refund_id = tiktokRefundRes.Data;
            var refundOrder = new TiktokAppletRefund();
            refundOrder.MallID = order.MallID;
            refundOrder.OrderID = order.ID;
            refundOrder.OrderDetailID = orderDetail.ID;
            refundOrder.AppID = config.AppID;
            refundOrder.RefundSource = 0;
            refundOrder.TiktokRefundID = refund_id;
            refundOrder.RefundOrderID = orderReturn.ID;
            refundOrder.PayRefundOrderID = orderReturn.RefundNo;
            refundOrder.OpenID = "";
            refundOrder.CreateRefundTime = DateTime.Now;
            refundOrder.RefundAuditDeadline = DateTime.Now;
            refundOrder.NeedRefundAudit = 2;
            tiktokAppletRefundRep.Insert(refundOrder);

            var res = Service.Client.APIClient.GetInstance.AutoApproveAndDelivered(new ContractModel.ReturnOrder.Request.AutoApproveAndDeliveredRequest
            {
                OrderReturnID = orderReturn.ID
            });
            if (res.Code != 1)
            {
                result.Code = CodeEnum.Error;
                result.Message = "自动审批失败：" + res.Message;
            }
            var refundNotifyReq = new RefundNotifyRequest()
            {
                RefundNo = orderReturn.RefundNo,
                RefundTime = DateTime.Now,
                Timestamp = DateTime.UtcNow.ToString(),
                Success = true
            };
            refundNotifyReq.Sign = SignAndValidateHelper.SignRequest(request, "shoppingmall");
            Service.Client.APIClient.GetInstance.RefundNotifySigned(refundNotifyReq);
            rep_Redis.LockRelease(order.OrderNo, lockPrefix);
            return result;
        }

        /// <summary>
        /// 抖音退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="couponOrderDetails"></param>
        /// <param name="orderReturn"></param>
        /// <param name="config"></param>
        /// <returns></returns>
        private async Task<Result<string>> TiktokRefund(Order order, List<CouponOrderDetail> couponOrderDetails, ReturnOrder orderReturn, TiktokAppletConfig config)
        {
            var result = new Result<string>();
            //订单详情页面
            var tiktokRefundReq = new CreateRefundRequest
            {
                NotifyUrl = "",
                OutOrderNo = order.OrderTradeNo,
                OutRefundNo = orderReturn.RefundNo,
                ItemOrderDetail = couponOrderDetails.Select(x => new ItemOrderModel
                {
                    ItemOrderId = x.ThirdItemOrderID,

                }).ToList(),
                CpExtra = ""
            };
            var detailUrl = $"https://{Client_Base_Url}v/shopping/order/detail?orderId=" + order.ID + "&mid=" + order.MallID;
            tiktokRefundReq.OrderEntrySchema = new EntrySchema
            {
                Params = "{\"url\":\"" + HttpUtility.UrlEncode(detailUrl) + "\"}",
                Path = "v/index/index",
            };
            var tiktokRefundRes = await CreateRefundService.GetInstance.Execute(tiktokRefundReq, order.MallID, config.ClientToken, orderReturn.RefundNo);
            if (tiktokRefundRes.Data == null || !tiktokRefundRes.Data.IsSuccess())
            {
                result.Code = CodeEnum.Error;
                result.Message = "抖音退款失败：" + tiktokRefundRes.Extra?.SubDescription;
                return result;
            }
            result.Data = tiktokRefundRes.Data.RefundId;
            return result;
        }


        /// <summary>
        /// 订单券码取消冻结
        /// </summary>
        /// <param name="orderNo"></param>
        /// <param name="vcode"></param>
        /// <returns></returns>
        public Result ThawCoupon(string orderNo, string vcode)
        {
            Order order = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.Get(x => x.OrderNo == orderNo);
            }
            var freezedBusIds = couponOrderDetailRep.GetList(x => x.OrderID == order.ID && x.VCode == vcode).Select(x => x.BusinessID).ToList();
            OrderCouponBusiness.GetInstance.ThawCouponByBusinesIds(order.MallID, order.UID, order.UserName, (int)order.DataSource, freezedBusIds);

            return new Result();
        }
    }
}