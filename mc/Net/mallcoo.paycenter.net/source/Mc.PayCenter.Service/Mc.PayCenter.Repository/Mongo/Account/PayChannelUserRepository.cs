using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo
{
    /// <summary>
    /// 渠道用户仓储
    /// </summary>
    [DependencyIoc(typeof(IPayChannelUserRepository))]
    public class PayChannelUserRepository : PayCenterBaseRepository<PayChannelUser, long>, IPayChannelUserRepository
    {
        /// <summary>
        /// 添加渠道用户，注意如果当前包含渠道用户，则不做新增
        /// 如果设置失效，则将当前渠道全部置为失效
        /// </summary>
        /// <param name="channelUser"></param>
        /// <returns></returns>
        public async Task AddPayChannelUser(PayChannelUser channelUser)
        {
            //这边逻辑不是很严谨，先这样写
            if (channelUser.ChannelUserState == ChannelUserState.invalid)
            {
                var filter = Filter.Eq(nameof(PayChannelUser.MallId), channelUser.MallId)
                    & Filter.Eq(nameof(PayChannelUser.UserId), channelUser.UserId)
                    & Filter.Eq(nameof(PayChannelUser.PayChannel), channelUser.PayChannel)
                    & Filter.Eq(nameof(PayChannelUser.ChannelUserState), ChannelUserState.Effective);
                var update = Update.Set(nameof(PayChannelUser.ChannelUserState), ChannelUserState.invalid)
                    .Set(nameof(PayChannelUser.UpdateTime), DateTime.Now);
                await this.UpdateManyAsync(filter, update);
            }

            if (channelUser.ChannelUserState == ChannelUserState.Effective)
            {
                //获取是否有有效的数据，如果没有，插入一条新数据
                var user = await this.GetPayChannelUser(channelUser.MallId, channelUser.UserId, channelUser.PayChannel);
                if (user == null)
                {
                    channelUser.UpdateTime = DateTime.Now;
                    await this.InsertAsync(channelUser);
                }
            }

        }

        /// <summary>
        /// 获取渠道用户信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="payChannel"></param>
        /// <returns></returns>
        public Task<PayChannelUser> GetPayChannelUser(long mallId, long userId, int payChannel)
        {
            var filter = Filter.Eq(nameof(PayChannelUser.MallId), mallId)
                & Filter.Eq(nameof(PayChannelUser.UserId), userId)
                & Filter.Eq(nameof(PayChannelUser.PayChannel), payChannel)
                & Filter.Eq(nameof(PayChannelUser.ChannelUserState), ChannelUserState.Effective);
            return this.GetAsync(filter);
        }
    }
}
