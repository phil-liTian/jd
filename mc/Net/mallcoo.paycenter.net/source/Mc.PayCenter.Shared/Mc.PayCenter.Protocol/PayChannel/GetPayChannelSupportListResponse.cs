using System.Collections.Generic;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 获取支持的支付渠道列表返回参数
    /// </summary>
    public class GetPayChannelSupportListResponse
    {
        /// <summary>
        /// 支付渠道列表
        /// </summary>
        public List<SupportPayChannelEntity> PayChannelList { get; set; }
    }

    /// <summary>
    /// 支持的支付渠道信息
    /// </summary>
    public class SupportPayChannelEntity
    {
        /// <summary>
        /// 支付时显示的名称
        /// </summary>
        public string ChannelName { get; set; }
        /// <summary>
        /// 支付图标
        /// </summary>
        public string IconUrl { get; set; }
        /// <summary>
        /// 英文简写
        /// </summary>
        public string EnName { get; set; }

        /// <summary>
        /// 支付渠道值值
        /// </summary>
        public int Channel { get; set; }
    }
}
