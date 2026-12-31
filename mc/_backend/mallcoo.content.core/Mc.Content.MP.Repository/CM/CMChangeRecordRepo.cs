using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Content.BaseRepository.Mongo;
using Mc.Content.Entity.CM;
using Mc.Content.Enum.CM;
using Mc.Content.Enum.Common;
using MongoDB.Driver;

namespace Mc.Content.MP.Repository.CM
{
    public class CMChangeRecordRepo : ContentBaseRepository_Mongo<CMChangeRecord, long>
    {
        /// <summary>
        /// 查询变更记录列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<IEnumerable<CMChangeRecord>> GetListAsync(long id,long mallID)
        {
            var filterList = new List<FilterDefinition<CMChangeRecord>>() { Filter.Eq(t => t.CustomerID, id ) };
            filterList.Add(Filter.Eq(t => t.MallID, mallID));
            filterList.Add(Filter.Eq(t => t.Status, Status.Normal));
            filterList.Add(Filter.Eq(t => t.IsDelete, false));
            var filter = Filter.And(filterList);
            SortDefinition<CMChangeRecord> sort = Sort.Descending(t => t.ID);
            List<CMChangeRecord> result = new List<CMChangeRecord>();
            try
            {
                result = await GetListAsync(filter);
            }
            catch (Exception e)
            {

            }

            return result;
        }


        #region 新增
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns></returns>
        public async Task<bool> InsertCMChangeRecordAsync(CMChangeRecord entity)
        {
            await InsertAsync(entity);
            if (entity.ID > 0)
            {
                return true;
            }
            else
            {

                return false;
            }

        }

        #endregion



    }
}
