using System.Collections.Generic;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 获取分账支付账号返回参数
    /// </summary>
    public class GetSharePayAccountResponse
    {
        /// <summary>
        /// 渠道账户明细
        /// </summary>
        public List<SharePayAccountModel> SharePayAccounts { get; set; }
    }
    /// <summary>
    /// 分账支付账号实体
    /// </summary>
    public class SharePayAccountModel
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
        /// 商户Id
        /// </summary>
        public long ShopId { get; set; }
        /// <summary>
        ///名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 账号类型  1：商户 | 2：商场 | 3：猫酷平台 | 4：个人
        /// </summary>
        public int AccountType { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
    }
}
