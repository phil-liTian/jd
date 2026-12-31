//using CMS.Auth.ServiceModel;
using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity.Inventory;
using ShoppingMall.Entity.Coupon;
using ShoppingMall.Entity.Store;
using Newtonsoft.Json;
using ShoppingMall.CMS.BusinessModel.Api.Response;
using ShoppingMall.CMS.BusinessModel.Api.Request;
using ShoppingMall.Web.Util;
using ShoppingMall.CMS.Business.DownLoad;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using System.IO;
using ShoppingMall.ContractModel.IMS;
using ShoppingMall.General.Invoice;
using ShoppingMall.General.Respository;
using ShoppingMall.Entity.Task;
using MallCoo.Framework.MongoDB;
using ShoppingMall.CMS.Business.Utils;
using ShoppingMall.CMS.Repository.Redis;
using Org.BouncyCastle.Asn1.Ocsp;

namespace ShoppingMall.CMS.Business
{
    public class DeliveryCouponBusiness
    {
        #region GetInstance

        private static Lazy<DeliveryCouponBusiness> _instance = new Lazy<DeliveryCouponBusiness>(() => new DeliveryCouponBusiness());
        public static DeliveryCouponBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        DeliveryCouponRepository DeliveryCouponRep
        {
            get { return RepositoryContainer.Resolve<DeliveryCouponRepository>(); }
        }

        PostDeliveryStateTaskRepository PostDeliveryStateTaskRep
        {
            get { return RepositoryContainer.Resolve<PostDeliveryStateTaskRepository>(); }
        }

        ShopShowConfigRepository ShopShowConfigRep
        {
            get { return RepositoryContainer.Resolve<ShopShowConfigRepository>(); }
        }

        ConsumeTaskRepository ConsumeTaskRep
        {
            get { return RepositoryContainer.Resolve<ConsumeTaskRepository>(); }
        }

        OrderDetailPickUpRepository OrderDetailPickUpRep => RepositoryContainer.Resolve<OrderDetailPickUpRepository>();


        RegionRepository regionRep => RepositoryContainer.Resolve<RegionRepository>();

        StorePickUpConfigRepository storePickUpConfigRepo => RepositoryContainer.Resolve<StorePickUpConfigRepository>();
        /// <summary>
        /// 订单优惠明细
        /// </summary>
        OrderPromotionDetailRepository orderPromotionDetailRep => RepositoryContainer.Resolve<OrderPromotionDetailRepository>();
        /// <summary>
        /// 图片
        /// </summary>
        PhotoRepository photoRep
        {
            get { return RepositoryContainer.Resolve<PhotoRepository>(); }
        }

        /// <summary>
        /// 拼团订单
        /// </summary>
        GroupOrderRepository groupOrderRep => RepositoryContainer.Resolve<GroupOrderRepository>();
        /// <summary>
        /// 平团参与表
        /// </summary>
        GroupJoinRepository groupJoinRep => RepositoryContainer.Resolve<GroupJoinRepository>();
        /// <summary>
        /// 积分商城下载中心 导出任务表
        /// </summary>
        private static DownLoadTaskRepositoryAsync DownLoadTaskRep
        {
            get { return RepositoryContainer.Resolve<DownLoadTaskRepositoryAsync>(); }
        }

        /// <summary>
        /// ims 消息 任务
        /// </summary>
        private static ImsPickUpMessageTaskRepository imsPickUpMessageTaskRep => RepositoryContainer.Resolve<ImsPickUpMessageTaskRepository>();

        /// <summary>
        /// 提货券日志
        /// </summary>
        private static DeliveryLogsRepository deliveryLogsRep => RepositoryContainer.Resolve<DeliveryLogsRepository>();

        private static InvoiceTaskRepository invoiceTaskRep => RepositoryContainer.Resolve<InvoiceTaskRepository>();

        /// <summary>
        /// 发票
        /// </summary>
        OrderTradeInvoiceRepository invoiceRep => RepositoryContainer.Resolve<OrderTradeInvoiceRepository>();

        /// <summary>
        /// 佣金分账任务表 仓储实例
        /// </summary>
        private GeneralBrokerageShareTaskRepository generalBrokerageShareTaskRep => RepositoryContainer.Resolve<GeneralBrokerageShareTaskRepository>();

        /// <summary>
        /// 商品自提配置
        /// </summary>
        private ProductPickUpConfigRepository productPickUpConfigRep => RepositoryContainer.Resolve<ProductPickUpConfigRepository>();


        /// <summary>
        /// redis仓储
        /// </summary>
        private ShoppingCMSRepository_Redis rep_Redis => RepositoryContainer.Resolve<ShoppingCMSRepository_Redis>();

