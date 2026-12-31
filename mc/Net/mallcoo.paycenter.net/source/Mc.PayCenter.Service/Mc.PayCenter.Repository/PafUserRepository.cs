using System;
using System.Threading.Tasks;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 平安付用户 仓储
    /// </summary>
    [DependencyIoc(typeof(IPafUserRepository))]
    public class PafUserRepository: PayCenterBaseRepository<PafUser,String>,IPafUserRepository
    {
        /// <summary>
        /// 获取平安付用户信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Task<PafUser> GetById(string id)
        {
            var filter = Filter.Eq(nameof(PafUser.ID), id);
            return GetAsync(filter);
        }

        public Task<PafUser> GetByMcOpenid(string openid)
        {
            var filter = Filter.Eq(nameof(PafUser.McOpenId), openid);
            return GetAsync(filter);
        }

        public Task Insert(PafUser user)
        {
            var filter = Filter.Eq(nameof(PafUser.ID), user.ID);
            return UpdateOneAsync(filter, user, true);
        }

        public Task UpdateToken(string id, string token)
        {
            var filter = Filter.Eq(nameof(PafUser.ID), id);
            var update = Update.Set(nameof(PafUser.PafToken), token);
            return UpdateOneAsync(filter, update);
        }
    }
}
