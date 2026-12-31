using ShoppingMall.ThirdParty.Service.Impl.AllinPay.Request;
using ShoppingMall.ThirdParty.Service.Impl.AllinPay.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.AllinPay.Service
{
    /// <summary>
    /// 发券
    /// </summary>
    public class CouponSendService : AllinPayService<CouponSendRequest, CouponSendModel>
    {
        #region GetInstance

        private static Lazy<CouponSendService> _instance = new Lazy<CouponSendService>(() => new CouponSendService());
        public static CouponSendService GetInstance => _instance.Value;


        private CouponSendService()
        { }
        #endregion

        public override string method { get => "allinpay.shopoint.couponService.couponSend"; set => throw new NotImplementedException(); }
    }
}
