using ShoppingMall.Entity;
using ShoppingMall.Entity.Other;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo
{
    /// <summary>
    /// 第三方订单自主购买任务表 仓储
    /// </summary>
    public class ThirdPartyOrderBuyTaskRepository : ShoppingMallBaseRepository_Mongo<ThirdPartyOrderBuyTask, string>
    {
        /// <summary>
        /// 新增一条数据
        /// </summary>
        /// <param name="entity"></param>
        public void Add(ThirdPartyOrderBuyTask entity)
        {
            Insert(entity);
        }

        /// <summary>
        /// 根据订单编号获取其对应的任务实体
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        public ThirdPartyOrderBuyTask GetByOrderNo(string orderNo)
        {
            var filter = Filter.Where(x => x.OrderNo == orderNo);

            return Get(filter);
        }
    }
}
