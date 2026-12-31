using ShoppingMall.ThirdParty.Service.Impl.XGCoupon.Request;
using ShoppingMall.ThirdParty.Service.Impl.XGCoupon.Response;
using System;

namespace ShoppingMall.ThirdParty.Service.Impl.XGCoupon.Service
{
    /// <summary>
    /// 券作废 接口不可用
    /// </summary>
    public class XGCouponCancelService : XiGuaService<CouponCancelModel, CouponCancelRequest>
    {
        #region GetInstance

        private static Lazy<XGCouponCancelService> _instance = new Lazy<XGCouponCancelService>(() => new XGCouponCancelService());
        public static XGCouponCancelService GetInstance => _instance.Value;


        private XGCouponCancelService()
        { }
        #endregion
        public override string method { get => "券作废"; set => throw new NotImplementedException(); }
        public override string api_url { get => "/rest/api/voucher/center/coupon/cancel"; set => throw new NotImplementedException(); }
    }
}
