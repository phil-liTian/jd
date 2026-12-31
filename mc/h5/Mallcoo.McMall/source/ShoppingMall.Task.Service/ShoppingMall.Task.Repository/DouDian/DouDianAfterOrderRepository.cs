using ShoppingMall.Entity.DouDian;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.Task.Repository.DouDian
{
    /// <summary>
    /// 抖店售后单表 仓储
    /// </summary>
    public class DouDianAfterOrderRepository : ShoppingMallBaseRepository_Mongo<DouDianAfterOrder, string>
    {
        /// <summary>
        /// 添加一条数据
        /// </summary>
        /// <param name="entity"></param>
        public Tuple<bool, string> Add(DouDianAfterOrder entity)
        {
            try
            {
                Insert(entity);
                return new Tuple<bool, string>(true, "成功");
            }
            catch (Exception ex)
            {
                return new Tuple<bool, string>(false, ex.Message);
            }
        }

        /// <summary>
        /// 根据抖店销售单ID获取起对应的销售单数据
        /// </summary>
        /// <param name="afterSaleID"></param>
        /// <returns></returns>
        public DouDianAfterOrder GetByAfterSaleID(long afterSaleID)
        {
            var filter = Filter.Where(x => x.AfterSaleID == afterSaleID);

            return Get(filter);
        }

        /// <summary>
        /// 退单信息补全
        /// </summary>
        /// <param name="afterOrder"></param>
        public void ComplementReturnOrderInfo(DouDianAfterOrder afterOrder)
        {
            var filter = Filter.Where(x => x.ID == afterOrder.ID);
            var update = Update.Set(x => x.OrderInfo.SkuOrderInfoList, afterOrder.OrderInfo.SkuOrderInfoList)
                .Set(x => x.UpdateTime, DateTime.Now);

            UpdateOne(filter, update);
        }
    }
}
