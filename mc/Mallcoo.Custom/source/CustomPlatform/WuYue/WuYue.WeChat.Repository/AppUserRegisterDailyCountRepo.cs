using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using WuYue.WeChat.Entity;
using WuYue.WeChat.Repository.Mongo;

namespace WuYue.WeChat.Repository
{
    public class AppUserRegisterDailyCountRepo : MallcooStatisticsBaseRepository_Mongo<AppUserRegisterCount, string>
    {
        /// <summary>
        /// collectionName:数据库表名
        /// </summary>
        public AppUserRegisterDailyCountRepo() : base(collectionName: "AppUserRegisterDailyCount")
        { }

        public override Task<List<AppUserRegisterCount>> GetListAsync(FilterDefinition<AppUserRegisterCount> filter, ProjectionDefinition<AppUserRegisterCount, AppUserRegisterCount> projection = null, SortDefinition<AppUserRegisterCount> sort = null, int limit = 0, int skip = 0, BsonValue hint = null, ReadPreference readPreference = null)
        {
            
            filter = Filter.And(filter, Filter.Where(o => o.Type == 2));
            return base.GetListAsync(filter, projection, sort, limit, skip, hint, readPreference);
        }

        public override Task<List<AppUserRegisterCount>> GetListAsync(Expression<Func<AppUserRegisterCount, bool>> filterExp = null, Expression<Func<AppUserRegisterCount, object>> includeFieldExp = null, Expression<Func<AppUserRegisterCount, object>> sortExp = null, SortType sortType = SortType.Ascending, int limit = 0, int skip = 0, BsonValue hint = null, ReadPreference readPreference = null)
        {
           
            Expression<Func<AppUserRegisterCount, bool>> exp = o => o.Type == 2;
            var inv = Expression.Invoke(exp, filterExp.Parameters.Cast<Expression>());
            filterExp = Expression.Lambda<Func<AppUserRegisterCount, bool>>(Expression.And(exp.Body, inv), exp.Parameters);
            return base.GetListAsync(filterExp, includeFieldExp, sortExp, sortType, limit, skip, hint, readPreference);
        }

    }
}
