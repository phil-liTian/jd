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
    /// 线下渠道签约
    /// </summary>
    public interface IOfflineChannelSignRecordRepository : IMongoRepository<OfflineChannelSignRecord, string>
    {
        /// <summary>
        /// 通过关键字段插入offlinechannelsignrecord表
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        Task UpsertRecord(OfflineChannelSignRecord record);




        /// <summary>
        /// 根据userId查询签约记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="offLineChannel"></param>
        /// <returns></returns>
        Task<OfflineChannelSignRecord> QueryPayChannelSignRecordByUserId(long mallId, long userId, string openId, OffLinePayChannel offLineChannel);


        /// <summary>
        /// 更新记录授权状态
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        Task UpsertRecordAuthorizeState(OfflineChannelSignRecord record);
    }
}
