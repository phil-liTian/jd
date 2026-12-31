using MallCoo.Framework.MongoDB;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Record;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ShoppingMall.OpenService.Repository
{
    public class OrderSkuMappingRepository : ShoppingMallBaseRepository_Mongo<OrderSkuMapping, long>
    {
        public OrderSkuMapping GetByThridPartyOrderNo(string tpOrderId)
        {
            return base.Get(x => x.ThirdPartyOrderNo == tpOrderId, sortExp: x => x.CreateTIme, sortType: SortType.Descending);
        }

        /// <summary>
        /// 获取未发货且未退货的第三方订单
        /// </summary>
        /// <param name="mallcooOrderID"></param>
        /// <returns></returns>
        public List<OrderSkuMapping> GetUnSendByMallCooOrderId(long mallcooOrderID)
        {
            return base.GetList(x => x.OrderID == mallcooOrderID
            && x.ThirdPartyOrderStatus != ThirdPartyOrderStatus.Send
            && x.ThirdPartyOrderStatus != ThirdPartyOrderStatus.Refunded//发货前，存在已申请退款的情况
            );
        }

        /// <summary>
        /// 变更指定一批订单关联关系表的第三方订单状态
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="thirdPartyOrderStatus"></param>
        public void UpdateManyTpStatusByIDs(IEnumerable<long> ids, ThirdPartyOrderStatus thirdPartyOrderStatus)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            var update = Update.Set(x => x.ThirdPartyOrderStatus, thirdPartyOrderStatus);
            UpdateMany(filter, update);
        }

    }
}
