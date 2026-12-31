using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository
{
    /// <summary>
    /// 交易记录仓储
    /// </summary>
    public class TradeRecordRepo : CustomBaseRepository_Mongo<TradeRecord, long>
    {
        
    }
}
