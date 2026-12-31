using System.Collections.Generic;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 平台商场支付账号结果
    /// </summary>
    public class PlatformMallPayAccountResult
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 渠道账户明细
        /// </summary>
        public List<PlatformMallPayAccountModel> MallPayAccounts { get; set; }
    }




    /// <summary>
    /// 查询平台收款账号实体
    /// </summary>

    public class PlatformMallPayAccountModel
    {
        /// <summary>
        /// 商户Id
        /// </summary>
        public long MchId { get; set; }
        /// <summary>
        /// 渠道商户号
        /// </summary>
        public string ChannelMchNo { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 进件渠道  1：微信电商收付通， 6：微信商圈收付通
        /// </summary>
        public int ApplyChannel { get; set; }
    }
}
