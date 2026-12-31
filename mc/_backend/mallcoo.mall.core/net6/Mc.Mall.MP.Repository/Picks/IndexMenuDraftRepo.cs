using Mc.Mall.Entity;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class IndexMenuDraftRepo : BaseETRepo<IndexMenuDraft, long>
    {

        #region 2.5方法

        #region 获取数据
        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="menuIdList"></param>
        /// <returns></returns>
        public async Task<List<IndexMenuDraft>> GetMenuList(long mallId, List<long> menuIdList)
        {
            var filter = Filter.And(Filter.Eq(nameof(IndexMenuDraft.MallID), mallId),
                                    Filter.In(nameof(IndexMenuDraft.ID), menuIdList));
            var projection = Projection.Include(x => x.IndexMenuStyle).Include(x => x.PageAsseID);
            return await base.GetListAsync(filter: filter, projection: projection);
        }

        #endregion

        #endregion
    }
}
