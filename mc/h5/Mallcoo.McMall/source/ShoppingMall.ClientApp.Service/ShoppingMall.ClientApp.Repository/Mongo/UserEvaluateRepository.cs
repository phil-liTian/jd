using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 用户评价
    /// </summary>
    public class UserEvaluateRepository : ShoppingMallBaseRepository_Mongo<UserEvaluate, long>
    {
        #region 获取用户评价
        /// <summary>
        /// 获取用户评价
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public IEnumerable<UserEvaluate> GetListByUID(long uid)
        {
            return GetList(x => x.UserID == uid);
        }
        #endregion

        #region 添加用户评价
        /// <summary>
        /// 添加用户评价
        /// </summary>
        /// <param name="entity"></param>
        public UserEvaluate AddUserEvaluate(UserEvaluate entity)
        {
            Insert(entity);
            if (entity.ID > 0)
            {
                return entity;
            }
            else
            {
                return null;
            }
        }
        #endregion
    }
}
