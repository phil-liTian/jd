using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;

namespace ShoppingMall.CMS.Repository.MongoDB.Custom
{
    /// <summary>
    /// 定制单
    /// </summary>
    public class CustomOrderRepository : ShoppingMallCustomBaseRep_Mongo<CustomOrder, long>
    {
        public List<CustomOrder> GetList(long mallID, long shopId, string searchKey, long cOrderId, List<long> searchCOrderIds, int orderStatus, DateTime? completeTime, int pageIndex = 1, int pageSize = 10, Enum.Custom.CDeliverTypeEnum? deliverType = null)
        {
            var filter = GetListFilter(mallID, shopId, searchKey, completeTime, deliverType, cOrderId, searchCOrderIds, orderStatus);

            int limit = pageSize;
            int skip = (pageIndex - 1) * pageSize;
            var sort = Sort.Descending(x => x.CreateTime);

            if (deliverType.HasValue && deliverType.Value == Enum.Custom.CDeliverTypeEnum.Deposit)
            {

                sort = Sort.Combine(new List<SortDefinition<CustomOrder>> {
                         Sort.Ascending(t=>t.OrderDepositStatus),
                        Sort.Ascending(t=>t.ID) });
            }
            else if (deliverType.HasValue)
            {
                sort = Sort.Combine(new List<SortDefinition<CustomOrder>> {
                         Sort.Ascending(t=>t.OrderPostStatus),
                        Sort.Ascending(t=>t.ID) });
            }

            return this.GetList(filter: filter, null, sort: sort, limit, skip);
        }

        public long GetCount(long mallID, long shopId, string searchKey, DateTime? completeTime, Enum.Custom.CDeliverTypeEnum? deliverType = null, long cOrderId = 0, List<long> searchCOrderIds = null, int orderStatus = 0)
        {
            var filter = GetListFilter(mallID, shopId, searchKey, completeTime, deliverType, cOrderId, searchCOrderIds, orderStatus);
            return this.Count(filter);
        }

