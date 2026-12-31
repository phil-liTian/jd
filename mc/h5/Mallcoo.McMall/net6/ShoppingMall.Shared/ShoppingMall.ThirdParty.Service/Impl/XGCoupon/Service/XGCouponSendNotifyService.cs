using ShoppingMall.ThirdParty.Service.Impl.XGCoupon.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.XGCoupon.Service
{
    /// <summary>
    /// 发券通知接口
    /// </summary>
    public class XGCouponSendNotifyService : XiGuaService<object, CouponSendNotifyRequest>
    {
        #region GetInstance

        private static Lazy<XGCouponSendNotifyService> _instance = new Lazy<XGCouponSendNotifyService>(() => new XGCouponSendNotifyService());
        public static XGCouponSendNotifyService GetInstance => _instance.Value;


        private XGCouponSendNotifyService()
        { }
        #endregion

        public override string method { get => "发券通知"; set => throw new NotImplementedException(); }
        public override string api_url { get => "/rest/api/vc/coupon/issue"; set => throw new NotImplementedException(); }
    }
}
