using Mc.OpenPlatform.Entity.LappUser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Repository.LappUser
{
    /// <summary>
    /// 用户表
    /// </summary>
    public class UserRepo : BaseRepository_SP_Mall_Mongo<User, long>
    {
        /// <summary>
        /// 通过用户ID查询用户信息
        /// </summary>
        /// <param name="uid">用户ID</param>
        /// <returns></returns>
        public User GetById(long uid)
        {
            return base.Get(p => p.ID == uid && p.Status == Enum.Status.Normal);
        }
    }
}
