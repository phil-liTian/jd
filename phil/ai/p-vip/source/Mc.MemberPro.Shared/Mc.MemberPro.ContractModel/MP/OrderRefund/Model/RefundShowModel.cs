using Mc.MemberPro.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.MP.OrderRefund
{
    /// <summary>
    /// 付费会员退款信息展示接口回参
    /// </summary>
    public class RefundShowModel
    {
        /// <summary>
        /// 订单ID（Order.ID）
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单编号（创建订单时按照一定规则生成）
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 订单总价格（用户实际支付的价格）
        /// </summary>
        public double TotalPrice { get; set; }

        /// <summary>
        /// 购买方式
        /// </summary>
        public BuyTheWayType BuyTheWayType { get; set; }

        /// <summary>
        /// 购买方式描述
        /// </summary>
        public string BuyTheWayTypeDesc { get; set; }

        /// <summary>
        /// 生效时间
        /// </summary>
        public DateTime EnableTime { get; set; }

        /// <summary>
        /// 到期时间
        /// </summary>
        public DateTime ExpireTime { get; set; }

        /// <summary>
        /// 购买时的卡级名称
        /// </summary>
        public string CardLevelName { get; set; }

        /// <summary>
        /// 购买的付费会员规格ID
        /// </summary>
        public long SkuID { get; set; }

        #region 用户会员基本信息
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        #endregion

        #region 通用字段
        /// <summary>
        ///记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        #endregion


        /// <summary>
        /// 发放权益集合
        /// </summary>
        public List<SendPrivilegeModel> SendPrivilegeList { get; set; }
    }
}
