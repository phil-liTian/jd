using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.OffLineModels;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IWxOffLineRepository))]
    public class WxOffLineRepository : PayCenterBaseRepository<WxOffLineOrder, string>, IWxOffLineRepository
    {
        /// <summary>
        /// 判断交易是否存在
        /// </summary>
        /// <param name="tradeNo"></param>
        /// <returns></returns>
        public Task<bool> ExistOrder(string tradeNo)
        {
            var filter = Filter.Eq(nameof(WxOffLineOrder.TransactionId), tradeNo);
            return base.ExistsAsync(filter);
        }

        /// <summary>
        /// 获取微信订单信息
        /// </summary>
        /// <param name="tradeNo"></param>
        /// <returns></returns>
        public Task<WxOffLineOrder> GetOrderByTradeNo(string tradeNo)
        {
            var filter = Filter.Eq(nameof(WxOffLineOrder.TransactionId), tradeNo);
            return base.GetAsync(filter);
        }
    }
}
