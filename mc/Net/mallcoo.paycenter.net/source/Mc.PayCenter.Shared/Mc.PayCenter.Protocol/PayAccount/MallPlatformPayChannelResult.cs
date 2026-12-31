using System.Collections.Generic;

namespace Mc.PayCenter.Protocol.PayAccount
{
    /// <summary>
    /// 获取商场平台支付渠道结果
    /// </summary>
    public class MallPlatformPayChannelResult
    {

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 商场平台支付渠道明细
        /// </summary>
        public List<MallPlatformPayChannelModel> PlatformPayChannelList { get; set; }
    }


    /// <summary>
    /// 支付平台支付账号查询实体
    /// </summary>
    public class MallPlatformPayChannelModel
    {

        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 来源
        /// </summary>
        public List<int> DataSource { get; set; }
        /// <summary>
        ///支付平台
        /// </summary>
        public List<int> PayPlatform { get; set; }

        /// <summary>
        /// 支持的应用类型列表
        /// </summary>
        public List<int> PayTargetList { get; set; }

    }
}
