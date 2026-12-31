using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RefreshData.DataMigration.Model
{
    /// <summary>
    /// 订单Excel
    /// </summary>
    public class OrderModel
    {
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 卡级名称
        /// </summary>
        public string CardLevelName { get; set; }

        /// <summary>
        /// 订单类型
        /// </summary>
        public string OrderType { get; set; }

        /// <summary>
        /// 规格ID
        /// </summary>
        public long SkuID { get; set; }

        ///// <summary>
        ///// 时长
        ///// </summary>
        //public string 时长 { get; set; }


        ///价格（市场价）
        public double MarketPrice { get; set; }

        ///// <summary>
        ///// 购买方式
        ///// </summary>
        //public string BuyTheWayType { get; set; }

        /// <summary>
        /// 实际支付
        /// </summary>
        public double TotalPrice { get; set; }

        /// <summary>
        /// 身份证号
        /// </summary>
        public string IDNumber { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        public string RealName { get; set; }

        /// <summary>
        /// 生效时间
        /// </summary>
        public DateTime EnableTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime ExpireTime { get; set; }

        /// <summary>
        /// 购买时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        ///// <summary>
        ///// 订单状态
        ///// </summary>
        //public string OrderStatus { get; set; }
    }
}
