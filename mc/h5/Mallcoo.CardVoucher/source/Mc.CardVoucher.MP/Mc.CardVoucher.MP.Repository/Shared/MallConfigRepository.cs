using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.CardVoucher.MP.Repository.Shared
{
    /// <summary>
    /// 商场配置表-异步仓储
    /// </summary>
    public class MallConfigRepositoryReaderAsync : MallBaseRepositoryAsync_Mongo<Mc.Mall.Entity.MallConfig, long>
    {
    }

    /// <summary>
    /// 商场配置表-同步仓储
    /// </summary>
    public class MallConfigRepository : MallBaseRepository_Mongo<Mc.Mall.Entity.MallConfig, long>
    {
    }
}
