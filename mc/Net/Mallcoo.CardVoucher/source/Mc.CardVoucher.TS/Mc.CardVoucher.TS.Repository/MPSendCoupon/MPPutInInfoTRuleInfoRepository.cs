using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Repository
{
    /// <summary>
    /// 后台发券的每张券发放结果信息表 - 异步仓储
    /// </summary>
    public class MPPutInInfoTRuleInfoRepositoryAsync : CardVoucherBaseRepositoryAsync_Mongo<MPPutInInfoTRuleInfo, long>
    {
        public async Task AddBatch(IEnumerable<MPPutInInfoTRuleInfo> entitys)
        {
            await InsertBatchAsync(entitys);
        }
    }
}
