using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.Enum.PageBuild;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class IndexPageLogRepo : BaseETRepo<IndexPageLog, long>
    {
        private FilterDefinition<IndexPageLog> GetFilterForList(long mallID, PlatForm? platForm, PageType? pageType)
        {
            var filterList = new List<FilterDefinition<IndexPageLog>>();
            filterList.Add(Filter.Where(t => t.MallID == mallID));
            filterList.Add(Filter.Where(t => t.PublishState==1));
            filterList.Add(Filter.Where(t => t.Status == Status.Normal));
            if (platForm.HasValue)
            {
                filterList.Add(Filter.Where(t => t.PlatForm == platForm));
            }
            if (pageType.HasValue)
            {
                if (pageType == PageType.IndexPage)
                {
                    filterList.Add(Filter.Where(t => t.PageType != PageType.UCPage));
                }
                else
                {
                    filterList.Add(Filter.Where(t => t.PageType == pageType));
                }
            }
            var filter = Filter.And(filterList);
            return filter;
        }


        public async Task<List<IndexPageLog>> GetList(long mallID, PlatForm? platForm, PageType? pageType, string sf, string sd, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilterForList(mallID, platForm, pageType);

            SortDefinition<IndexPageLog> sort = null;
            sort = Sort.Descending(t => t.UpdateTime);

            int limit = pageSize;
            int skip = (pageIndex - 1) * pageSize;


            var list = await GetListAsync(filter, sort: sort, limit: limit, skip: skip);
            return list;
        }

        public async Task<long> GetCount(long mallID, PlatForm? platForm, PageType? pageType)
        {
            var filter = GetFilterForList(mallID, platForm, pageType);

            var count = await CountAsync(filter);
            return count;
        }


        #region  新版本方法
        /// <summary>
        /// 新版本方法
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<IndexPageLog>, long>> GetPageLogList(long mallId, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.And(Filter.Eq(x => x.MallID, mallId), Filter.Ne(x => x.PageType, PageType.WxMiniLogin));
            var projection = Projection.Include(x => x.PageSettingName)
                                       .Include(x => x.UpdateTime)
                                       .Include(x => x.Creator)
                                       .Include(x => x.UpdatorID)
                                       .Include(x => x.Updator);
            var count = await CountAsync(filter: filter);
            var list = await base.GetListAsync(filter: filter, projection: projection, sort: Sort.Descending(x => x.ID), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<IndexPageLog>, long>(list, count);
        }
        #endregion


    }
}
