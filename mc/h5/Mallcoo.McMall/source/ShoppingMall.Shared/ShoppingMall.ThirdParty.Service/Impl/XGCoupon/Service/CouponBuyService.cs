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
    /// 购买
    /// </summary>
    public class CouponBuyService : XiGuaService<object, CouponBuyRequest>
    {
        #region GetInstance

        private static Lazy<CouponBuyService> _instance = new Lazy<CouponBuyService>(() => new CouponBuyService());
        public static CouponBuyService GetInstance => _instance.Value;


        private CouponBuyService()
        { }
        #endregion
        public override string method { get => "团券"; set => throw new NotImplementedException(); }
        public override string api_url { get => "/rest/api/vc/voucher/group/coupon/orderSync"; set => throw new NotImplementedException(); }
    }
}
