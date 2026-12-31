using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.Entity.MallExtentionConfig;
using Mc.Mall.Enum;
using Mc.Custom.Entity.YDYun;

namespace Mc.Custom.MP.Repository
{
    public class AutoIncrementedRepository : CustomBaseRepository_Mongo<AutoIncremented, string>
    {
        /// <summary>
        /// 获取到自增的值
        /// </summary>
        /// <param name="collection"></param>
        /// <param name="field"></param>
        /// <param name="value">增加值</param>
        /// <param name="def">起始值</param>
        /// <returns></returns>
        public async Task<string> GetSerialNumberWidthMallID(string collection, string field, long mallId, long inc = 1, long def = 10000001)
        {
            var m = await base.FindOneAndUpdateAsync(x => x.CollectionName == collection && x.FieldName == field, u => u.Inc(x => x.IncrementID, inc));
            if (m == null)
            {
                var item = new AutoIncremented();
                item.CollectionName = collection;
                item.FieldName = field;
                item.IncrementID = def;
                await base.InsertAsync(item);

                return string.Format("{0:D4}", mallId) + def;
            }
            return string.Format("{0:D4}", mallId) + m.IncrementID;
        }

        /// <summary>
        /// 获取到自增的值
        /// </summary>
        /// <param name="collection"></param>
        /// <param name="field"></param>
        /// <param name="value">增加值</param>
        /// <param name="def">起始值</param>
        /// <returns></returns>
        public async Task<string> GetSerialNoByMallID(string collection, string field, long inc = 1, long def = 00030)
        {
            var m = await base.FindOneAndUpdateAsync(x => x.CollectionName == collection && x.FieldName == field, u => u.Inc(x => x.IncrementID, inc));
            if (m == null)
            {
                var item = new AutoIncremented();
                item.CollectionName = collection;
                item.FieldName = field;
                item.IncrementID = def;
                await base.InsertAsync(item);

                return def.ToString().PadLeft(5, '0');
            }
            return m.IncrementID.ToString().PadLeft(5, '0');
        }

        public async Task<long> GetIDByMallID(string collection, string field, long inc = 1, long def = 30)
        {
            var m = await base.FindOneAndUpdateAsync(x => x.CollectionName == collection && x.FieldName == field, u => u.Inc(x => x.IncrementID, inc));
            if (m == null)
            {
                var item = new AutoIncremented();
                item.CollectionName = collection;
                item.FieldName = field;
                item.IncrementID = def;
                await base.InsertAsync(item);

                return def;
            }
            return m.IncrementID;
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
    }
}
