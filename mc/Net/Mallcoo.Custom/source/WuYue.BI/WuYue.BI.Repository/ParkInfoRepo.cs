using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using WuYue.BI.Entity;
using WuYue.BI.Repository.Mongo;

namespace WuYue.BI.Repository
{
    /// <summary>
    /// 车场管理
    /// </summary>
    public class ParkInfoRepo : WuYueBIBaseRepository_Mongo<ParkInfo, long>
    {
        public async Task<ParkInfo> GetAsync(Expression<Func<ParkInfo, bool>> filterExp, Expression<Func<ParkInfo, object>> includeFieldExp = null, Expression<Func<ParkInfo, object>> sortExp = null, SortType sortType = SortType.Ascending)
        {
            var entity = await base.GetAsync(filterExp, includeFieldExp, sortExp, sortType);
            return entity;
        }

        public async Task<Tuple<long, List<ParkInfo>>> GetListPageAsync(
            FilterDefinition<ParkInfo> filter = null,
            SortDefinition<ParkInfo> sort = null,
            SortType sortType = SortType.Ascending,
            int pageIndex = 1,
            int pageSize = 5
            )
        {
            var tuple = await base.GetListPageAsync(filter, sort, sortType, pageIndex, pageSize);
            return tuple;
        }
        public async Task<Tuple<long, List<ParkInfo>>> GetListPageAsync(
            System.Linq.Expressions.Expression<Func<ParkInfo, bool>> whereExp,
            System.Linq.Expressions.Expression<Func<ParkInfo, object>> sortExp = null,
            SortType sortType = SortType.Ascending,
            int pageIndex = 1,
            int pageSize = 5
            )
        {
            var tuple = await base.GetListPageAsync(whereExp, sortExp, sortType, pageIndex, pageSize);
            return tuple;
        }


        public new async Task<List<ParkInfo>> GetListAsync(Expression<Func<ParkInfo, bool>> filterExp = null, Expression<Func<ParkInfo, object>> includeFieldExp = null, Expression<Func<ParkInfo, object>> sortExp = null, SortType sortType = SortType.Ascending, int limit = 0, int skip = 0, BsonValue hint = null, ReadPreference readPreference = null)
        {
            var list = await base.GetListAsync(filterExp, includeFieldExp, sortExp, sortType, limit, skip, hint, readPreference);
            return list;
        }
        public new async Task<List<ParkInfo>> GetListAsync(FilterDefinition<ParkInfo> filter, ProjectionDefinition<ParkInfo, ParkInfo> projection = null, SortDefinition<ParkInfo> sort = null, int limit = 0, int skip = 0, BsonValue hint = null, ReadPreference readPreference = null)
        {
            var list = await base.GetListAsync(filter, projection, sort, limit, skip, hint, readPreference);
            return list;
        }

        public async Task ClearParkInfoAsync()
        {
            var now = DateTime.Now.Date;
            await UpdateManyAsync(o => o.UpdateTime < now, Update.Set(o => o.EmptyCount, 0).Set(o => o.InCount, 0).Set(o => o.OutCount, 0));
        }
    }
}
