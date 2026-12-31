using Mc.Discount.BaseRepository.Mongo;
using Mc.Park.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.DiscountCore.Repository
{
    public class AutoIncrementedRepo
    {
        /// <summary>
        /// 流水号管理
        /// </summary>
        _AutoIncrementedRepo _repository;

        /// <summary>
        /// 
        /// </summary>
        public AutoIncrementedRepo()
        {
            _repository = new _AutoIncrementedRepo();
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
            string formatStr = "{0:D4}";
            if (mallId.ToString().Length > 4)
            {
                formatStr = "{0:D5}";
            }

            var m = await _repository.FindOneAndUpdateAsync(x => x.CollectionName == collection && x.FieldName == field, u => u.Inc(x => x.IncrementID, inc));
            if (m == null)
            {
                var item = new AutoIncremented();
                item.CollectionName = collection;
                item.FieldName = field;
                item.IncrementID = def;
                await _repository.InsertAsync(item);

                return string.Format(formatStr, mallId) + def;
            }
            return string.Format(formatStr, mallId) + m.IncrementID;
        }


        private class _AutoIncrementedRepo : DiscountBaseRepository_Mongo<AutoIncremented, string>
        { }
    }
}
