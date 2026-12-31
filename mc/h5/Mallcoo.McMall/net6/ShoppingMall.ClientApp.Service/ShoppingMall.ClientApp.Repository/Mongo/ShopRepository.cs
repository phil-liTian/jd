using Mc.Mall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 商户
    /// </summary>
    public class ShopRepository
    {
        private _ShopRepository _repository;

        /// <summary>
        /// 构造函数
        /// </summary>
        public ShopRepository()
        {
            _repository = new _ShopRepository();
        }

        /// <summary>
        /// 商户详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Shop Get(long id)
        {
            return _repository.Get(x => x.ID == id);
        }

        /// <summary>
        /// 商户详情
        /// </summary>
        /// <param name="id"></param>
        /// <param name="fieldPredicate"></param>
        /// <param name="revolt"></param>
        /// <returns></returns>
        public Shop Get(long id, Expression<Func<Shop, dynamic>> fieldPredicate, bool revolt = false)
        {
            return _repository.Get(id, fieldPredicate);
        }

        /// <summary>
        /// 商户详情 
        /// </summary>
        /// <param name="filterPredicate"></param>
        /// <param name="fieldPredicate"></param>
        /// <param name="revolt"></param>
        /// <param name="sortBy"></param>
        /// <returns></returns>
        public Shop Get(Expression<Func<Shop, bool>> filterPredicate, Expression<Func<Shop, dynamic>> fieldPredicate = null, bool revolt = false, Expression<Func<Shop, dynamic>> sortBy = null)
        {
            //return _repository.Get(filterPredicate, fieldPredicate, revolt, sortBy);

            return _repository.Get(filterExp: filterPredicate, includeFieldExp: fieldPredicate, sortExp: sortBy);
        }

        /// <summary>
        /// 根据商户id集合获取对应的商户列表
        /// </summary>
        /// <param name="ids">商户id集合</param>
        /// <returns></returns>
        public List<Shop> GetListByIds(IEnumerable<long> ids) {
            return _repository.GetList(x => ids.Contains(x.ID));
        }

        public class _ShopRepository : MallBaseRepository_Mongo<Shop, long>
        { }
    }
}
