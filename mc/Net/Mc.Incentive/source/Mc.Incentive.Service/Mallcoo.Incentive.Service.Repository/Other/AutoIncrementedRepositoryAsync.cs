using System.Threading.Tasks;
using Mc.Incentive.Entity.Other;
using Mc.Incentive.Repository.Mongo;

namespace Mc.Incentive.Service.Repository.Other
{
    /// <summary>
    /// 流水号管理-异步仓储
    /// </summary>
    public class AutoIncrementedRepositoryAsync
    {
        private _AutoIncrementedRepositoryAsync _repository;

        public AutoIncrementedRepositoryAsync()
        {
            _repository = new _AutoIncrementedRepositoryAsync();
        }

        /// <summary>
        /// 获取到自增的值
        /// </summary>
        /// <param name="collection"></param>
        /// <param name="field"></param>
        /// <param name="value">增加值</param>
        /// <param name="def">起始值</param>
        /// <returns></returns>
        public async Task<string> GetSerialNumberWidthMallID(string collection, string field, long mallId, long inc = 1, long def = 100001)
        {
            string formatStr = "{0:D5}";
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
    }

    public class _AutoIncrementedRepositoryAsync : Ext_IncentiveBaseRepositoryAsync_Mongo<AutoIncremented, string>
    {
    }
}