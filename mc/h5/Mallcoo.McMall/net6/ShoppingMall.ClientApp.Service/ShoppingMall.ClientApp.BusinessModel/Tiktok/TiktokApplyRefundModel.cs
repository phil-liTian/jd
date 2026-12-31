using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel.Tiktok
{
    /// <summary>
    /// 抖音小程序tt.applyRefund所需参数，仅必须参数
    /// </summary>
    public class TiktokApplyRefundModel
    {
        public TiktokApplyRefundModel()
        {
            itemOrderList = new List<ItemOrderList>();
            callbackData = new CpExtra();
            refundInfo=new RefundInfo();
        }


        /// <summary>
        /// 外部商户订单号
        /// </summary>
        public string outOrderNo { get; set; }
        /// <summary>
        /// 退款信息
        /// </summary>
        public RefundInfo refundInfo { get; set; }
        //public List<RefundGoods> goodsList { get; set; }

        /// <summary>
        /// 退款 item 单信息
        /// </summary>
        public List<ItemOrderList> itemOrderList { get; set; }
        /// <summary>
        /// 退款透传至服务端的信息
        /// </summary>
        public CpExtra callbackData { get; set; }
    }

    /// <summary>
    /// 透传字段
    /// </summary>
    public class CpExtra
    {

        /// <summary>
        /// 猫酷退单单号
        /// </summary>
        public string refund_no { get; set; }

    }

    public class RefundInfo
    {
        /// <summary>
        /// 退款理由
        /// </summary>
        public List<string> reason { get; set; }

        /// <summary>
        /// 退款备注（退款备注字数不能超过200个）
        /// </summary>
        public string note { get; set; }
    }

    /// <summary>
    /// 退款商品信息
    /// </summary>
    public class RefundGoods {
        /// <summary>
        /// 商品 ID
        /// </summary>
        public string goodsId { get; set; }
        /// <summary>
        /// 商品类型
        /// 1：商品库商品
        /// 2：非商品库商品
        /// </summary>
        public int goodsType { get; set; }
        /// <summary>
        /// 退款数量
        /// </summary>
        public int quantity { get; set; }
    }

    /// <summary>
    /// 退单明细
    /// </summary>
    public class ItemOrderList {

        /// <summary>
        /// 退款的商品单号
        /// </summary>
        public string itemOrderId { get; set; }

        /// <summary>
        /// 该子单需要退款的金额，单位分，不能大于该子单实付金额，未填入该字段，则默认为对应子单最大退款金额
        /// </summary>
        public long refundAmount { get; set; }
    }
}
