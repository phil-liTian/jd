using Mc.Incentive.Entity;
using Mc.Incentive.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.MP.Repository.Record
{
    /// <summary>
    /// 用户额外参与机会使用记录表 异步仓储
    /// </summary>
    public class ExtraChanceUseRecordRepositoryAsync : Ext_IncentiveBaseRepositoryAsync_Mongo<ExtraChanceUseRecord, string>
    {
        #region 获取指定用户额外参与机会的使用记录列表
        /// <summary>
        /// 获取指定用户额外参与机会的使用记录列表
        /// </summary>
        /// <param name="eciID">用户额外参与机会表主键ID</param>
        /// <returns></returns>
        public async Task<List<ExtraChanceUseRecord>> GetListByECIID(long eciID)
        {
            return await GetListAsync(x => x.ECIID == eciID);
        }
        #endregion
    }
}
