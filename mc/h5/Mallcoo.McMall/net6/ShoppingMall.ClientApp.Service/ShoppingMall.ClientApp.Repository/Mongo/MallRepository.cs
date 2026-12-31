using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    /// <summary>
    /// 商场
    /// </summary>
    public class MallRepository
    {
        private _MallRepository _repository;

        /// <summary>
        /// 构造函数
        /// </summary>
        public MallRepository() {
            _repository = new _MallRepository();
        }

        /// <summary>
        /// 根据商场Id获取商场实体
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public Mc.Mall.Entity.Mall Get(long mallId) {
            return _repository.Get(x => x.ID == mallId);
        }

        public class _MallRepository : MallBaseRepository_Mongo<Mc.Mall.Entity.Mall, long> { }
    }
}