        private FilterDefinition<CustomOrder> GetListFilter(long mallID, long shopId, string searchKey, DateTime? completeTime, Enum.Custom.CDeliverTypeEnum? deliverType, long cOrderId, List<long> searchCOrderIds, int orderStatus)
        {
            var filterList = new List<FilterDefinition<CustomOrder>>();
            filterList.Add(Filter.Where(r =>
             /*(r.COrderStatus != Enum.Custom.COrderStatus.UnPay && 
              r.COrderStatus != Enum.Custom.COrderStatus.Refunded && 
              r.COrderStatus != Enum.Custom.COrderStatus.UserClose &&
              r.COrderStatus != Enum.Custom.COrderStatus.SystemClose) && */  //用户退款通过订单号搜索时需展示
             r.Status == Status.Normal
            && r.MallID == mallID && r.ShopID == shopId&&(r.ActType==ActTypeEnum.Normal||r.ActType==ActTypeEnum.Creation)));

            if (!string.IsNullOrWhiteSpace(searchKey) && cOrderId == 0 && searchCOrderIds.Count==0)
            {
                searchKey = searchKey.Trim();
                //暂时先这么处理，后续再优化
                if (!searchKey.ToLower().StartsWith("smo"))
                {
                    searchKey = searchKey.ToUpper();
                }
                else
                {
                    searchKey = searchKey.ToUpper().Replace("SMO", "smo");
                }

                filterList.Add(Filter.Where(r => r.OrderNo.Contains(searchKey) && (
                 r.COrderStatus != Enum.Custom.COrderStatus.UnPay &&
                 r.COrderStatus != Enum.Custom.COrderStatus.UserClose &&
                 r.COrderStatus != Enum.Custom.COrderStatus.SystemClose
                )));
            }
            else
            {
                filterList.Add(
                           Filter.Where(r => r.COrderStatus != Enum.Custom.COrderStatus.UnPay &&
                                        r.COrderStatus != Enum.Custom.COrderStatus.Refunded &&
                                        r.COrderStatus != Enum.Custom.COrderStatus.UserClose &&
                                        r.COrderStatus != Enum.Custom.COrderStatus.SystemClose)
                    );
            }
            if (cOrderId > 0)
            {
                filterList.Add(Filter.Where(r => r.ID == cOrderId));
            }
            else if(searchCOrderIds.Count>0)
            {
                filterList.Add(Filter.Where(r => searchCOrderIds.Contains(r.ID)));
            }
            if (deliverType.HasValue)
            {
                filterList.Add(Filter.Where(r => r.DeliverType == deliverType.Value));
            }

            if (orderStatus > 0)
            {

                if (deliverType == CDeliverTypeEnum.Logistics)
                {
                    List<OrderPostStatusEnum> orderStatusList = new List<OrderPostStatusEnum>();

                    var _orderStatus = (OrderPostStatusEnum)orderStatus;
                    switch (_orderStatus)
                    {
                        case OrderPostStatusEnum.MakeTag:
                        case OrderPostStatusEnum.MakingTag:
                            orderStatusList.Add(OrderPostStatusEnum.MakingTag);
                            orderStatusList.Add(OrderPostStatusEnum.MakeTag);
                            break;
                        case OrderPostStatusEnum.PasteTag:
                            orderStatusList.Add(OrderPostStatusEnum.PasteTag);
                            break;
                        case OrderPostStatusEnum.ToBeShipped:
                            orderStatusList.Add(OrderPostStatusEnum.ToBeShipped);
                            break;
                        case OrderPostStatusEnum.SendGoods:
                            orderStatusList.Add(OrderPostStatusEnum.SendGoods);
                            break;
                        case OrderPostStatusEnum.SendingGoods:
                        case OrderPostStatusEnum.Complete:
                            orderStatusList.Add(OrderPostStatusEnum.Complete);
                            orderStatusList.Add(OrderPostStatusEnum.SendingGoods);
                            if (completeTime.HasValue)
                            {
                                var startTime = Convert.ToDateTime(completeTime.Value.ToString("D").ToString());
                                var endTime = Convert.ToDateTime(completeTime.Value.AddDays(1).ToString("D").ToString());
                                filterList.Add(Filter.Where(r => r.EndTime.HasValue && r.EndTime.Value > startTime && r.EndTime.Value < endTime));
                            }
                            break;
                        default:
                            break;
                    }
                    filterList.Add(Filter.Where(r => orderStatusList.Contains(r.OrderPostStatus)));
                }
                else if (deliverType == CDeliverTypeEnum.Deposit)
                {
                    List<OrderDepositStatusEnum> orderStatusList = new List<OrderDepositStatusEnum>();

                    var _orderStatus = (OrderDepositStatusEnum)orderStatus;
                    switch (_orderStatus)
                    {
                        case OrderDepositStatusEnum.MakeTag:
                        case OrderDepositStatusEnum.MakingTag:
                            orderStatusList.Add(OrderDepositStatusEnum.MakingTag);
                            orderStatusList.Add(OrderDepositStatusEnum.MakeTag);
                            break;
                        case OrderDepositStatusEnum.ToBeWarehoused:
                            orderStatusList.Add(OrderDepositStatusEnum.ToBeWarehoused);
                            break;
                        case OrderDepositStatusEnum.Complete:
                            orderStatusList.Add(OrderDepositStatusEnum.Complete);
                            if (completeTime.HasValue)
                            {
                                var startTime = Convert.ToDateTime(completeTime.Value.ToString("D").ToString());
                                var endTime = Convert.ToDateTime(completeTime.Value.AddDays(1).ToString("D").ToString());
                                filterList.Add(Filter.Where(r => r.EndTime.HasValue && r.EndTime.Value > startTime && r.EndTime.Value < endTime));
                            }
                            break;
                        default:
                            break;
                    }
                    filterList.Add(Filter.Where(r => orderStatusList.Contains(r.OrderDepositStatus)));
                }
            }


            return Filter.And(filterList);
        }


        /// <summary>
        /// 用户订单列表查询
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="mobile"></param>
        /// <param name="status"></param>
        /// <param name="pageID">分页ID</param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public List<CustomOrder> GetListByUser(long mallID, long userID, string mobile, ListOrderStatus status, long pageID, int limit)
        {
            var filter = GetListByUserFilter(mallID, userID, mobile, status, pageID);
            var sort = Sort.Descending(x => x.ID);

            return GetList(filter, sort: sort, limit: limit);
        }

        /// <summary>
        /// 用户订单列表查询总数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="mobile"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public long GetListByUserTotalCount(long mallID, long userID, string mobile, ListOrderStatus status)
        {
            var filter = GetListByUserFilter(mallID, userID, mobile, status, 0);
            return Count(filter);
        }

