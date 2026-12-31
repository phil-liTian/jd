using Mall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository
{
    public class UserRepository
    {
        private _UserRepository _repository;

        /// <summary>
        /// 构造函数
        /// </summary>
        public UserRepository()
        {
            _repository = new _UserRepository();
        }

        public List<User> GetByIDs(List<long> userIDs)
        {
            return this._repository.GetList(r => userIDs.Contains(r.ID)).ToList();
        }


        public class _UserRepository : MallBaseRepository_Mongo<Mall.Entity.User, long>
        {

        }
    }
}
