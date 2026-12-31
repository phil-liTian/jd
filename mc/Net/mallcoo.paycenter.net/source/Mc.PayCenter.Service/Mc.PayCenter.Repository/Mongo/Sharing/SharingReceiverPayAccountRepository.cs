using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Sharing;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo
{
    /// <summary>
    /// 分账接收方支付账号仓储
    /// </summary>
    [DependencyIoc(typeof(ISharingReceiverPayAccountRepository))]
    public class SharingReceiverPayAccountRepository : PayCenterBaseRepository<SharingReceiverPayAccount, string>, ISharingReceiverPayAccountRepository
    {
        //public async Task<bool> IsExist(string mchNo, long pAccountId)
        //{
        //    var filter = Filter.Where(l => l.MchNo == mchNo && l.BindState == Enum.ReceiverBindState.Binded && l.PAccountId == pAccountId);
        //    return await ExistsAsync(filter: filter);
        //}
    }
}
