using Mc.Settlement.Repository.Base;
using Mc.Settlement.Repository.Model;
using Mc.Settlement.Entity;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Settlement.Repository.Implements
{
    public class AutoIncrementedRepository : BaseRepository<AutoIncremented, long>
    {
        public AutoIncrementedRepository(IRepositoryModel rModel) : base(rModel)
        {
        }
        /// <summary>
        /// 获取到自增的值
        /// </summary>
        /// <param name="collection">表名</param>
        /// <param name="field">字段值</param>
        /// <param name="value">增加值</param>
        /// <param name="def">起始值</param>
        /// <returns></returns>
        public async Task<long> GetIncValueAsync(long mallID, string collection, string field, long value = 1, long def = 10000001)
        {
            var model = await FindOneAndUpdateAsync(t => t.FieldName == field && t.CollectionName == collection && t.MallID == mallID, MongoDB.Driver.Builders<AutoIncremented>.Update.Inc("IncrementID", value));

            if (model == null)
            {
                var item = new AutoIncremented(collection, field, def);
                item.MallID = mallID;
                await InsertAsync(item);
                return item.IncrementID;
            }
            return model.IncrementID;
        }

        /// <summary>
        /// 获取到自增的值
        /// </summary>
        /// <param name="collection">表名</param>
        /// <param name="field">字段值</param>
        /// <param name="value">增加值</param>
        /// <param name="def">起始值</param>
        /// <returns></returns>
        public long GetIncValue(long mallID, string collection, string field, long value = 1, long def = 10000001)
        {
            var model = FindOneAndUpdate(t => t.FieldName == field && t.CollectionName == collection && t.MallID == mallID, MongoDB.Driver.Builders<AutoIncremented>.Update.Inc("IncrementID", value));

            if (model == null)
            {
                var item = new AutoIncremented(collection, field, def);
                item.MallID = mallID;
                Insert(item);
                return item.IncrementID;
            }
            return model.IncrementID;
        }
    }
}
