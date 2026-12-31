using System.Collections.Generic;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 支付平台支付账号查询结果
    /// </summary>
    public class PayPlatformShopPayAccountQueryResult
    {
        /// <summary>
        /// 商户账户明细
        /// </summary>
        public List<PayPlatformShopPayAccountQueryModel> ShopPayAccountsDetail { get; set; }
    }


    /// <summary>
    /// 支付平台支付账号查询实体
    /// </summary>
    public class PayPlatformShopPayAccountQueryModel
    {
        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopId { get; set; }
        /// <summary>
        /// 支付平台支付账号
        /// </summary>
        public List<PlatformShopChannelPayAcccount> PayPlatformPayAccounts { get; set; }

    }


    /// <summary>
    /// 支付平台支付账号
    /// </summary>
    public class PlatformShopChannelPayAcccount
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
