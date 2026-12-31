using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 渠道账户信息查询结果
    /// </summary>
    public class ChannelAccountInfoResult
    {
        /// <summary>
        /// 渠道账户数据
        /// </summary>
        public List<ChannelAccountData> ChannelAccountData { get; set; }
        /// <summary>
        /// 系统时间戳
        /// </summary>
        public long ServiceTimestamp { get; set; }
    }


    /// <summary>
    /// 渠道账户数据
    /// </summary>
    public class ChannelAccountData
    {
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 显示的支付渠道名称
        /// </summary>
        public string ChannelName { get; set; }
        /// <summary>
        /// 支付渠道图标地址
        /// </summary>
        public string IconUrl { get; set; }

        /// <summary>
        /// 对应账号标识
        /// </summary>
        public string MchNo { get; set; }
        /// <summary>
        /// 扩展
        /// </summary>
        public List<string> Extension { get; set; }
    }
}
