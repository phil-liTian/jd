using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;

namespace Mc.PayCenter.Data.MySqlRepositorys
{
    public interface ITransactionFlowRepository
    {
        Task<List<InOutTradeFlow>> GetListAsync(long mallId, int payTarget,
            TradeType tradeType, string channel, DateTime startTime, DateTime endTime);
    }
}
