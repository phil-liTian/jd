using ShoppingMall.ThirdParty.Service.Impl.AllinPay.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.AllinPay.Service
{
    /// <summary>
    /// 会员充值
    /// </summary>
    public class MemberRechargeService : AllinPayService<MemberRechargeRequest,bool>
    {
        #region GetInstance

        private static Lazy<MemberRechargeService> _instance = new Lazy<MemberRechargeService>(() => new MemberRechargeService());
        public static MemberRechargeService GetInstance => _instance.Value;


        private MemberRechargeService()
        { }
        #endregion

        public override string method { get => "allinpay.shopoint.memberService.memberRecharge"; set => throw new NotImplementedException(); }
    }
}
