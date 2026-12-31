using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 白条开通记录数据
    /// </summary>
    public interface IPayChannelSignRecordRepository : IMongoRepository<PayChannelSignRecord, string>
    {
        /// <summary>
        /// 获取签约数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="guid"></param>
        /// <returns></returns>
        Task<PayChannelSignRecord> GetPayChannelSignRecord(long mallId, string guid);

    }
}