        /// <summary>
        /// 列表查询
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public Result<DeliveryCouponDomain> Search(DeliveryCouponSearch search, CMSUserSModel currentCMSUser, bool isExport = false)
        {
            var result = new Result<DeliveryCouponDomain>() { Data = new DeliveryCouponDomain() };
            try
            {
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
                if (authRes.Data != null && authRes.Data.Count > 0 && !authRes.Data.Contains(search.ShopID))
                {
                    return result;
                }

                var filterList = new List<FilterDefinition<DeliveryCoupon>>();
                filterList.Add(DeliveryCouponRepository.Filter.Where(r => r.ShopID == search.ShopID));
                if (search.StartTime.HasValue)
                {
                    filterList.Add(DeliveryCouponRepository.Filter.Where(r => r.CreateTime >= search.StartTime.Value));
                }
                if (search.EndTime.HasValue)
                {
                    var time = search.EndTime.Value.AddDays(1).AddSeconds(-1);
                    filterList.Add(DeliveryCouponRepository.Filter.Where(r => r.CreateTime <= time));
                }
                if (search.Status != 0)
                {
                    //过滤订单自提明细中的状态
                    var orderIds = GetOrderIdByCouponUserStatus(search.Status);
                    filterList.Add(DeliveryCouponRepository.Filter.In(o => o.OrderID, orderIds));
                    //filterList.Add(DeliveryCouponRepository.Filter.Where(r => r.UseStatus == status));
                }
                if (!string.IsNullOrWhiteSpace(search.OrderNo))
                {
                    filterList.Add(DeliveryCouponRepository.Filter.Where(r => r.OrderNo == search.OrderNo));
                }
                if (!string.IsNullOrWhiteSpace(search.SVCode))
                {
                    filterList.Add(DeliveryCouponRepository.Filter.Where(r => r.VCode == search.SVCode));
                }
                if (!string.IsNullOrWhiteSpace(search.Mobile))
                {
                    filterList.Add(DeliveryCouponRepository.Filter.Where(r => r.UMobile == search.Mobile));
                }
                var sort = DeliveryCouponRepository.Sort.Descending(r => r.CreateTime);
                var filter = DeliveryCouponRepository.Filter.And(filterList);
                int limit = search.PageSize;
                int skip = (search.PageIndex - 1) * search.PageSize;

                var DeliveryCoupons = new List<DeliveryCoupon>();
                if (skip >= 0)
                {
                    DeliveryCoupons = this.DeliveryCouponRep.GetPageList(filter, search.PageIndex, search.PageSize, sort: sort);
                    result.Data.DeliveryCoupons = GetDeliveryCoupon(DeliveryCoupons, currentCMSUser, isExport);
                }
                result.Data.Count = this.DeliveryCouponRep.GetList(filter).Count;
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        private List<DeliveryCouponMv> GetDeliveryCoupon(List<DeliveryCoupon> deliveryCoupons, CMSUserSModel currentCMSUser, bool isExport)
        {
            if (deliveryCoupons == null || deliveryCoupons.Count == 0)
            {
                return new List<DeliveryCouponMv>();
            }
            var result = JsonConvert.DeserializeObject<List<DeliveryCouponMv>>(JsonConvert.SerializeObject(deliveryCoupons));
            var orderIds = deliveryCoupons.Select(o => o.OrderID).ToList();

            var orderPickUp = OrderDetailPickUpRep.GetList(OrderDetailPickUpRepository.Filter.In(o => o.OrderID, orderIds));

            var orderDetails = new List<OrderDetail>();


            using (var work = new UnitOfWork())
            {
                orderDetails = work.OrderDetailRep.GetList(o => orderIds.Contains(o.OrderID) && o.OrderMode == OrderMode.Order).ToList();

            }


            foreach (var item in result)
            {
                item.DesensitizeFilter(currentCMSUser, isExport);
                item.deliveryCouponItems = new List<DeliveryCouponItem>();
                var queryItem = orderDetails.Where(o => o.OrderID == item.OrderID);
                var pickups = orderPickUp.Where(o => o.OrderID == item.OrderID);
                foreach (var it in queryItem)
                {
                    var pickup = pickups.FirstOrDefault(o => o.OrderDetailID == it.ID);
                    item.deliveryCouponItems.Add(new DeliveryCouponItem
                    {
                        ProductName = it.ProductName,
                        PropertyValueNames = it.PropertyValueNames,
                        PickUpEndDate = pickup?.PickUpEndDate,
                        PickUpStatus = pickup?.PickUpStatus ?? 0,
                        Creator = pickup?.PickUpRecords?.OrderByDescending(x => x.CreateTime)?.FirstOrDefault()?.Creator ?? "",
                        CreatorID = pickup?.PickUpRecords?.OrderByDescending(x => x.CreateTime)?.FirstOrDefault()?.CreatorID ?? 0,
                        CreateTime = pickup?.PickUpRecords?.OrderByDescending(x => x.CreateTime)?.FirstOrDefault()?.CreateTime ?? null,
                        OrderDetailId = it.ID,
                        Quantity = it.Quantity,
                        PickUpQuantity = pickup?.PickUpRecords?.OrderByDescending(x => x.CreateTime).FirstOrDefault()?.Quantity ?? 0,
                        OrderDetailPickUpId = pickup?.ID ?? 0
                    });
                }
            }
            return result;
        }


        /// <summary>
        /// 提货券导出功能 移到下载中心 2020/08/20
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public async Task<Result> Export(DeliveryCouponSearch search, CMSUserSModel user, int exportMaxCount, string uploadUrl, string uploadBaseKey)
        {

            Result result = new Result();

            DateTime nowTime = DateTime.Now;
            //创建一条导出任务
            var exportExcel = await DownLoadBusiness.GetInstance.CreateDownLoadTask(search.MallID, search.ShopID, user.ID, user.Name, DownLoadType.OrderDeliveryCoupon, DownLoadStatus.ExportIn, search);
            #region 获取需要导出的数量
            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/deliverycoupon/" + user.ID + "/" + Guid.NewGuid().ToString("N") + "/";
            try
            {
                var data = Search(search, user, true);
                if (data.Code != CodeEnum.Success)
                {
                    throw new Exception("获取数据失败");
                }
                long totalCount = data.Data.Count;
                if (totalCount <= 0)
                {
                    throw new Exception("暂无数据，无法导出Excel");
                }
                //临时目录，导出完成后会删除
                //文件名动态生成，
                string fileName = string.Empty;
                long batchCount = (totalCount - 1) / exportMaxCount + 1;

                List<long> DupOrderIds = new List<long>();//用于记录因合单自动补全的订单ID，不再继续查询
                for (int i = 0; i < batchCount; i++)
                {
                    fileName = string.Format("{0}-[{1}].xls", nowTime.ToString("yyyyMMddHHmmss"), i);

                    search.PageIndex = i + 1;
                    search.PageSize = exportMaxCount;
                    var searchResult = Search(search, user);
                    DeliveryCouponToExcel(searchResult, tempFilePath, fileName);
                }
                //将生成的多个文件打包成一个压缩包并上传到文件服务器上
                var downloadUrl = DownLoadBusiness.GetInstance.ZipAndUploadNew(uploadUrl, user.ID, tempFilePath, uploadBaseKey, nowTime, "accountstatement");
                //var downloadUrl = DownLoadBusiness.GetInstance.ZipAndUpload(user.ID, tempFilePath, "https://upload.mallcoo.cn/UpLoadFiles/UpLoadFile/", uploadBaseKey, nowTime, "deliveryCoupon");


                //将导出任务置为成功
                await DownLoadTaskRep.ExportSuccess(exportExcel.ID, downloadUrl, DownLoadType.OrderDeliveryCoupon);

                //删除临时目录
                System.IO.Directory.Delete(tempFilePath, true);

            }
            catch (Exception ex)
            {
                //将导出任务置为失败
                await DownLoadTaskRep.ExportFail(exportExcel.ID, ex.Message.ToString(), DownLoadType.OrderDeliveryCoupon);
                result.SetException(ex);
                //删除临时目录
                System.IO.Directory.Delete(tempFilePath, true);
                return result;
            }


            #endregion
            return result;

        }


        /// <summary>
        /// 提货券明细
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public Result<DeliveryDetail> DeliveryDetail(DeliveryCouponSearch search)
        {
            var result = new Result<DeliveryDetail>() { Data = new DeliveryDetail() };
            try
            {
                DeliveryCoupon coupon = null;
                if (string.IsNullOrEmpty(search.OrderNo) == false)
                {
                    coupon = this.DeliveryCouponRep.Get(r => r.OrderNo == search.OrderNo, sortExp: x => x.CreateTime, sortType: SortType.Descending);
                }
                else
                {
                    //if (search.ShopID <= 0) //表示商场账户进来
                    //{
                    //    coupon = this.DeliveryCouponRep.Get(r =>  r.VCode == search.SVCode);
                    //}
                    //else //表示商家账户进来
                    //{
                    //    coupon = this.DeliveryCouponRep.Get(r =>  r.VCode == search.SVCode);
                    //}
                    coupon = this.DeliveryCouponRep.Get(r => r.VCode == search.SVCode);
                }

                if (coupon != null)
                {
                    if (!(coupon.MallID == search.MallID && coupon.ShopID == search.ShopID))
                    {
                        throw new Exception("提货券不存在");
                    }
                    result.Data.DeliveryCoupon = coupon;
                    result.Data.OrderRoot = new OrderRoot();
                    using (var work = new OrderUnitOfWork())
                    {
                        var order = work.OrderRep.Get(coupon.OrderID);
                        //var orderDetails = work.OrderDetailRep.GetList(r => r.OrderID == coupon.OrderID).ToList();
                        if (order.IsOpenStockUp && (order.OrderStatus == OrderStatus.Payed))
                        {
                            result.SetException(new Exception("当前还订单需要备货"));
                        }
                        else
                        {
                            var orderDetails = OrderDetailBusiness.GetInstance.GetActiveOrderDetailByOrderID(coupon.OrderID);
                            result.Data.OrderRoot.Order = order;
                            result.Data.OrderRoot.OrderDetails = orderDetails;
                            var orderDetailIds = orderDetails.Select(o => o.ID).Distinct();

                            result.Data.OrderRoot.orderDetailPickUps = OrderDetailPickUpRep.GetList(o => orderDetailIds.Contains(o.OrderDetailID)) ?? new List<OrderDetailPickUp>();
                        }
                    }

                }
                else
                {
                    throw new Exception("提货券不存在");
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        /// <summary>
        /// 与service重要保持一致
        /// </summary>
        private readonly string OrderVerify_LockKey = "orderVerify";

        /// <summary>
        /// 验证(service中也有一样的逻辑)
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public Result<List<OrderDetailMv>> Verify(DeliveryCouponVerify model, CMSUserSModel user)
        {
            var result = new Result<List<OrderDetailMv>>();
            result.Data = new List<OrderDetailMv>();

            DateTime nowTime = DateTime.Now;
            //获取提货券实体
            DeliveryCoupon coupon = GetCoupon(model);

            //提货券数据校验
            var validityResult = DeliveryCouponValidity(coupon, nowTime);
            if (validityResult.Code != CodeEnum.Success)
            {
                result.Message = validityResult.Message;
                result.Code = CodeEnum.Error;
                return result;
            }
            bool hadLock = rep_Redis.LockeTake(coupon.OrderNo, OrderVerify_LockKey, 5);
            if (!hadLock)
            {
                result.Code = CodeEnum.Error;
                result.Message = "正在操作中";
                return result;
            }
            try
            {
                //获取商户信息
                //var shop = MallShopBusiness.GetInstance.GetShopCompact(coupon.MallID, coupon.ShopID);
                //if (shop.Code != CodeEnum.Success || shop.Data == null)
                //{
                //    result.Message = "商户不存在";
                //    result.Code = CodeEnum.Error;
                //    return result;
                //}
                var historyBusiness = new OrderHistoryBusiness();
                historyBusiness.AddOld(coupon.OrderID, user);
                Order order = null;
                OrderStatus orderStatus = 0;
                using (var work = new OrderUnitOfWork())
                {
                    //获取订单及订单数据校验
                    var orderReulst = GetOrderForDeliverCoupon(work, coupon.OrderID);
                    if (orderReulst.Code != CodeEnum.Success)
                    {
                        result.Message = orderReulst.Message;
                        result.Code = CodeEnum.Error;
                        return result;
                    }
                    order = orderReulst.Data;

                    //拼团订单 校验
                    var res = CheckGroupOrder(order);
                    if (res.Code != CodeEnum.Success)
                    {
                        result.Message = res.Message;
                        result.Code = CodeEnum.Error;
                        return result;
                    }

                    if (order.ProductSource3TP == ProductSource3TP.RMIS && order.ThirdPartyOrderStatus != ThirdPartyOrderStatus.Payed && order.ThirdPartyOrderStatus != ThirdPartyOrderStatus.Send)
                    {
                        result.Message = "第三方订单未创建成功，请稍后再试...";
                        result.Code = CodeEnum.Error;
                        return result;
                    }
                    var orderDetail = work.OrderDetailRep.GetList(o => o.OrderID == order.ID && o.OrderMode == OrderMode.Order);

                    var isAllCheckResult = PickUpVerify(coupon, model.VerifyProducts, orderDetail.ToList(), user);
                    if (isAllCheckResult.Code != CodeEnum.Success)
                    {
                        throw new Exception(isAllCheckResult.Message);
                    }

                    result.Data = isAllCheckResult.Data.Item2;

                    #region 自提订单 修改提货提醒任务
                    ClientPickUpRemindMsgTaskBusiness.GetInstance.UpdateTask(order.MallID, order.ID, model.VerifyProducts.Select(x => x.OrderDetailId).ToList());
                    #endregion

                    if (!isAllCheckResult.Data.Item1)
                    {
                        //没有核销完需要更新一下订单得update相关信息
                        order.UpdateTime = nowTime;
                        order.Updator = user.Name;
                        order.UpdatorID = user.ID;
                        work.OrderRep.UpdateOrderTime(order.ID, user.Name, user.ID);
                        work.Save();
                        return result;//如果没有全部核销完，将直接返回，不再执行后面的逻辑
                    }

                    if (coupon.UseStatus != DeliveryCouponUseStatus.Used)
                    {

                        this.DeliveryCouponRep.UpdateOne(r => r.ID == coupon.ID, r => r.Set(t => t.UsedTime, nowTime)
                                                                                    .Set(t => t.OperatorID, user.ID)
                                                                                    .Set(t => t.OperatorName, user.Name)
                                                                                    .Set(t => t.UseStatus, DeliveryCouponUseStatus.Used));
                    }
                    orderStatus = order.OrderStatus;

                    order.OrderStatus = OrderStatus.Accomplished;
                    order.LogisticsStatus = LogisticsStatus.Received;
                    order.ReceiptTime = nowTime;
                    order.UpdateTime = nowTime;
                    order.Updator = user.Name;
                    order.UpdatorID = user.ID;
                    work.OrderRep.UpdateOrderReceiptTime(order.ID, OrderStatus.Accomplished, LogisticsStatus.Received, user.Name, user.ID);
                    work.Save();

                    ///添加开票任务
                    InvoiceService.GetInstance.AddInvoiceTask(order);

                }
                historyBusiness.AddNew();

                if (!order.IsConsumed)
                {
                    #region 消费积分添加
                    if (orderStatus != OrderStatus.Accomplished && order.PayType != Mc.Mall.Enum.PayType.NoSelect && order.TotalPrice2 > 0)
                    {
                        //如何该商户开启了消费积分，则新增一条消费积分的任务表，并标识该订单为已经消费积分过(任务中标识)
                        var shopConfig = ShopShowConfigRep.GetShopConfigByShopID(order.MallID, order.ShopID);
                        if (shopConfig != null && shopConfig.IsConsume)
                        {
                            //创建一条消费积分任务
                            ConsumeTask consumeTask = new ConsumeTask()
                            {
                                OrderID = order.ID
                            };

                            ConsumeTaskRep.Insert(consumeTask);
                        }
                    }
                    #endregion
                }

                #region 推进分账任务
                BrokerageShareTask shareTask = generalBrokerageShareTaskRep.ProcessTask(order.ID, DateTime.Now);
                //如果没有分账任务时才需要去做交易分账解冻，否则就会重复解冻导致问题
                if (shareTask == null)
                {
                    #region 交易分账解冻
                    TradeRebateBusiness.GetInstance.CreateTradeRebateThawTask(order);
                    #endregion
                }
                #endregion

                #region 分佣佣金解冻

                DistributionBusiness.GetInstance.AddDisReleaseTasks(order.ID, DateTime.Now);

                #endregion
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            finally
            {
                rep_Redis.LockRelease(coupon.OrderNo, OrderVerify_LockKey);
            }
            return result;
        }

        /// <summary>
        /// 添加核销记录 并判断当前订单是否全部核销完
        /// </summary>
        /// <param name="deliveryCouponID"></param>
        /// <param name="orderId"></param>
        /// <param name="orderDetailIds"></param>
        /// <param name="orderDetails"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        private Result<Tuple<bool, List<OrderDetailMv>>> PickUpVerify(DeliveryCoupon deliveryCoupon, List<VerifyMv> verifyProducts, IEnumerable<OrderDetail> orderDetails, CMSUserSModel user)
        {
            var result = new Result<Tuple<bool, List<OrderDetailMv>>>();
            var _list = new List<OrderDetailMv>();
            if (verifyProducts.Count == 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "核销商品不能为空";
                return result;
            }
            var orderDetailIds = verifyProducts.Select(x => x.OrderDetailId).ToList();
            List<OrderDetailPickUp> orderDetailPickUpList = new List<OrderDetailPickUp>();
            var orderDetailPickUp = OrderDetailPickUpRep.GetList(o => o.OrderID == deliveryCoupon.OrderID) ?? new List<OrderDetailPickUp>();
            var productIds = orderDetails.Select(x => x.ID).Distinct().ToList();
            var productPickUpConfigs = ProductPickUpConfigBussiness.GetInstance.GetList(productIds);
            var ids = productPickUpConfigs.Select(o => o.StorePickUpConfigID);
            var storePickUpConfigs = storePickUpConfigRepo.GetList(o => ids.Contains(o.ID)) ?? new List<StorePickUpConfig>();
            _list = OrderDeatilConvert(orderDetails.Where(o => orderDetailIds.Contains(o.ID)).ToList(), orderDetails.FirstOrDefault().OrderID, deliveryCoupon, verifyProducts);
            List<ImsPickUpMessageTask> taskList = new List<ImsPickUpMessageTask>();
            List<DeliveryLog> logs = new List<DeliveryLog>();
            foreach (var item in verifyProducts)
            {
                var _listInfo = _list.FirstOrDefault(o => o.ID == item.OrderDetailId);
                var pickUpInfo = orderDetailPickUp.FirstOrDefault(o => o.OrderDetailID == item.OrderDetailId) ?? new OrderDetailPickUp();
                if (pickUpInfo.PickUpStatus == PickUpStatusEnum.Used)
                {
                    _listInfo.PickUpStatusDesc = "重复验证";
                    continue;
                }
                else if (pickUpInfo.PickUpStatus == PickUpStatusEnum.ExpireRefound || pickUpInfo.PickUpStatus == PickUpStatusEnum.ExpireRefounding)
                {
                    _listInfo.PickUpStatusDesc = "超时逾期，已退款";
                    continue;
                }
                else if (_listInfo.Quantity - _listInfo.BackQuantity < item.Quantity)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "验证数量超过待验证数量";
                    return result;
                }
                else if (pickUpInfo.Quantity - pickUpInfo.PickUpQuantity < item.Quantity)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "验证数量超过待验证数量";
                    return result;
                }
                else if (_listInfo.TimeShowType == 1)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "提货时间未到，不能提货";
                    return result;
                }
                var orderDetail = orderDetails.FirstOrDefault(o => o.ID == item.OrderDetailId);
                if (orderDetail.Quantity - orderDetail.BackQuantity <= 0)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "当前商品已无可用数量";
                    return result;
                }
                pickUpInfo.OrderDetailID = item.OrderDetailId;
                pickUpInfo.OrderID = orderDetail.OrderID;
                pickUpInfo.MallID = orderDetail.MallID;
                pickUpInfo.ProductID = orderDetail.ProductID;
                pickUpInfo.PropertyValueIds = orderDetail.PropertyValueIds;
                pickUpInfo.ShopID = orderDetail.ShopID;
                pickUpInfo.PickUpEndDate = DateTime.Now;
                pickUpInfo.PickUpStartDate = pickUpInfo.ID == 0 ? DateTime.Now : pickUpInfo.PickUpStartDate;
                pickUpInfo.Quantity = orderDetail.Quantity - orderDetail.BackQuantity;
                pickUpInfo.PickUpQuantity += item.Quantity;
                //如果没有全部验证完 状态为部分核销
                pickUpInfo.PickUpStatus = pickUpInfo.Quantity == pickUpInfo.PickUpQuantity ? PickUpStatusEnum.Used : (pickUpInfo.PickUpStatus == PickUpStatusEnum.ExpirePartComplete || pickUpInfo.PickUpStatus == PickUpStatusEnum.ExpireComplete) ? PickUpStatusEnum.ExpirePartComplete : PickUpStatusEnum.PartUsed;
                pickUpInfo.UpdateTime = DateTime.Now;
                pickUpInfo.Updator = user.Name;
                pickUpInfo.UpdatorID = user.ID;
                pickUpInfo.DeliveryCouponID = deliveryCoupon.ID;
                if (pickUpInfo.ID == 0)
                {
                    var productPickUpConfig = productPickUpConfigs.FirstOrDefault(x => x.ProductID == orderDetail.ProductID) ?? new ProductPickUpConfig();
                    var storePickUpConfig = storePickUpConfigs.FirstOrDefault(x => x.ID == productPickUpConfig.StorePickUpConfigID) ?? new StorePickUpConfig();
                    pickUpInfo.StorePickUpConfigID = storePickUpConfig?.ID ?? 0;
                    GetAreas(pickUpInfo, storePickUpConfig);
                }
                //如单个订单明细已核销完，需更新PickUpCompleteDate时间
                if (pickUpInfo.Quantity == pickUpInfo.PickUpQuantity)
                {
                    pickUpInfo.PickUpCompleteDate = DateTime.Now;
                }
                pickUpInfo.PickUpRecords.Add(new PickUpRecord
                {
                    CreateTime = DateTime.Now,
                    Creator = user.Name,
                    CreatorID = user.ID,
                    Quantity = pickUpInfo.PickUpQuantity,
                    PickUpAddress = pickUpInfo.ProvinceName + pickUpInfo.CityName + pickUpInfo.DistrictName + pickUpInfo.Address
                });

                if (pickUpInfo.CreatorID == 0)
                {
                    pickUpInfo.CreateTime = DateTime.Now;
                    pickUpInfo.Creator = user.Name;
                    pickUpInfo.CreatorID = user.ID;
                }
                orderDetailPickUpList.Add(pickUpInfo);
                _listInfo.PickUpStatusDesc = "核销成功";
                //ims 消息
                GetImsMessageTask(deliveryCoupon.UID, item.Quantity, orderDetail, taskList);

                //添加提货日志
                var log = new DeliveryLog
                {
                    DeliveryCouponID = deliveryCoupon.ID,
                    MallID = deliveryCoupon.MallID,
                    ShopID = deliveryCoupon.ShopID,
                    OperationTime = DateTime.Now,
                    OperationType = DeliveryOperationType.VerifyCoupon,
                    OperatorID = user.ID,
                    OperatorName = user.Name,
                    OrderDetailID = orderDetail.ID,
                    OrderID = orderDetail.OrderID,
                    Quantity = item.Quantity,
                };
                log.GetRemark();
                logs.Add(log);
            }

            if (orderDetailPickUp.Count() == 0)
            {
                OrderDetailPickUpRep.InsertBatch(orderDetailPickUpList);
                orderDetailPickUp.AddRange(orderDetailPickUpList);
            }
            else
            {
                foreach (var item in orderDetailPickUpList)
                {
                    OrderDetailPickUpRep.UpdateOne(o => o.ID == item.ID, item);
                }

            }
            if (taskList.Count > 0)
            {
                imsPickUpMessageTaskRep.InsertBatch(taskList);
            }

            if (logs.Count > 0)
            {
                deliveryLogsRep.InsertBatch(logs);
            }
            //var pickUpUsed = OrderDetailPickUpRep.GetList(o => o.OrderID == orderDetails.FirstOrDefault().OrderID && o.PickUpStatus == PickUpStatusEnum.Used) ?? orderDetailPickUpList;
            //已核销数量等于订单明细的总数量
            if (orderDetailPickUp.Sum(o => o.PickUpQuantity) == orderDetails.Sum(o => o.Quantity - o.BackQuantity))
            {
                result.Data = new Tuple<bool, List<OrderDetailMv>>(true, _list);
                return result;
            }

            result.Data = new Tuple<bool, List<OrderDetailMv>>(false, _list);
            return result;
        }

        /// <summary>
        /// 获取省市区
        /// </summary>
        /// <param name="pickUpInfo"></param>
        /// <param name="storePickUpConfig"></param>
        private void GetAreas(OrderDetailPickUp pickUpInfo, StorePickUpConfig storePickUpConfig)
        {
            var pid = storePickUpConfig.ProvinceID;
            var cid = storePickUpConfig.CityID;
            var did = storePickUpConfig.DistrictID;
            var regions = regionRep.GetList(o => pid == o.ID || cid == o.ID || did == o.ID);
            pickUpInfo.ProvinceID = pid;
            pickUpInfo.ProvinceName = regions.FirstOrDefault(o => o.ID == pid)?.Name ?? "";
            pickUpInfo.CityID = cid;
            pickUpInfo.CityName = regions.FirstOrDefault(o => o.ID == cid)?.Name ?? "";
            pickUpInfo.DistrictID = did;
            pickUpInfo.DistrictName = regions.FirstOrDefault(o => o.ID == did)?.Name ?? "";
        }

        /// <summary>
        /// 获取自提详细地址
        /// </summary>
        /// <param name="storePickUpConfigID"></param>
        /// <param name="storePickUpConfigs"></param>
        /// <param name="regions"></param>
        /// <returns></returns>
        private Dictionary<long, string> GetAddress(List<StorePickUpConfig> storePickUpConfigs)
        {
            var result = new Dictionary<long, string>();
            var pids = storePickUpConfigs.Select(o => (int)o.ProvinceID);
            var cids = storePickUpConfigs.Select(o => (int)o.CityID);
            var dids = storePickUpConfigs.Select(o => (int)o.DistrictID);
            var regions = regionRep.GetList(o => pids.Contains(o.ID) || cids.Contains(o.ID) || dids.Contains(o.ID));
            string address = string.Empty;
            foreach (var item in storePickUpConfigs)
            {
                if (item.ProvinceID == 0)
                {
                    continue;
                }
                address = $"{regions.FirstOrDefault(o => o.ID == item.ProvinceID).Name}{regions.FirstOrDefault(o => o.ID == item.CityID).Name}{regions.FirstOrDefault(o => o.ID == item.DistrictID).Name}{item.Address}";
                result.Add(item.ID, address);
            }
            return result;
        }


        #region 猫管家 接口
        /// <summary>
        /// 猫管家扫一扫获取自提核销接口
        /// </summary>
        /// <param name="sVCode"></param>
        /// <returns></returns>
        public VerifyQueryResponse GetPickUpData(string sVCode, long mallId, long shopId)
        {
            var result = new VerifyQueryResponse();
            try
            {
                DeliveryCoupon coupon = null;
                if (!string.IsNullOrEmpty(sVCode))
                {
                    coupon = this.DeliveryCouponRep.Get(r => r.VCode == sVCode, sortExp: x => x.CreateTime, sortType: SortType.Descending);
                }
                if (coupon != null)
                {
                    if (!(mallId == coupon.MallID && shopId == coupon.ShopID))
                    {
                        throw new Exception("提货券不存在");
                    }
                    using (var work = new OrderUnitOfWork())
                    {
                        var order = work.OrderRep.Get(coupon.OrderID);
                        var orderDetails = work.OrderDetailRep.GetList(o => o.OrderID == coupon.OrderID && o.OrderMode == OrderMode.Order).ToList();
                        var list = OrderDeatilConvert(orderDetails, order.ID, coupon, null);
                        var tuple = GetListForGp(list, 1);
                        result.UnPickUpCount = tuple.Item1;
                        result.UnPickUpList = tuple.Item2;
                        var tuple1 = GetListForGp(list, 2);
                        result.PickUpCount = tuple1.Item1;
                        result.PickUpList = tuple1.Item2;
                        var tuple2 = GetListForGp(list, 3);
                        result.ExpireCount = tuple2.Item1;
                        result.ExpireList = tuple2.Item2;
                    }
                }
                else
                {
                    throw new Exception("无效的自提码");
                }
                result.ServerTime = DateTime.Now.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return result;
        }

        /// <summary>
        /// 获取自提订单列表
        /// </summary>
        /// <param name="orderDetails"></param>
        /// <param name="orderID"></param>
        /// <returns></returns>
        private List<OrderDetailMv> OrderDeatilConvert(IEnumerable<OrderDetail> orderDetails, long orderID, DeliveryCoupon deliveryCoupon, List<VerifyMv> verifyProducts = null)
        {
            var data = JsonConvert.DeserializeObject<List<OrderDetailMv>>(JsonConvert.SerializeObject(orderDetails));
            var productIds = data.Select(o => o.ProductID);
            //获取商品图片
            var photos = photoRep.GetList(x => x.IsDefault && productIds.Contains(x.RID) && x.Type == PhotoType.ProductPhoto);
            ///获取自提点
            var pickUps = OrderDetailPickUpRep.GetList(o => o.OrderID == orderID);
            var ids = pickUps.Select(o => o.StorePickUpConfigID);
            //var storePickUpConfigs = storePickUpConfigRepo.GetList(o => ids.Contains(o.ID)) ?? new List<StorePickUpConfig>();

            foreach (var item in orderDetails)
            {
                var info = data.FirstOrDefault(o => o.ID == item.ID);
                var photo = photos.FirstOrDefault(o => o.RID == item.ProductID);
                info.SalePrice = Math.Floor((100 * item.SubTotalPrice / item.Quantity)) / 100;
                info.Photo = photo?.Url ?? "";
                //info.Quantity = item.Quantity - item.BackQuantity;
                var pickUp = pickUps.FirstOrDefault(o => o.OrderDetailID == item.ID);
                var statusList = new List<PickUpStatusEnum> {
                        PickUpStatusEnum.ExpirePartComplete,
                        PickUpStatusEnum.ExpirePartRefound,
                        PickUpStatusEnum.PartUsed,
                        PickUpStatusEnum.UnUse
                    };
                if (pickUp != null)
                {
                    info.PickUpAddress = pickUp.ProvinceName + pickUp.CityName + pickUp.DistrictName + pickUp.Address;
                    info.PickUpStatus = pickUp.PickUpStatus;
                    info.PickUpExpireDate = pickUp.PickUpExpire?.ToString("yyyy-MM-dd HH:mm:ss") ?? "";
                    info.PickUpQuantity = pickUp.PickUpQuantity;
                    info.Quantity = pickUp.Quantity;
                    info.PickUpStartDate = pickUp.PickUpStartDate.ToString("yyyy-MM-dd HH:mm:ss");
                    info.TimeShowType = statusList.IndexOf(pickUp.PickUpStatus) > -1 ? (pickUp.PickUpStartDate > DateTime.Now ? 1 : 2) : 3;
                }
                else
                {
                    switch (deliveryCoupon.UseStatus)
                    {
                        case DeliveryCouponUseStatus.NotUse:
                            break;
                        case DeliveryCouponUseStatus.Out:
                            info.PickUpStatus = PickUpStatusEnum.ExpireCompleting;
                            break;
                        case DeliveryCouponUseStatus.UnUse:
                            info.PickUpStatus = PickUpStatusEnum.UnUse;
                            break;
                        case DeliveryCouponUseStatus.Used:
                            info.PickUpStatus = PickUpStatusEnum.Used;
                            break;
                        default:
                            break;
                    }
                    info.PickUpStartDate = "";
                    info.TimeShowType = statusList.IndexOf(pickUp.PickUpStatus) > -1 ? 2 : 3;
                }

                //核销成功后展示核销数量
                if (verifyProducts != null)
                {
                    info.Quantity = verifyProducts.FirstOrDefault(z => z.OrderDetailId == item.ID)?.Quantity ?? 0;
                    info.BackQuantity = 0;
                }
            }

            return data;
        }

        /// <summary>
        /// 根据提货状态获取列表
        /// </summary>
        /// <param name="orderDetailMvs"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        private Tuple<int, List<DeliveryCouponGpList>> GetListForGp(List<OrderDetailMv> orderDetailMvs, int type = 1)
        {
            List<PickUpStatusEnum> pickUpStatusEnums = new List<PickUpStatusEnum>();
            switch (type)
            {
                case 1://未提货
                    pickUpStatusEnums.Add(PickUpStatusEnum.UnUse);
                    pickUpStatusEnums.Add(PickUpStatusEnum.ExpireCompleting);
                    pickUpStatusEnums.Add(PickUpStatusEnum.ExpireComplete);
                    pickUpStatusEnums.Add(PickUpStatusEnum.ExpirePartComplete);
                    pickUpStatusEnums.Add(PickUpStatusEnum.PartUsed);
                    break;
                case 2://已提货
                    pickUpStatusEnums.Add(PickUpStatusEnum.Used);
                    pickUpStatusEnums.Add(PickUpStatusEnum.ExpirePartRefound);
                    pickUpStatusEnums.Add(PickUpStatusEnum.PartUsed);
                    pickUpStatusEnums.Add(PickUpStatusEnum.ExpirePartComplete);
                    break;
                case 3://提货超时
                    //pickUpStatusEnums.Add(PickUpStatusEnum.ExpireRefound);
                    //pickUpStatusEnums.Add(PickUpStatusEnum.ExpireRefounding);
                    //pickUpStatusEnums.Add(PickUpStatusEnum.ExpirePartRefound);
                    pickUpStatusEnums.Add(PickUpStatusEnum.ExpireComplete);
                    pickUpStatusEnums.Add(PickUpStatusEnum.ExpireCompleting);
                    pickUpStatusEnums.Add(PickUpStatusEnum.ExpirePartComplete);
                    break;
                default:
                    break;
            }
            if (pickUpStatusEnums.Count == 0)
            {
                return null;
            }

            var query = from a in orderDetailMvs
                        where pickUpStatusEnums.Contains(a.PickUpStatus)
                        group a by a.PickUpAddress into gp
                        select new DeliveryCouponGpList
                        {
                            PickUpAddress = gp.Key,
                            orderDetailList = gp.Select(o => new OrderDetailMv
                            {
                                ID = o.ID,
                                BackQuantity = o.BackQuantity,
                                IsAllRefund = o.IsAllRefund,
                                IsRefund = o.IsRefund,
                                IsRefunding = o.IsRefunding,
                                MallID = o.MallID,
                                OrderDetailStatus = o.OrderDetailStatus,
                                OrderID = o.OrderID,
                                OrderNo = o.OrderNo,
                                OrderProcessState = o.OrderProcessState,
                                Photo = o.Photo,
                                PickUpAddress = o.PickUpAddress,
                                PickUpExpireDate = o.PickUpExpireDate,
                                PickUpStatus = o.PickUpStatus,
                                Points = o.Points,
                                ProductCode = o.ProductCode,
                                ProductID = o.ProductID,
                                ProductName = o.ProductName,
                                ProductSpecCode = o.ProductSpecCode,
                                PropertyValueNames = o.PropertyValueNames,
                                Quantity = o.Quantity,
                                SalePrice = o.SalePrice,
                                PickUpQuantity = o.PickUpQuantity,
                                PickUpStartDate = o.PickUpStartDate,
                                TimeShowType = o.TimeShowType
                            }).OrderBy(o => o.PickUpExpireDate).ToList()
                        };
            var count = 0;
            switch (type)
            {
                case 1:
                case 2:
                    count = query.SelectMany(o => o.orderDetailList).Select(o => o.PickUpQuantity).Count();
                    break;
                case 3:
                    count = query.SelectMany(o => o.orderDetailList).Select(o => o.BackQuantity).Count();
                    break;
                default:
                    break;
            }
            return new Tuple<int, List<DeliveryCouponGpList>>(count, query.ToList());

        }


        #endregion

        #region 核销订单判断是否拼团订单
        /// <summary>
        /// 拼团订单只有在拼团成功的时候才可以核销或受理备货申请退款
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public Result CheckGroupOrder(Order order)
        {
            var result = new Result();
            if (order.OrderType != OrderType.Group)
            {
                return result;
            }
            var groupJoinItem = groupJoinRep.Get(o => o.OrderNo == order.OrderNo);
            if (groupJoinItem == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "该订单是拼团订单，该单信息有误";
                result.Exception = new Exception(result.Message);
                return result;
            }
            if (groupJoinItem.JoinStatus != JoinStatus.Success)
            {
                result.Code = CodeEnum.Error;
                result.Message = "该订单是拼团订单，该单入团失败";
                result.Exception = new Exception(result.Message);
                return result;
            }
            var gOrder = groupOrderRep.Get(o => o.GroupOrderNo == groupJoinItem.GroupOrderNo);
            if (gOrder == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "该订单是拼团订单，该单信息有误";
                result.Exception = new Exception(result.Message);
                return result;
            }
            string str = string.Empty;
            switch (gOrder.GroupOrderStatus)
            {
                case GroupOrderStatus.None:
                    str = "该订单是拼团订单，该单信息有误";
                    break;
                case GroupOrderStatus.Success:
                    str = string.Empty;
                    break;
                case GroupOrderStatus.Request:
                    str = "该订单是拼团订单，该单未开团";
                    break;
                case GroupOrderStatus.OnGrouping:
                    str = "该订单是拼团订单，该单正在拼团中";
                    break;
                case GroupOrderStatus.Failed:
                    str = "该订单是拼团订单，该单拼团失败";
                    break;
                case GroupOrderStatus.SystemClose:
                    str = "该订单是拼团订单，该单系统已关闭";
                    break;
                default:
                    str = string.Empty;
                    break;
            }
            if (!string.IsNullOrEmpty(str))
            {
                result.Code = CodeEnum.Error;
                result.Message = str;
                result.Exception = new Exception(result.Message);
                return result;
            }

            return result;
        }
        #endregion

        #region 提货券相关
        /// <summary>
        /// 获取指定状态下的订单id
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        private List<long> GetOrderIdByCouponUserStatus(int status)
        {
            List<PickUpStatusEnum> pickUpStatusList = new List<PickUpStatusEnum>();
            switch (status)
            {
                case (int)DeliveryCouponUseStatus.NotUse:
                    pickUpStatusList.Add(PickUpStatusEnum.NoUse);
                    break;
                case (int)DeliveryCouponUseStatus.Out:
                    pickUpStatusList.Add(PickUpStatusEnum.ExpireComplete);
                    pickUpStatusList.Add(PickUpStatusEnum.ExpireCompleting);
                    pickUpStatusList.Add(PickUpStatusEnum.ExpireRefound);
                    pickUpStatusList.Add(PickUpStatusEnum.ExpireRefounding);
                    pickUpStatusList.Add(PickUpStatusEnum.ExpirePartRefound);
                    pickUpStatusList.Add(PickUpStatusEnum.ExpirePartComplete);
                    break;
                case (int)DeliveryCouponUseStatus.UnUse:
                    pickUpStatusList.Add(PickUpStatusEnum.UnUse);
                    break;
                case (int)DeliveryCouponUseStatus.Used:
                    pickUpStatusList.Add(PickUpStatusEnum.Used);
                    break;
                case 4:
                    pickUpStatusList.Add(PickUpStatusEnum.ExpirePartRefound);
                    break;
                case 5:
                    pickUpStatusList.Add(PickUpStatusEnum.ExpirePartComplete);
                    break;
                default:
                    break;
            }
            if (pickUpStatusList.Count > 0)
            {
                return OrderDetailPickUpRep.GetOrderIdsByPickUpStatus(pickUpStatusList);
            }
            return new List<long>();
        }


        /// <summary>
        /// 提货券导出
        /// </summary>
        /// <param name="result"></param>
        /// <param name="path"></param>
        /// <param name="fileName"></param>
        /// <param name="tableName"></param>
        private void DeliveryCouponToExcel(Result<DeliveryCouponDomain> result, string path, string fileName, string tableName = "Sheet1")
        {
            var workbook = new HSSFWorkbook();
            ISheet worksheet = workbook.CreateSheet();
            ICellStyle rowStyle = workbook.CreateCellStyle();//设置一个共用的CellStyle,必须放在循环外面，否则会出现错误：The maximum number of cell styles was exceeded. You can define up to 4000 styles in a .xls workbook

            #region 设置Excel表格标题
            IRow headerRow = worksheet.CreateRow(0);

            int headerRowIndex = 0;
            headerRow.CreateCell(headerRowIndex++).SetCellValue("订单编号");//0
            headerRow.CreateCell(headerRowIndex++).SetCellValue("提货券名称");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("生成时间");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("验证码");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("用户名");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("用户编号");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("手机号");

            headerRow.CreateCell(headerRowIndex++).SetCellValue("商品名称(规格)");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("状态");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("已验证数量/总数");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("验证时间");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("核销人编号	");
            headerRow.CreateCell(headerRowIndex++).SetCellValue("核销人名称	");

            #endregion

            var index = 1;

            foreach (var item in result.Data.DeliveryCoupons)
            {
                var dataRow = worksheet.CreateRow(index);
                int mergeStart = index;

                try
                {
                    dataRow.CreateCell(0).SetCellValue(item.OrderNo);
                    dataRow.CreateCell(1).SetCellValue(item.Name);
                    dataRow.CreateCell(2).SetCellValue(item.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"));
                    dataRow.CreateCell(3).SetCellValue(item.VCode);
                    dataRow.CreateCell(4).SetCellValue(item.UName);
                    dataRow.CreateCell(5).SetCellValue(item.UID);
                    dataRow.CreateCell(6).SetCellValue(item.UMobile);
                    int cellIndex = 7;
                    for (int i = 0; i < item.deliveryCouponItems.Count; i++)
                    {
                        if (i >= 1)
                        {
                            index += 1;
                            dataRow = worksheet.CreateRow(index);
                        }
                        var couponDetail = item.deliveryCouponItems[i];

                        cellIndex = 7;
                        dataRow.CreateCell(cellIndex++).SetCellValue(couponDetail.ProductName + "(" + couponDetail.PropertyValueNames + ")");
                        var strPickUpStatus = "";
                        switch (couponDetail.PickUpStatus)
                        {
                            case ShoppingMall.Enum.PickUpStatusEnum.UnUse:
                                strPickUpStatus = "待验证";
                                break;
                            case ShoppingMall.Enum.PickUpStatusEnum.ExpireCompleting:
                                strPickUpStatus = "已过期";
                                break;
                            case ShoppingMall.Enum.PickUpStatusEnum.ExpireRefounding:
                                strPickUpStatus = "已过期";
                                break;
                            case ShoppingMall.Enum.PickUpStatusEnum.ExpireComplete:
                                strPickUpStatus = "已过期(交易完成)";
                                break;
                            case ShoppingMall.Enum.PickUpStatusEnum.ExpireRefound:
                                strPickUpStatus = "已过期(已退款)";
                                break;
                            case ShoppingMall.Enum.PickUpStatusEnum.Used:
                                strPickUpStatus = "已验证";
                                break;
                            case ShoppingMall.Enum.PickUpStatusEnum.NoUse:
                                strPickUpStatus = "不可用";
                                break;
                            default:
                                if (item.UseStatus == ShoppingMall.Enum.DeliveryCouponUseStatus.Used)
                                {
                                    strPickUpStatus = "已验证";
                                }
                                else
                                {
                                    strPickUpStatus = item.UseStatus.GetDescription();
                                }
                                break;
                        };
                        dataRow.CreateCell(cellIndex++).SetCellValue(strPickUpStatus);
                        dataRow.CreateCell(cellIndex++).SetCellValue(couponDetail.PickUpQuantity + "/" + couponDetail.Quantity);
                        if (couponDetail.PickUpEndDate.HasValue)
                        {
                            dataRow.CreateCell(cellIndex++).SetCellValue(couponDetail.PickUpEndDate?.ToString("yyyy-MM-dd HH:mm:ss") ?? "");
                        }
                        else
                        {
                            dataRow.CreateCell(cellIndex++).SetCellValue(item.UsedTime?.ToString("yyyy-MM-dd HH:mm:ss") ?? "");
                        }
                        dataRow.CreateCell(cellIndex++).SetCellValue((couponDetail.CreatorID == 0 ? "" : couponDetail.CreatorID + ""));
                        dataRow.CreateCell(cellIndex++).SetCellValue(couponDetail.Creator);

                    }
                    dataRow = worksheet.GetRow(mergeStart);//重新回到第一行

                    #region 当商户订单下存在多个订单时，需要合并单元格
                    if (index - mergeStart >= 1)
                    {
                        rowStyle.VerticalAlignment = VerticalAlignment.Center; //垂直居中

                        for (int i = 0; i < 7; i++)
                        {
                            worksheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(mergeStart, index, i, i));
                            worksheet.GetRow(mergeStart).Cells[i].CellStyle = rowStyle;
                        }
                    }


                    #endregion

                    index = index + 1;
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
        #endregion

        #region IMS MQ消息任务
        public void GetImsMessageTask(long userId, int pickUpQuantity, OrderDetail orderDetail, List<ImsPickUpMessageTask> taskList)
        {
            PickUpSeccessedMv model = new PickUpSeccessedMv
            {
                MallID = orderDetail.MallID,
                OrderID = orderDetail.OrderID,
                ShopID = orderDetail.ShopID,
                UserID = userId,
                PickUpEndDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                PickUpQuantity = pickUpQuantity,
                ProductName = orderDetail.ProductName,
                SalePrice = orderDetail.Price * (orderDetail.Quantity - orderDetail.BackQuantity),
                Points = (decimal)orderDetail.SubTotalPoints2,
                Price = (decimal)orderDetail.SubTotalPrice2

            };
            taskList.Add(new ImsPickUpMessageTask
            {
                IMSMessageType = IMSMessageType.PickUpSuccessed,
                CreateTime = DateTime.Now,
                JsonStr = JsonConvert.SerializeObject(model),
                MallID = orderDetail.MallID,
                UpdateTime = DateTime.Now,
                Status = Mc.Mall.Enum.Status.Normal
            }); ;
        }
        #endregion

        #region 提货券日志

        /// <summary>
        /// 获取单个sku的操作日志
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="orderDetailId"></param>
        /// <returns></returns>
        public List<DeliveryLog> GetDeliveryLogs(long orderId, long orderDetailId, long mallId)
        {
            return deliveryLogsRep.GetListByOrderDetailId(orderId, orderDetailId, mallId);
        }

        #endregion

        /// <summary>
        /// 提货券核销接口数据验证
        /// </summary>
        /// <param name="coupon"></param>
        /// <param name="nowTime"></param>
        /// <returns></returns>
        private Result DeliveryCouponValidity(DeliveryCoupon coupon, DateTime nowTime)
        {
            var result = new Result();
            if (coupon == null)
            {
                result.Message = "提货券不存在";
                result.Code = CodeEnum.Error;
                return result;
            }
            if (coupon.StartValidityTime > nowTime)
            {
                result.Message = string.Format("{0} 的提货券还未生效，生效时间：{1}", coupon.OrderNo + "-" + coupon.Name, coupon.StartValidityTime.ToLocalTime().ToString("yyyy/M/d HH:mm"));
                result.Code = CodeEnum.Error;
                return result;
            }
            if (coupon.UseStatus == DeliveryCouponUseStatus.Out || coupon.EndValidityTime < nowTime)
            {
                result.Message = string.Format("{0} 的提货券已过期", coupon.OrderNo + "-" + coupon.Name);
                result.Code = CodeEnum.Error;
                return result;
            }
            if (coupon.UseStatus == DeliveryCouponUseStatus.Used)
            {
                result.Message = string.Format("{0} 的提货券已使用", coupon.OrderNo + "-" + coupon.Name);
                result.Code = CodeEnum.Error;
                return result;
            }
            if (coupon.UseStatus == DeliveryCouponUseStatus.NotUse)
            {
                result.Message = string.Format("{0} 的提货券不可用", coupon.OrderNo + "-" + coupon.Name);
                result.Code = CodeEnum.Error;
                return result;
            }
            return result;
        }

        /// <summary>
        /// 获取提货券
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private DeliveryCoupon GetCoupon(DeliveryCouponVerify model)
        {
            DeliveryCoupon coupon = null;
            if (string.IsNullOrEmpty(model.OrderNo) == false)
            {
                coupon = this.DeliveryCouponRep.Get(r => r.OrderNo == model.OrderNo, sortExp: x => x.CreateTime, sortType: SortType.Descending);
            }
            else
            {
                if (model.ShopID <= 0)
                {
                    coupon = this.DeliveryCouponRep.Get(r => r.MallID == model.MallID && r.VCode == model.SVCode);
                }
                else
                {
                    coupon = this.DeliveryCouponRep.Get(r => r.ShopID == model.ShopID && r.VCode == model.SVCode);
                }
            }
            return coupon;
        }

        /// <summary>
        /// 提货券核销获取订单信息
        /// </summary>
        /// <returns></returns>
        private Result<Order> GetOrderForDeliverCoupon(OrderUnitOfWork work, long orderId)
        {
            var result = new Result<Order>();
            Order order = work.OrderRep.Get(orderId);
            if (order == null)
            {
                result.Message = "未找到提货券对应的订单信息";
                result.Code = CodeEnum.Error;
                return result;
            }
            if (order.IsAllRefund)
            {
                result.Message = "该提货券对应的订单已经退款";
                result.Code = CodeEnum.Error;
                return result;
            }
            if (order.IsRefunding)
            {
                result.Message = "该提货券对应的订单退款中";
                result.Code = CodeEnum.Error;
                return result;
            }
            if (order.OrderStatus == OrderStatus.AuditClose || order.OrderStatus == OrderStatus.SystemClose)
            {
                result.Message = "该提货券对应的订单已经关闭";
                result.Code = CodeEnum.Error;
                return result;
            }
            if (order.IsOpenStockUp && order.OrderStatus != OrderStatus.Accepted && order.OrderStatus != OrderStatus.Accomplished)
            {
                result.Message = "该订单还没有备货，请先备货";
                result.Code = CodeEnum.Error;
                return result;
            }

            result.Data = order;
            return result;

        }
    }
}
