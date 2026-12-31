using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo.Account
{
    /// <summary>
    /// 签约相关记录
    /// </summary>
    [DependencyIoc(typeof(IPayChannelSignRecordRepository))]
    public class PayChannelSignRecordRepository : PayCenterBaseRepository<PayChannelSignRecord, string>, IPayChannelSignRecordRepository
    {
        /// <summary>
        /// 获取签约相关数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="guid"></param>
        /// <returns></returns>
        public Task<PayChannelSignRecord> GetPayChannelSignRecord(long mallId, string guid)
        {
            var filter = Filter.Eq(nameof(PayChannelSignRecord.MallId), mallId)
                & Filter.Eq(nameof(PayChannelSignRecord.ID), guid)
                & Filter.Gt(nameof(PayChannelSignRecord.CreateTime), DateTime.Now.AddYears(-1));
            return this.GetAsync(filter);
        }
    }
}