        /// <summary>
        /// 获取用户订单列表查询条件
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="mobile"></param>
        /// <param name="status"></param>
        /// <param name="pageID"></param>
        /// <returns></returns>
        public FilterDefinition<CustomOrder> GetListByUserFilter(long mallID, long userID, string mobile, ListOrderStatus status, long pageID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.Status == Status.Normal);
            if (!string.IsNullOrWhiteSpace(mobile))
            {
                filter &= Filter.Where(x => x.Mobile == mobile);
            }
            else
            {
                filter &= Filter.Where(x => x.UID == userID);
            }
            if (pageID > 0)
            {
                filter &= Filter.Where(x => x.ID < pageID);
            }
            switch (status)
            {
                case ListOrderStatus.All: //全部 除了未支付订单
                    filter &= Filter.Where(x => x.COrderStatus != COrderStatus.UnPay);
                    break;
                case ListOrderStatus.UnPay:
                    filter &= Filter.Where(x => x.COrderStatus == COrderStatus.UnPay);
                    break;
                default:

                    break;
            }

            return filter;
        }

        /// <summary>
        /// 根据主键获取对应实体
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public CustomOrder GetByID(long id, long mallID)
        {
            var filter = Filter.Where(x => x.ID == id && x.MallID == mallID && x.Status == Status.Normal);
            return Get(filter);
        }

        /// <summary>
        /// 修改定制单物流地址信息
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallID"></param>
        /// <param name="receiver"></param>
        /// <param name="receiverPhone"></param>
        /// <param name="provinceID"></param>
        /// <param name="province"></param>
        /// <param name="cityID"></param>
        /// <param name="city"></param>
        /// <param name="districtID"></param>
        /// <param name="district"></param>
        /// <param name="townID"></param>
        /// <param name="town"></param>
        /// <param name="receiveAddress"></param>
        /// <param name="updateID"></param>
        /// <param name="updateName"></param>
        public void UpdateAddress(long id, long mallID, string receiver, string receiverPhone, int provinceID, string province, int cityID, string city
            , int districtID, string district, int townID, string town, string receiveAddress, long updateID, string updateName)
        {
            var filter = Filter.Where(x => x.ID == id && x.MallID == mallID);
            var update = Update.Set(x => x.Receiver, receiver).Set(x => x.ReceiverPhone, receiverPhone).Set(x => x.ProvinceID, provinceID).Set(x => x.Province, province)
                .Set(x => x.CityID, cityID).Set(x => x.City, city).Set(x => x.DistrictID, districtID).Set(x => x.District, district)
                .Set(x => x.TownID, townID).Set(x => x.Town, town).Set(x => x.ReceiveAddress, receiveAddress)
                .Set(x => x.UpdatorID, updateID).Set(x => x.Updator, updateName).Set(x => x.UpdateTime, DateTime.Now);

            UpdateOne(filter, update);
        }

        #region 根据定制单编号查询
        public CustomOrder GetByOrderNo(string orderNo)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.DeliverType, Enum.Custom.CDeliverTypeEnum.Logistics),
                                Filter.Eq(x => x.OrderNo, orderNo)
                );
            return base.Get(filter);
        }
        #endregion


        #region 查询数据
        public List<CustomOrder> GeGteIDList(long id)
        {
            var filter = Filter.And(
                                Filter.Gt(x => x.ID, id),
                                Filter.Eq(x => x.DeliverType, CDeliverTypeEnum.Logistics),
                                Filter.Ne(x => x.COrderStatus, COrderStatus.UnPay),
                                Filter.Ne(x => x.COrderStatus, COrderStatus.Refunded),
                                Filter.Ne(x => x.COrderStatus, COrderStatus.UserClose),
                                Filter.Ne(x => x.COrderStatus, COrderStatus.SystemClose)
                );
            var projection = Projection.Include(x => x.ID);
            return base.GetList(filter: filter, projection: projection);
        }
        #endregion

        #region 调整为未打印
        public void UpdateReprint(long id)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update.Set(x => x.Reprint, 0);
            base.UpdateOne(filter: filter, update: update);
        }
        #endregion


        public List<CustomOrder> GetListForExport(FilterDefinition<CustomOrder> filter, int pageIndex, int pageSize)
        {
            var sortBy = Sort.Descending(r => r.CreateTime);
            var project = Projection.Include(x => x.ID)
                .Include(x => x.OrderID).Include(x => x.OrderNo).Include(x => x.COrderStatus).Include(x => x.OrderTradeID)
                .Include(x => x.PayTime).Include(x => x.ReceiptTime).Include(x => x.ShopID)
                .Include(x => x.TotalPrice).Include(x => x.TotalPoints).Include(x => x.SubTotalPrice).Include(x => x.SubTotalPoints)
                .Include(x => x.TransactionIds).Include(x => x.OrderTradeID);
            return this.GetList(filter, sort: sortBy, projection: project, limit: pageSize, skip: (pageIndex - 1) * pageSize);
        }
    }
}
