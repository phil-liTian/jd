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
    /// 会员注册
    /// </summary>
    public class MemberRegisterService : AllinPayService<MemberRegisterRequest, MemberRegisterModel>
    {
        #region GetInstance

        private static Lazy<MemberRegisterService> _instance = new Lazy<MemberRegisterService>(() => new MemberRegisterService());
        public static MemberRegisterService GetInstance => _instance.Value;


        private MemberRegisterService()
        { }
        #endregion

        public override string method { get => "allinpay.shopoint.memberService.memberRegister"; set => throw new NotImplementedException(); }

    }
}
