using ShoppingMall.ThirdParty.Service.Impl.AllinPay.Request;
using ShoppingMall.ThirdParty.Service.Impl.AllinPay.Response;
using ShoppingMall.ThirdParty.Service.Impl.EnterpriseWX.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.AllinPay.Service
{
    public class MemberQueryService: AllinPayService<MemberQueryRequest,MemberQueryModel>
    {
        #region GetInstance

        private static Lazy<MemberQueryService> _instance = new Lazy<MemberQueryService>(() => new MemberQueryService());
        public static MemberQueryService GetInstance => _instance.Value;

 
        private MemberQueryService()
        { }
        #endregion

        public override string method { get => "allinpay.shopoint.memberService.memberQuery"; set => throw new NotImplementedException(); }


    }
}
