using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using ShoppingMall.Enum.Custom;

namespace ShoppingMall.ClientApp.Repository.Mongo.Custom
{
    /// <summary>
    /// 定制单
    /// </summary>
    public class CustomOrderRepository : ShoppingMallCustomBaseRep_Mongo<CustomOrder, long>
    {
        /// <summary>
        /// 获取订单查询的基础搜索条件
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        private FilterDefinition<CustomOrder> GetBaseFilter(long mallID, long userID)
        {
            return Filter.Where(x => x.UID == userID && x.MallID == mallID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
        }

        /// <summary>
        /// 获取查询的基础字段条件
        /// </summary>
        /// <returns></returns>
        private ProjectionDefinition<CustomOrder> GetBaseProjection()
        {
            return Projection.Exclude(x => x.CreatorID).Exclude(x => x.Creator)
                .Exclude(x => x.UpdatorID).Exclude(x => x.Updator).Exclude(x => x.UpdateTime);
        }

        #region 订单列表查询


        /// <summary>
        /// 按照指定条件，获取用户订单列表
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        private List<CustomOrder> GetListByFilter(FilterDefinition<CustomOrder> filter, long mallID, long userID, int pageSize, int pageIndex)
        {
            filter = Filter.And(GetBaseFilter(mallID, userID), filter);
            var projection = GetBaseProjection();

            var sort = Sort.Descending(x => x.CreateTime);

            int skipCount = (pageIndex - 1) * pageSize;

            return GetList(filter: filter, projection: projection, sort: sort, limit: pageSize, skip: skipCount);
        }

        public FilterDefinition<CustomOrder> GetCustomFilter(long bcOrderID, string searchKey)
        {
            var filterList = new List<FilterDefinition<CustomOrder>>();

            if (bcOrderID >= 0)
            {
                //批量订单号
                filterList.Add(Filter.Where(t => t.BCOrderID == bcOrderID));
            }

            if (!string.IsNullOrEmpty(searchKey))
            {
                //收件人、收件手机号
                filterList.Add(Filter.Where(t => t.Receiver.Contains(searchKey) || t.ReceiverPhone.Contains(searchKey)));

                //收件手机号
                //filterList.Add(Filter.Where(t => t.ReceiverPhone.Contains(searchKey)));
            }

            var filter = Filter.And(filterList);
            return filter;
        }

        /// <summary>
        /// 获取全部订单列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public List<CustomOrder> GetAll(long mallID, long userID, int pageSize, int pageIndex, FilterDefinition<CustomOrder> customFilter = null)
        {
            var filter = Filter.Where(x => true);
            if (customFilter != null)
            {
                filter = Filter.And(filter, customFilter);
            }
            return GetListByFilter(filter, mallID, userID, pageSize, pageIndex);
        }

        /// <summary>
        /// 获取待支付订单列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public List<CustomOrder> GetUnPay(long mallID, long userID, int pageSize, int pageIndex, FilterDefinition<CustomOrder> customFilter = null)
        {
            var filter = Filter.Where(x => x.COrderStatus == Enum.Custom.COrderStatus.UnPay);
            if (customFilter != null)
            {
                filter = Filter.And(filter, customFilter);
            }
            return GetListByFilter(filter, mallID, userID, pageSize, pageIndex);
        }

        /// <summary>
        /// 获取待发货订单列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public List<CustomOrder> GetUnSend(long mallID, long userID, int pageSize, int pageIndex, FilterDefinition<CustomOrder> customFilter = null)
        {
            var statusList = new List<COrderStatus>()
            {
                COrderStatus.UnSend,
                COrderStatus.Customing,
                COrderStatus.Deposit,
                COrderStatus.UnCustom,
                COrderStatus.UnDeposit,
                COrderStatus.PickUp,
            };
            var filter = Filter.Where(x => statusList.Contains(x.COrderStatus));
            if (customFilter != null)
            {
                filter = Filter.And(filter, customFilter);
            }
            return GetListByFilter(filter, mallID, userID, pageSize, pageIndex);
        }

        /// <summary>
        /// 获取待收货订单列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public List<CustomOrder> GetSend(long mallID, long userID, int pageSize, int pageIndex, FilterDefinition<CustomOrder> customFilter = null)
        {
            var filter = Filter.Where(x => x.COrderStatus == Enum.Custom.COrderStatus.Send);
            if (customFilter != null)
            {
                filter = Filter.And(filter, customFilter);
            }
            return GetListByFilter(filter, mallID, userID, pageSize, pageIndex);
        }

        /// <summary>
        /// 获取已完成订单列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public List<CustomOrder> GetAccomplished(long mallID, long userID, int pageSize, int pageIndex, FilterDefinition<CustomOrder> customFilter = null)
        {
            var filter = Filter.Where(x => x.COrderStatus == Enum.Custom.COrderStatus.Accomplished);
            if (customFilter != null)
            {
                filter = Filter.And(filter, customFilter);
            }
            return GetListByFilter(filter, mallID, userID, pageSize, pageIndex);
        }

        /// <summary>
        /// 获取售后订单列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public List<CustomOrder> GetRefund(long mallID, long userID, int pageSize, int pageIndex, FilterDefinition<CustomOrder> customFilter = null)
        {
            var filter = Filter.Where(x => x.COrderStatus == Enum.Custom.COrderStatus.Refunding || x.COrderStatus == Enum.Custom.COrderStatus.Refunded
            || x.COrderStatus == Enum.Custom.COrderStatus.SaleAftering || x.COrderStatus == Enum.Custom.COrderStatus.SaleAftered);
            if (customFilter != null)
            {
                filter = Filter.And(filter, customFilter);
            }
            return GetListByFilter(filter, mallID, userID, pageSize, pageIndex);
        }
        #endregion

        #region 获取指定订单详情
        /// <summary>
        /// 根据定制订单ID 获取指定订单详情
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="id">定制订单ID</param>
        /// <returns></returns>
        public List<CustomOrder> GetDetailById(long mallID, long userID, long id)
        {
            var filter = GetBaseFilter(mallID, userID);
            filter &= Filter.Where(x => x.ID == id);

            return GetList(filter, GetBaseProjection());
        }

        /// <summary>
        /// 根据定制订单ID 获取指定订单详情
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="id">定制订单ID</param>
        /// <returns></returns>
        public CustomOrder GetById(long mallID, long userID, long id)
        {
            var filter = GetBaseFilter(mallID, userID);
            filter &= Filter.Where(x => x.ID == id);

            return Get(filter, GetBaseProjection(), readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 根据定制订单ID 获取指定订单详情
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="id">定制订单ID</param>
        /// <returns></returns>
        public CustomOrder GetById(long mallID, long id)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            filter &= Filter.Where(x => x.ID == id);

            return Get(filter, GetBaseProjection(), readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 根据定制订单ID 获取指定订单详情
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="orderTradeID">交易单ID</param>
        /// <returns></returns>
        public List<CustomOrder> GetDetailByTradeId(long mallID, long userID, long orderTradeID)
        {
            var filter = GetBaseFilter(mallID, userID);
            filter &= Filter.Where(x => x.OrderTradeID == orderTradeID);

            return GetList(filter, GetBaseProjection());
        }

        #endregion

        #region 关闭订单
        /// <summary>
        /// 关闭订单
        /// </summary>
        /// <param name="orderId">Order.ID</param>
        /// <param name="updateId"></param>
        /// <param name="updator"></param>
        public void Cancel(long orderTradeId, long updateId, string updator)
        {
            var filter = Filter.Where(x => x.OrderTradeID == orderTradeId);
            var update = Update.Set(x => x.COrderStatus, Enum.Custom.COrderStatus.UserClose)
                .Set(x => x.UpdatorID, updateId).Set(x => x.Updator, updator).Set(x => x.UpdateTime, DateTime.Now);

            UpdateMany(filter, update);
        }
        #endregion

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
    }
}
