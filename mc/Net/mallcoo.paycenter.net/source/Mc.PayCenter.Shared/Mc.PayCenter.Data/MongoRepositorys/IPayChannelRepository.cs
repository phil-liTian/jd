using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Entity.PayChannels;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IPayChannelRepository:IMongoRepository<PayChannelInfo,long>
    {
        /// <summary>
        /// 通过组ID及平台获取支付方式
        /// </summary>
        /// <param name="gids"></param>
        /// <param name="plat"></param>
        /// <returns></returns>
        Task<List<PayChannelInfo>> GetByGids(IEnumerable<int> gids, int plat);

        /// <summary>
        /// 通过支付平台获取支付渠道
        /// </summary>
        /// <param name="plat"></param>
        /// <returns></returns>
        Task<List<PayChannelInfo>> GetByPlatform(int plat);

        /// <summary>
        /// 通过渠道枚举查询渠道信息
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        Task<PayChannelInfo> GetByEnum(int value);

        /// <summary>
        /// 通过组ID获取支付方式
        /// </summary>
        /// <param name="gids"></param>
        /// <returns></returns>
        Task<List<PayChannelInfo>> GetByGroupIds(IEnumerable<int> gids);
    }
}
