using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo
{
    /// <summary>
    /// 分账流水仓储
    /// </summary>
    [DependencyIoc(typeof(ISharingProfitFlowRepository))]
    public class SharingProfitFlowRepository : PayCenterBaseRepository<SharingProfitFlow, string>, ISharingProfitFlowRepository
    {

    }
}
