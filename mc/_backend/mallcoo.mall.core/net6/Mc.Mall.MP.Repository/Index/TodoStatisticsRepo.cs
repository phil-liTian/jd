using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;

namespace Mc.Mall.MP.Repository.Index
{
    public class TodoStatisticsRepo: MallBase_OPLog_Repository_Mongo<TodoStatistics, long>
    {

        #region 删除
        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="id">唯一ID</param>
        /// <returns></returns>

        public async Task<bool> UpdateStatus(long id)
        {
            var filter = Filter.Eq(nameof(TodoStatistics.ID), id);
            var update = Update.Set(nameof(TodoStatistics.Status), Status.Deleted);
            var updateEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            if (updateEn != null) return true; else return false;
        }

        #endregion

    }
}
