using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 招行签约用户仓储
    /// </summary>
    [DependencyIoc(typeof(ICmbUserRepository))]
    public class CmbUserRepository : PayCenterBaseRepository<CmbUser, long>, ICmbUserRepository
    {
        /// <summary>
        /// 添加新用户
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public Task AddOne(CmbUser user)
        {
            user.UpdateTime = DateTime.Now;
            return this.InsertAsync(user);
        }

        /// <summary>
        /// 查询用户信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public Task<CmbUser> GetUser(long mallID, long userId)
        {
            var filter = Filter.Eq(nameof(CmbUser.MallId), mallID)
                & Filter.Eq(nameof(CmbUser.UserId), userId);
            return this.GetAsync(filter);
        }

        /// <summary>
        /// 支付协议免密支付功能状态修改
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userId"></param>
        /// <param name="IsAllow"></param>
        /// <returns></returns>
        public Task ChangeNoSecStatus(long mallID, long userId, bool IsAllow)
        {
            var filter = Filter.Eq(nameof(CmbUser.MallId), mallID)
                & Filter.Eq(nameof(CmbUser.UserId), userId);
            var update = Update.Set(nameof(CmbUser.IsAllowNoSec), IsAllow);
            return this.FindOneAndUpdateAsync(filter,update);
        }
    }
}
