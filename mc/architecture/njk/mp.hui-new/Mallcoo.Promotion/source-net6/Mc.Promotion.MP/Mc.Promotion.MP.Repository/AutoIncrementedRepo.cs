using Mc.Promotion.BaseRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MP.Repository
{
    /// <summary>
    /// 自增管理
    /// </summary>
    public class AutoIncrementedRepo : MallSPBaseRepository_Mongo<Mc.Mall.Entity.AutoIncremented, string>
    {
        // <summary>
        /// 获取到自增的值
        /// </summary>
        /// <param name="collection">表名</param>
        /// <param name="field">字段值</param>
        /// <param name="value">增加值</param>
        /// <param name="def">起始值</param>
        /// <returns></returns>
        public async Task<long> GetIncValue(long mallID, string collection, string field, long value = 1, long def = 10000001)
        {

            var model = await FindOneAndUpdateAsync(t => t.FieldName == field && t.CollectionName == collection && t.MallID == mallID, MongoDB.Driver.Builders<Mc.Mall.Entity.AutoIncremented>.Update.Inc("IncrementID", value));

            long code = 0;
            if (model == null)
            {
                var item = new Mc.Mall.Entity.AutoIncremented(collection, field, def);
                item.MallID = mallID;
                await InsertAsync(item);
                return item.IncrementID;
            }

            #region 若业态最大Code 和AutoIncremented 不一致时, 纠正 AutoIncremented数据
            if (def != model.IncrementID)
            {
                if (def > model.IncrementID)
                {
                    code = def;
                }
                else
                {
                    code = model.IncrementID;
                }

                await FindOneAndUpdateAsync(t => t.FieldName == field && t.CollectionName == collection && t.MallID == mallID, MongoDB.Driver.Builders<Mc.Mall.Entity.AutoIncremented>.Update.Set("IncrementID", code));
            }
            else
            {
                code = model.IncrementID;
            }
            #endregion

            return code;
        }
    }
}
