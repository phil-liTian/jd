using Mc.Mall.Entity;
using Mc.Mall.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business
{
    public static class AutoIncrementedBusiness
    {
        private static AutoIncrementedRepo autoIncrementedRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AutoIncrementedRepo>();
            }
        }
        /// <summary>
        /// 获取到自增的值
        /// </summary>
        /// <param name="collection"></param>
        /// <param name="field"></param>
        /// <param name="value">增加值</param>
        /// <param name="def">起始值</param>
        /// <returns></returns>
        public static async Task<long> GetIncValue(string collection, string field, long value = 1, long def = 10000001)
        {
            var model = await autoIncrementedRepo.FindOneAndUpdateAsync(t => t.FieldName == field && t.CollectionName == collection, t => t.Inc(s => s.IncrementID, value));
            if (model == null)
            {
                var item = new AutoIncremented() { CollectionName = collection, FieldName = field, IncrementID = def };
                await autoIncrementedRepo.InsertAsync(item);
                return item.IncrementID;
            }
            return model.IncrementID;
        }
    }
}
