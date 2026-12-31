using ShoppingMall.Entity;
using ShoppingMall.Entity.Store;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    /// <summary>
    /// 退款退货时的商家收货地址 仓储
    /// </summary>
    public class ReturnAddressRepository : ShoppingMallBaseRepository_Mongo<ReturnAddress, long>
    {
        /// <summary>
        /// 新增一条数据
        /// </summary>
        /// <param name="entity"></param>
        public void Add(ReturnAddress entity)
        {
            Insert(entity);
        }
    }
}
