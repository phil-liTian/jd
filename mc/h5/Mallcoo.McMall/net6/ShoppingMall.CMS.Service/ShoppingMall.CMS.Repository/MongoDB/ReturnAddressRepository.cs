using ShoppingMall.Entity;
using ShoppingMall.Entity.Store;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository
{
    /// <summary>
    /// 退款退货时的商家收货地址 仓储
    /// </summary>
    public class ReturnAddressRepository : ShoppingMallBaseRepository_Mongo<ReturnAddress, long>
    {
        /// <summary>
        /// 插入
        /// </summary>
        /// <param name="returnOrder"></param>
        /// <param name="address"></param>
        public void InsertByShopAddress(ReturnOrder returnOrder, ShopAddress address)
        {
            ReturnAddress returnAddress = new ReturnAddress()
            {
                MallID = returnOrder.MallID,
                ShopID = returnOrder.ShopID,
                OrderID = returnOrder.OrderID,
                ReturnOrderID = returnOrder.ID,
                Contact = address.Contact,
                Mobile = address.Mobile,
                Phone = address.Phone,
                ProvinceID = address.ProvinceID,
                Province = address.Province,
                CityID = address.CityID,
                City = address.City,
                DistrictID = address.DistrictID,
                District = address.District,
                TownID = address.TownID,
                Town = address.Town,
                Address = address.Address
            };

            this.Insert(returnAddress);
        }

        /// <summary>
        /// 获取指定退单集合对应的商家收货地址集合
        /// </summary>
        /// <param name="returnOrderIDs"></param>
        /// <returns></returns>
        public List<ReturnAddress> GetListByReturnOrders(IEnumerable<long> returnOrderIDs)
        {
            var filter = Filter.Where(x => returnOrderIDs.Contains(x.ReturnOrderID));

            return GetList(filter);
        }
    }
}
