using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 查询服务商账号
    /// </summary>
    public class PlatformAccountResult
    {
        /// <summary>
        /// 平台服务商账号列表
        /// </summary>
        public List<PlatformAccountEntity> PlatformAccounts { get; set; }
    }

    /// <summary>
    /// 服务商账号信息
    /// </summary>
    public class PlatformAccountEntity
    {
        /// <summary>
        /// 支付渠道
        /// 目前只是包含微信和电商收付通
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 渠道名称，目前支付中心还没有这个业务，未来会修改这个方法，暂时写死
        /// </summary>
        public string ChannelName { get; set; }

        /// <summary>
        /// 商户号
        /// </summary>
        public string MchNo { get; set; }
    }
}
