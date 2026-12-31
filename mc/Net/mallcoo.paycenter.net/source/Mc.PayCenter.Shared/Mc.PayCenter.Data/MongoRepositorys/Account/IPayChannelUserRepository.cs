using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 渠道用户身份相关
    /// </summary>
    public interface IPayChannelUserRepository : IMongoRepository<PayChannelUser, long>
    {
        /// <summary>
        /// 获取渠道用户信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="payChannel"></param>
        /// <returns></returns>
        Task<PayChannelUser> GetPayChannelUser(long mallId, long userId, int payChannel);

        /// <summary>
        /// 添加渠道用户，注意如果当前包含渠道用户，则不做新增
        /// 如果设置失效，则将当前渠道全部置为失效
        /// </summary>
        /// <param name="channelUser"></param>
        /// <returns></returns>
        Task AddPayChannelUser(PayChannelUser channelUser);

    }
}
