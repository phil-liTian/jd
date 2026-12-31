using ShoppingMall.ThirdParty.Service.Impl.XGCoupon.Request;
using ShoppingMall.ThirdParty.Service.Impl.XGCoupon.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.XGCoupon.Service
{
    /// <summary>
    /// 退券
    /// </summary>
    public class CouponRefundService : XiGuaService<object, CouponRefundRequest>
    {
        #region GetInstance

        private static Lazy<CouponRefundService> _instance = new Lazy<CouponRefundService>(() => new CouponRefundService());
        public static CouponRefundService GetInstance => _instance.Value;


        private CouponRefundService()
        { }
        #endregion
        public override string method { get => "退券"; set => throw new NotImplementedException(); }
        public override string api_url { get => "/rest/api/vc/voucher/group/coupon/orderRefund"; set => throw new NotImplementedException(); }
    }
}
