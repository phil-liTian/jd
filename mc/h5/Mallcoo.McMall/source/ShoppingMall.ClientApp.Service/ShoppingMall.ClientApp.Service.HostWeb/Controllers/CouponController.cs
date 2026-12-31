using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using ShoppingMall.ClientApp.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    /// <summary>
    /// 提货券
    /// </summary>
    public class CouponController : BaseApiController
    {
        private CouponService conponService;

        public CouponController()
        {
            conponService = new CouponService();
        }

        /// <summary>
        /// 获取提货券
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        [CheckUserToken]
        [System.Web.Http.HttpPost]
        public ResponseModel<CouponResponse> GetCoupon(long oid)
        {
            CouponResponse data = conponService.Get(oid,MallID);
            ResponseModel<CouponResponse> response = new ResponseModel<CouponResponse>(data);

            return response;
        }
    }
}