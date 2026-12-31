using MallCoo.Framework.MongoDB;
using Mc.Gift.BaseRepository;
using Mc.Gift.BaseRepository.Mongo;
using Mc.Gift.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Mc.Gift.ClientApp.Repository
{
    /// <summary>
    /// 流水号管理
    /// </summary>
    public class AutoIncrementedRepo : GiftBaseRepository_Mongo<AutoIncremented, string>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public AutoIncrementedRepo(GiftDataAccess dataAccess, MongoClientOptions options) : base(dataAccess, options)
        {

        }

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
        /// 获取自增
        /// </summary>
        /// <param name="collection"></param>
        /// <param name="field"></param>
        /// <param name="mallId"></param>
        /// <param name="inc"></param>
        /// <param name="def"></param>
        /// <returns></returns>
        public async Task<long> GetAutoIncrementedNo(string collection, string field, long mallId, long inc = 1, long def = 1)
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
        /// 获取自增ID
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public async Task<long> GetIncrementedNo(long mid, string collention = "HXXJQ", string field = "IncrementedNo")
        {
            return await GetAutoIncrementedNo(collention, field, mid);
        }
    }
}
