using Mall.Entity;
using Mallcoo.Lib.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 用户
    /// </summary>
    public class UserRepository : MallBaseRepository_Mongo<User, long>
    {
        /// <summary>
        /// 获取用户信息
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public User GetByUID(long uid)
        {
            return Get(x => x.ID == uid);
        }

        /// <summary>
        /// 根据用户uid集合获取对应的用户信息集合
        /// </summary>
        /// <param name="uids"></param>
        /// <returns></returns>
        public List<User> GetListByUids(IEnumerable<long> uids) {
            return base.GetList(x => uids.Contains(x.ID) && x.Status == Status.Normal);
        }
    }
}
