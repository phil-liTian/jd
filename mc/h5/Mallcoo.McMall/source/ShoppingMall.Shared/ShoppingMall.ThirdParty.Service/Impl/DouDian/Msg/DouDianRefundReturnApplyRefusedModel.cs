using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.DouDian.Msg
{
    /// <summary>
    /// 拒绝退货申请消息
    /// </summary>
    public class DouDianRefundReturnApplyRefusedModel
    {
        /// <summary>
        /// 售后类型： 0: 退货 1: 售后仅退款 2: 发货前整单退款 3：换货
        /// </summary>
        public int aftersale_type { get; set; }

        /// <summary>
        /// 申请退的运费金额
        /// </summary>
        public long refund_post_amount { get; set; }

        /// <summary>
        /// 拒绝退货申请时间
        /// </summary>
        public long refuse_time { get; set; }

        /// <summary>
        /// 申请退款的卡券的数量
        /// </summary>
        public long refund_voucher_num { get; set; }

        /// <summary>
        /// 子订单ID
        /// </summary>
        public long s_id { get; set; }

        /// <summary>
        /// 售后单ID
        /// </summary>
        public long aftersale_id { get; set; }

        /// <summary>
        /// 售后状态码
        /// </summary>
        public long aftersale_status { get; set; }

        /// <summary>
        /// 申请售后原因码
        /// </summary>
        public long reason_code { get; set; }

        /// <summary>
        /// 父订单ID
        /// </summary>
        public long p_id { get; set; }

        /// <summary>
        /// 店铺ID
        /// </summary>
        public long shop_id { get; set; }

        /// <summary>
        /// 申请退款的金额（含运费）
        /// </summary>
        public long refund_amount { get; set; }

        /// <summary>
        /// 售后单更新时间
        /// </summary>
        public string update_time { get; set; }
    }
}
