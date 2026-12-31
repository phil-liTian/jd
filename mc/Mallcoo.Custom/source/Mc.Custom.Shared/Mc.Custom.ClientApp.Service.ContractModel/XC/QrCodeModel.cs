using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;

namespace Mc.Custom.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 查询消费信息
    /// </summary>
    public class QueryTradeRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 小票交易编号
        /// </summary>
        public string TradeNo { get; set; }

        /// <summary>
        /// 小票类型 gg：购阿购 hd：海鼎
        /// </summary>
        public string BillType { get; set; }

        /// <summary>
        /// 搜索关键字
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return string.Format("MallID:{0},TradeNo:{1},BillType:{2}", MallID, TradeNo, BillType);
        }
    }


    public class QueryTradeResponse : ResponseModel<QueryTradeModel>
    {
        /// <summary>
        /// 异常追踪代码
        /// </summary>
        [System.Runtime.Serialization.DataMember(Name = "ExceptTraceCode")]
        public string ExceptTraceCode { get; set; }
    }

    public class QueryTradeModel
    {
        /// <summary>
        /// record ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        /// 商户
        /// </summary>
        public string ShopCode { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime TradeTime { get; set; }

        /// <summary>
        /// 小票流水号
        /// </summary>
        public string TicketNumber { get; set; }

        /// <summary>
        /// 积分数
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 状态 0：积分中 1：积分成功 -1：积分失败
        /// </summary>
        public int Status { get; set; }
    }

    public class TradeBonusListRequest : RequestModel
    {
        public long MallID { get; set; }

        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// 每页数量
        /// </summary>
        public int PageSize { get; set; } = 10;
    }

    public class TradeBonusListResponse : ResponseModel<List<QueryTradeModel>>
    {

    }

    public class TradeBonusRequest : RequestModel
    {
        /// <summary>
        /// 记录ID
        /// </summary>
        public long RID { get; set; }

        public long MallID { get; set; }
    }

    public class TradeBonusResponse : ResponseModel<QueryTradeModel>
    {
    }
}
