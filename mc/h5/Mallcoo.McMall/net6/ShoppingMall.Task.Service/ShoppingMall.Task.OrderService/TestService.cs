using ShoppingMall.ThirdParty.Service.Impl.AllinPay.Request;
using ShoppingMall.ThirdParty.Service.Impl.AllinPay.Service;
using ShoppingMall.ThirdParty.Service.Impl.XGCoupon.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    /// <summary>
    /// 测试
    /// </summary>
    public class TestService
    {
        #region GetInstance

        private static Lazy<TestService> _instance = new Lazy<TestService>(() => new TestService());
        public static TestService GetInstance => _instance.Value;


        private TestService()
        { }
        #endregion

        public async Task<object> AllinPayTest() {

            MemberQueryRequest request = new MemberQueryRequest();
            request.idType = "1";
            request.memberId = "18221874232";
            //var res = await MemberQueryService.GetInstance.Execute(request,0,request.memberId);
            await XGCouponCancelService.GetInstance.Execute(new ThirdParty.Service.Impl.XGCoupon.Request.CouponCancelRequest { 
            code="12323",
            postRefId="1232"
            },new Entity.XiGuaCouponConfig(), "");
            return "";
        }

    }
}
