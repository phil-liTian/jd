using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository
{
    /// <summary>
    /// 兑换记录仓储
    /// </summary>
    public class ExchangeRecordRepo : CustomBaseRepository_Mongo<ExchangeRecord, string>
    {
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> Add(ExchangeRecord entity)
        {
            await base.InsertAsync(entity);
            return !string.IsNullOrEmpty(entity.ID);
        }
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<List<ExchangeRecord>> GetList(long mallID, long uid, string id = "", int limit = 10)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.UID == uid);
            if (!string.IsNullOrEmpty(id))
            {
                filter = Filter.And(filter, Filter.Lt("_id", new MongoDB.Bson.ObjectId(id)));
            }
            var sort = Sort.Descending(x => x.ID);
            var list = await base.GetListAsync(filter, null, sort, limit);
            return list;
        }
    }
}
