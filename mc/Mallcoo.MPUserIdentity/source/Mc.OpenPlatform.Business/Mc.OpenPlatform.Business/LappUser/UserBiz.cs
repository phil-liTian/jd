using Mc.OpenPlatform.Entity.LappUser;
using Mc.OpenPlatform.Repository;
using Mc.OpenPlatform.Repository.LappUser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Business.LappUser
{
    /// <summary>
    /// 用户表
    /// </summary>
    public class UserBiz
    {
        /// <summary>
        /// 用户表仓储
        /// </summary>
        private UserRepo entityRep { get { return RepositoryContainer.Resolve<UserRepo>(); } }

        /// <summary>
        /// 通过用户ID查询用户信息
        /// </summary>
        /// <param name="uid">用户ID</param>
        /// <returns></returns>
        public User GetById(long uid)
        {
            return entityRep.GetById(uid);
        }
    }
}
