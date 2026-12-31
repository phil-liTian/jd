using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.YDYun
{
    public class TuanOrderListRequest : RequestModel
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }
        public long UID { get; set; }

        //
        // 摘要:
        //     分类ID
        public List<long> categoryIDs { get; set; }
        //
        // 摘要:
        //     查询数量
        public int count { get; set; }
        //
        // 摘要:
        //     最后一次返回的ID
        public string previousID { get; set; }
    }

    /// <summary>
    /// 查询 - Response
    /// </summary>
    public class TuanOrderListModelResponse : ResponseModel<TuanOrderListModel>
    {

    }

    /// <summary>
    /// EShopGoodsListModel
    /// </summary>
    public class TuanOrderListModel
    {
        public List<TuanOrderModel> TuanOrderList { get; set; }

        public int Count { get; set; }
    }

    /// <summary>
    /// EShopGoodsModel
    /// </summary>
    public class TuanOrderModel
    {
        //
        // 摘要:
        //     买家留言
        public string BuyerMsg { get; set; }
        //
        // 摘要:
        //     买家留言标题
        public string BuyerMsgTitle { get; set; }
        //
        // 摘要:
        //     现金支付状态
        public int CashPayStatus { get; set; }
        //
        // 摘要:
        //     购买数量
        public int Count { get; set; }
        //
        // 摘要:
        //     创建时间戳
        public long CreateTimestamp { get; set; }
        //
        // 摘要:
        //     过期时间戳
        public long ExpireTimestamp { get; set; }
        //
        // 摘要:
        //     订单号（支付单号）
        public string Id { get; set; }
        //
        // 摘要:
        //     市场价
        public decimal MarketPrice { get; set; }
        //
        // 摘要:
        //     订单状态
        public int OrderStatus { get; set; }
        //
        // 摘要:
        //     支付现金
        public decimal PayCash { get; set; }
        //
        // 摘要:
        //     支付单已创建
        public bool PayOrderCreated { get; set; }
        //
        // 摘要:
        //     总价
        public decimal TotalPrice { get; set; }
        //
        // 摘要:
        //     团购大图
        public string TuanBigImage { get; set; }
        //
        // 摘要:
        //     团购限购数量
        public int TuanBuyLimit { get; set; }
        //
        // 摘要:
        //     团购ID
        public long TuanId { get; set; }
        //
        // 摘要:
        //     团购名称
        public string TuanName { get; set; }
        //
        // 摘要:
        //     团购价
        public decimal TuanPrice { get; set; }
        //
        // 摘要:
        //     团购小图
        public string TuanSmallImage { get; set; }
        //
        // 摘要:
        //     团购类型
        public int TuanType { get; set; }
        //
        // 摘要:
        //     团购版本
        public int TuanVersion { get; set; }

    }
}
