using Mc.CatCoupon.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.Entity
{
    /// <summary>
    /// 猫管家发券结果
    /// </summary>
    public class CatCouponSendResult
    {
        public List<CatCouponSendItem> CatcouponSendItemList { get; set; }

        /// <summary>
        /// 是否长效二维码
        /// </summary>
        public bool IsLongQRCode { get; set; }

        /// <summary>
        /// 使用指定用户发券
        /// </summary>
        public bool SendWithUser { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        public DateTime OperatTime { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string OperatName { get; set; }

        /// <summary>
        /// 操作人ID
        /// </summary>
        public long Operator { get; set; }

        /// <summary>
        /// 发放备注
        /// </summary>
        public string SendRemark { get; set; }

        /// <summary>
        /// 发放时间
        /// </summary>
        public DateTime SendTime { get; set; }

        // <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

    }


    public class CatCouponSendItem
    {
        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 卡券规则ID
        /// </summary>
        public long CardVoucherRuleID { get; set; }

        /// <summary>
        /// 猫管家后台创建发券规则ID
        /// </summary>
        public long CatSendID { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public long PutID { get; set; }

        /// <summary>
        /// 卡券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 发券结果
        /// </summary>
        public string SendResult { get; set; }

        /// <summary>
        /// 调用接口Code
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 调用接口Mes
        /// </summary>
        public string Msg { get; set; }


        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }
    }

}
