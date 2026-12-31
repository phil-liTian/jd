using ShoppingMall.Entity;
using ShoppingMall.Repository;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 流水号管理
    /// </summary>
    public class AutoIncrementedRepository
    {
        _AutoIncrementedRepository _repository
        {
            get { return RepositoryContainer.Resolve<_AutoIncrementedRepository>(); }
        }

        /// <summary>
        /// 
        /// </summary>
        //public AutoIncrementedRepository()
        //{
        //    _repository = new _AutoIncrementedRepository();
        //}


        /// <summary>
        /// 获取到自增的值
        /// </summary>
        /// <param name="collection"></param>
        /// <param name="field"></param>
        /// <param name="value">增加值</param>
        /// <param name="def">起始值</param>
        /// <returns></returns>
        public string GetSerialNumberWidthMallID(string collection, string field, long mallId, long inc = 1, long def = 10000001)
        {
            string formatStr = "{0:D4}";
            if (mallId.ToString().Length > 4)
            {
                formatStr = "{0:D5}";
            }
            var m = _repository.FindOneAndUpdate(x => x.CollectionName == collection && x.FieldName == field, u => u.Inc(x => x.IncrementID, inc));
            if (m == null)
            {
                var item = new AutoIncremented();
                item.CollectionName = collection;
                item.FieldName = field;
                item.IncrementID = def;
                _repository.Insert(item);

                return string.Format(formatStr, mallId) + def;
            }
            return string.Format(formatStr, mallId) + m.IncrementID;
        }

        /// <summary>
        /// 获取到自增的值
        /// </summary>
        /// <param name="collection"></param>
        /// <param name="field"></param>
        /// <param name="value">增加值</param>
        /// <param name="def">起始值</param>
        /// <returns></returns>
        public string GetSerialNumberWidthShopID(string collection, string field, long mallId, long shopId,long inc = 1, long def = 10000001)
        {
            string formatStr = "{0:D4}";
            string formatStrShopID = "{0:D6}";
            if (mallId.ToString().Length > 4)
            {
                formatStr = "{0:D5}";
            }
            if (shopId.ToString().Length > 6)
            {
                formatStrShopID = "{0:D7}";
            }
            var m = _repository.FindOneAndUpdate(x => x.CollectionName == collection && x.FieldName == field, u => u.Inc(x => x.IncrementID, inc));
            if (m == null)
            {
                var item = new AutoIncremented();
                item.CollectionName = collection;
                item.FieldName = field;
                item.IncrementID = def;
                _repository.Insert(item);

                return string.Format(formatStr, mallId) + string.Format(formatStrShopID, shopId) + def;
            }
            return string.Format(formatStr, mallId) + string.Format(formatStrShopID, shopId) + m.IncrementID;
        }


        private class _AutoIncrementedRepository : ShoppingMallBaseRepository_Mongo<AutoIncremented, string>
        { }
    }
}
