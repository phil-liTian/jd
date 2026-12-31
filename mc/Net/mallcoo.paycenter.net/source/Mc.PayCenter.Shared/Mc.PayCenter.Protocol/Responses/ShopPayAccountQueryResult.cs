using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.ShopPayAccount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{

    /// <summary>
    /// 查询商户收款账号结果
    /// </summary>
    public class ShopPayAccountQueryResult
    {
        /// <summary>
        /// 渠道账户明细
        /// </summary>
        public List<ShopPayAccountQueryModel> ShopPayAccountsDetail { get; set; }
    }



    /// <summary>
    /// 查询商户收款账号实体
    /// </summary>

    public class ShopPayAccountQueryModel
    {
        /// <summary>
        /// 商户Id
        /// </summary>
        public  long ShopId { get; set; }
        /// <summary>
        /// 是否可以正常收款
        /// </summary>
        public bool CanUse { get; set; }

        /// <summary>
        /// 渠道账户明细
        /// </summary>
        public List<ChannelPayAccountDetail> ChannelPayAccounts { get; set; }

    }

    /// <summary>
    /// 进件渠道账号详情
    /// </summary>
    public class ChannelPayAccountDetail
    {
        /// <summary>
        /// 进件渠道
        /// </summary>
        public ApplyChannelType ApplyChannel { get; set; }
        /// <summary>
        /// 进件渠道名称
        /// </summary>
        public string ApplyChannelName { get; set; }
        /// <summary>
        /// 支付渠道列表
        /// </summary>
        public List<ChannelShopPayAcccount> PayChannelList { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class ChannelShopPayAcccount
    {
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 渠道名称
        /// </summary>
        public string ChannelName { get; set; }

    }
}
