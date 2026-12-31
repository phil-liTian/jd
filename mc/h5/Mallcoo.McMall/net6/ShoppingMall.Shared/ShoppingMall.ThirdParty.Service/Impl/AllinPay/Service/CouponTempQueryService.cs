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
    /// 券模板详情查询
    /// </summary>
    public class CouponTempQueryService : AllinPayService<CouponTempQueryRequest, CouponTempQueryModel>
    {
        #region GetInstance

        private static Lazy<CouponTempQueryService> _instance = new Lazy<CouponTempQueryService>(() => new CouponTempQueryService());
        public static CouponTempQueryService GetInstance => _instance.Value;


        private CouponTempQueryService()
        { }
        #endregion

        public override string method { get => "allinpay.shopoint.couponService.couponTemplateQuery"; set => throw new NotImplementedException(); }
    }
}
