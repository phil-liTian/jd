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
    /// 线下消费订单请求
    /// </summary>
    public class OrderListGetRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 所属平台类型
        /// </summary>
        public string PlatformType { get; set; }
        /// <summary>
        /// 线下支付渠道
        /// </summary>
        public string PayChannel { get; set; }
        /// <summary>
        /// 平台产品类型
        /// </summary>
        public string ProductType { get; set; }
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 渠道商场Id
        /// </summary>
        public string ChannelMallId { get; set; }

        /// <summary>
        /// 渠道用户标识（微信openId以及支付宝userId）
        /// </summary>
        public string ChannelUserId { get; set; }

        /// <summary>
        /// 用户Id
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 渠道商户Id
        /// </summary>
        public string ChannelShopId { get; set; }
        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 商家名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 交易单号
        /// </summary>
        public string TradeNo { get; set; }

        /// <summary>
        /// 处理状态，1：未同步，2：同步成功，3：  同步失败
        /// </summary>
        public string Status { get; set; }
        /// <summary>
        /// 消费开始时间
        /// </summary>
        public string TradeStartTime { get; set; }

        /// <summary>
        /// 消费结束时间
        /// </summary>
        public string TradeEndTime { get; set; }
        /// <summary>
        /// 创建开始时间
        /// </summary>
        public string CreateStartTime { get; set; }

        /// <summary>
        /// 创建结束时间
        /// </summary>
        public string CreateEndTime { get; set; }

        /// <summary>
        /// 线下积分提交类型
        /// </summary>
        public string CommitType { get; set; }

        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 分页大小
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 申请人ID
        /// </summary>
        public long ApplyUserId { get; set; }
        /// <summary>
        /// 请求Key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return MallId.ToString();
        }
    }
}
