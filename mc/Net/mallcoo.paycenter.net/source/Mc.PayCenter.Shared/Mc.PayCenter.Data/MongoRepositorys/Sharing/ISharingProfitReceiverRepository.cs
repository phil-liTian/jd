using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 分账接收方
    /// </summary>
    public interface ISharingProfitReceiverRepository : IMongoRepository<SharingProfitReceiver, long>
    {
        /// <summary>
        /// 判断是否存在
        /// </summary>
        /// <param name="mchNo"></param>
        /// <param name="pAccountId"></param>
        /// <returns></returns>
        Task<bool> IsExist(string mchNo, long pAccountId);
    }
}
