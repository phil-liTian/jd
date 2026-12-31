using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.OffLineModels;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IAliOffLineRepository))]
    public class AliOffLineRepository:PayCenterBaseRepository<AliOffLineOrder,string>, IAliOffLineRepository
    {
        /// <summary>
        /// 判断交易是否存在
        /// </summary>
        /// <param name="tradeNo"></param>
        /// <returns></returns>
        public Task<bool> ExistOrder(string tradeNo)
        {
            var filter = Filter.Eq(nameof(AliOffLineOrder.TradeNo), tradeNo);
            return base.ExistsAsync(filter);
        }
        /// <summary>
        /// 根据交易ID查询线下订单
        /// </summary>
        /// <param name="tradeNo"></param>
        /// <returns></returns>
        public Task<List<AliOffLineOrder>> GetAliOffLineOrderList(string tradeNo)
        {
            var filter = Filter.Eq(nameof(AliOffLineOrder.TradeNo), tradeNo);
            return base.GetListAsync(filter);
        }
    }
}
