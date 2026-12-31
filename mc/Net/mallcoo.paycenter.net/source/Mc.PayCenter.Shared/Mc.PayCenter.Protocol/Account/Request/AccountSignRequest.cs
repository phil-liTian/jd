using Mc.PayCenter.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 开通渠道账户
    /// </summary>
    public class AccountSignRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 签约成功跳转地址
        /// </summary>
        public string ReturnUrl { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 店铺ID
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public int PayChannel { get; set; }

        /// <summary>
        /// 数据来源,目前
        /// </summary>
        public int DataSource { get; set; }

        /// <summary>
        /// 渠道号
        /// </summary>
        public string ChannelName { get; set; }

        /// <summary>
        /// 一般推荐会有两级渠道号，
        /// </summary>
        public string SecondCode { get; set; }
        /// <summary>
        /// appId
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 支付发起者在公众号下openid
        /// </summary>
        public string OpenId { get; set; }

        /// <summary>
        /// 线下支付渠道
        /// </summary>
        public OffLinePayChannel OffLinePayChannel { get; set; }

        /// <summary>
        /// tracing查询字段
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return UserId.ToString();
        }
    }
}
