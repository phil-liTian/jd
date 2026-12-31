using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.DouDian.Msg
{
    /// <summary>
    /// 买家发起售后申请消息
    /// </summary>
    public class DouDianRefundRefundCreatedModel
    {
        /// <summary>
        /// 申请退款的金额（含运费）
        /// </summary>
        public long refund_amount { get; set; }

        /// <summary>
        /// 申请退款的卡券的数量
        /// </summary>
        public long refund_voucher_num { get; set; }

        /// <summary>
        /// 店铺ID
        /// </summary>
        public long shop_id { get; set; }

        /// <summary>
        /// 售后单ID
        /// </summary>
        public long aftersale_id { get; set; }

        /// <summary>
        /// 售后状态，枚举值如下
        /// </summary>
        public int aftersale_status { get; set; }

        /// <summary>
        /// 售后类型： 0: 退货 1: 售后仅退款 2: 发货前退款 3：换货
        /// </summary>
        public int aftersale_type { get; set; }

        /// <summary>
        /// 售后申请时间
        /// </summary>
        public long apply_time { get; set; }

        /// <summary>
        /// 子订单ID
        /// </summary>
        public long s_id { get; set; }

        /// <summary>
        /// 父订单ID
        /// </summary>
        public long p_id { get; set; }

        /// <summary>
        /// 申请退的运费金额
        /// </summary>
        public long refund_post_amount { get; set; }

        /// <summary>
        /// 申请售后原因码，枚举值如下
        /// </summary>
        public int reason_code { get; set; }

        /// <summary>
        /// 售后单更新时间
        /// </summary>
        public string update_time { get; set; }

        /// <summary>
        /// 用户退货物流偏好
        /// </summary>
        public ReturnBookInfoEntity return_book_info { get; set; }
    }

    /// <summary>
    /// 用户退货物流偏好
    /// </summary>
    public class ReturnBookInfoEntity
    {
        /// <summary>
        /// 寄回类型, 1-自行寄回，2-上门取件，4-到店退货， 5-商家自有运力上门取货， 3-快递柜，8-驿站，10-商家上门取货 【商家取货的统称：自有运力、平台运力、线下自取】
        /// </summary>
        public int send_type { get; set; }

        /// <summary>
        /// 上门取件预约开始时间段
        /// </summary>
        public string time_begin { get; set; }

        /// <summary>
        /// 上门取件预约结束时间段
        /// </summary>
        public string time_end { get; set; }

        /// <summary>
        /// 地址, 已加密需解密使用
        /// </summary>
        public string encrypt_addr { get; set; }
    }
}
