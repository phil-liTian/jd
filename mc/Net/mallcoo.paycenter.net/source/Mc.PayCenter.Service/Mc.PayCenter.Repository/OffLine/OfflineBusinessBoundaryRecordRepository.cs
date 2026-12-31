using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.OffLine
{
    /// <summary>
    /// 商圈边界订单功能
    /// </summary>
    [DependencyIoc(typeof(IOfflineBusinessBoundaryRecordRepository))]
    public class OfflineBusinessBoundaryRecordRepository : PayCenterBaseRepository<OffLineBusinessBoundaryRecord, long>, IOfflineBusinessBoundaryRecordRepository
    {
    }
}
