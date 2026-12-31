
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using MongoDB.Driver.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class AutoIncrementedRepo : ClientUserBaseRepository_Mongo<AutoIncremented, string>
    {
        /// <summary>
        /// 获取到自增的值
        /// </summary>
        /// <param name="collection">表名</param>
        /// <param name="field">字段值</param>
        /// <param name="value">增加值</param>
        /// <param name="def">起始值</param>
        /// <returns></returns>
        public async Task<long> GetIncValueGroup(long projecttype, string collection, string field, long value = 1, long def = 10000001)
        {
            var model = await FindOneAndUpdateAsync(t => t.FieldName == field && t.CollectionName == collection && t.ProjectType == projecttype, MongoDB.Driver.Builders<AutoIncremented>.Update.Inc("IncrementID", value));

            if (model == null)
            {
                var item = new AutoIncremented(collection, field, def);
                item.ProjectType = projecttype;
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
        public async Task<long> GetIncValue(long mallID, string collection, string field, long value = 1, long def = 10000001)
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
        public async Task<long> GetIncValue(long mallID, long shopID, string collection, string field, long value = 1, long def = 10000001)
        {
            var model = await FindOneAndUpdateAsync(t => t.FieldName == field && t.CollectionName == collection && t.MallID == mallID && t.ShopID == shopID, MongoDB.Driver.Builders<AutoIncremented>.Update.Inc("IncrementID", value));

            if (model == null)
            {
                var item = new AutoIncremented(collection, field, def);
                item.MallID = mallID;
                await InsertAsync(item);
                return item.IncrementID;
            }
            return model.IncrementID;
        }

    }
}
