using ShoppingMall.Repository.Mongo;
using ShoppingMall.Entity;
using System.Collections.Generic;
using System;
using MongoDB.Driver;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    ///第三方订单关联关系 仓储
    /// </summary>
    public class OrderSkuMappingRepository : ShoppingMallBaseRepository_Mongo<OrderSkuMapping, long>
    {
        /// <summary>
        /// 根据订单明细ID获取映射关系
        /// </summary>
        /// <param name="orderDetailID"></param>
        /// <returns></returns>
        public OrderSkuMapping GetByOrderDetailID(long orderDetailID)
        {
            return base.Get(x => x.OrderDetailID == orderDetailID);
        }

        /// <summary>
        /// 获取模拟的物流信息
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public List<Express> GetMonitorExpresstByOrderId(long orderId,string orderNo)
        {
            List<Express> expressList = new List<Express>();

            var skuMappingList = base.GetList(x => x.OrderID == orderId);

            foreach (var skuMapping in skuMappingList)
            {
                Express express = new Express()
                {
                    ID = Convert.ToInt64(skuMapping.ThirdPartyOrderNo),//第三方订单ID作为Express.ID
                    OrderID = skuMapping.OrderID,
                    OrderNo= orderNo,
                    CompanyName = "京东自营",
                    CompanyCode = "jdzy",
                    ExpressNumber = skuMapping.OrderDetailID.ToString(),
                };
                expressList.Add(express);
            }
            return expressList;
        }


        /// <summary>
        /// 根据订单id集合获取
        /// </summary>
        /// <param name="orderIds"></param>
        /// <returns></returns>
        public List<OrderSkuMapping> GetListByOrderIds(List<long> orderIds) {
            var filter = Filter.Where(x => orderIds.Contains(x.OrderID));
            var project = Projection.Include(x => x.OrderID)
                .Include(x => x.OrderDetailID)
                .Include(x => x.ParentTPOrderNo)
                .Include(x => x.ThirdPartyOrderNo)
                .Include(x => x.ThirdPartySkuID)
                .Include(x => x.ThirdPartyOrderStatus);
            return GetList(filter, project);
        }
    }
}
