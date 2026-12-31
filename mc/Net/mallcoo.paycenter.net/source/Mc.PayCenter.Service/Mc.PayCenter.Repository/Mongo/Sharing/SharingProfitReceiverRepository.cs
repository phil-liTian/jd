using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum.PlatformAccount;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo
{
    /// <summary>
    /// 分账接收方
    /// </summary>
    [DependencyIoc(typeof(ISharingProfitReceiverRepository))]
    public class SharingProfitReceiverRepository : PayCenterBaseRepository<SharingProfitReceiver, long>, ISharingProfitReceiverRepository
    {
        /// <summary>
        /// 判断是否存在
        /// </summary>
        /// <param name="mchNo"></param>
        /// <param name="pAccountId"></param>
        /// <returns></returns>
        public async Task<bool> IsExist( string mchNo,long pAccountId)
        {
            var filter = Filter.Where(l => l.MchNo==mchNo&& l.BindState == Enum.ReceiverBindState.Binded && l.PAccountId==pAccountId);
            return await ExistsAsync(filter: filter);
        }
    }
}
