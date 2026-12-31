using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.TechTrans
{
    public class TechTransParkCouponOrderQueryRequest : BaseRequest
    {
        public long MallId { get; set; }
        //public long UID { get; set; }
        /// <summary>
        /// 科传订单号
        /// </summary>
        public string OrderNo { get; set; }
    }
    public class TechTransParkCouponOrderSaveRequest : BaseRequest
    {
        public long MallId { get; set; }
        public string MallName { get; set; }
        public TechTransParkCouponData OrderInfo { get; set; }
    }
    public class TechTransParkCouponData
    {
        public long UID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 科传订单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 科传流水号
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 总抵扣金额
        /// </summary>
        public decimal InsteadMoney { get; set; }
        public List<Coupon> Coupons { get; set; }

        public class Coupon
        {
            public long CouponID { get; set; }
            public string VCode { get; set; }
            /// <summary>
            /// 抵扣金额
            /// </summary>
            public decimal InsteadMoney { get; set; }
        }
    }
}
