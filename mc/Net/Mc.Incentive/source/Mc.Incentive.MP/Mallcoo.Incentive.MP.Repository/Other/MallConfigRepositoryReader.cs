using Mc.Incentive.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.MP.Repository
{
    /// <summary>
    /// 商场配置表-异步仓储
    /// </summary>
    public class MallConfigRepositoryReaderAsync : MallSPBaseRepository_Mongo<Mc.Mall.Entity.MallConfig, long>
    {
    }
}
