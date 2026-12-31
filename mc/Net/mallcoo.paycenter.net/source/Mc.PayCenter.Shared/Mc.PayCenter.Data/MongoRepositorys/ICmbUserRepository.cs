using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 招行一网通签约用户
    /// </summary>
    public interface ICmbUserRepository : IMongoRepository<CmbUser, long>
    {
        /// <summary>
        /// 添加新用户
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        Task AddOne(CmbUser user);


        /// <summary>
        /// 查询用户信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<CmbUser> GetUser(long mallID, long userId);
        /// <summary>
        /// 更改免密状态
        /// </summary>
        /// <param name="user"></param>
        /// <param name="IsAllow"></param>
        /// <returns></returns>
        Task ChangeNoSecStatus(long mallID, long userId, bool IsAllow);
    }
}
