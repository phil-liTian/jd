using Mc.PayCenter.Entity.OffLineModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 微信线下订单
    /// </summary>
    public interface IWxOffLineRepository : IMongoRepository<WxOffLineOrder, string>
    {
        //验证是否存在
        Task<bool> ExistOrder(string transactionId);

        /// <summary>
        /// 获取微信订单信息
        /// </summary>
        /// <param name="tradeNo"></param>
        /// <returns></returns>
        Task<WxOffLineOrder> GetOrderByTradeNo(string tradeNo);
    }
}
