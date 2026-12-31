using Mc.PayCenter.Entity.PayChannels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys.PayChannels
{
    public interface IChannelParamsConfigRepository
    {
        /// <summary>
        /// 获取支付渠道参数配置
        /// </summary>
        /// <param name="channelId"></param>
        /// <returns></returns>
        Task<ChannelParamsConfig> GetChannelParamsConfig(int channelId);

        /// <summary>
        /// 获取支付渠道的配置数据
        /// </summary>
        /// <returns></returns>
        Task<List<ChannelParamsConfig>> GetChannelParamsConfigList(List<int> channelEnumList);
    }
}
