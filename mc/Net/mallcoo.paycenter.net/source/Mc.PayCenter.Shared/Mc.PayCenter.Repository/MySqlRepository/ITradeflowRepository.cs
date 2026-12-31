using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.MySqlRepository
{
    /// <summary>
    /// 支付成功交易流水
    /// </summary>
    public interface ITradeflowRepository : IMySqlRepository<TradeFlow>
    {
    }
}
