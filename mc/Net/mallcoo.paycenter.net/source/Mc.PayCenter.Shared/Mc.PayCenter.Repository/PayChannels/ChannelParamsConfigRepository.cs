using Mc.PayCenter.Entity.PayChannels;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.PayChannels
{
    /// <summary>
    /// 渠道参数配置仓储
    /// </summary>
    [DependencyIoc(typeof(ChannelParamsConfigRepository))]
    public class ChannelParamsConfigRepository : BaseRepositoryAsync<ChannelParamsConfig, long>
    {

    }
}
