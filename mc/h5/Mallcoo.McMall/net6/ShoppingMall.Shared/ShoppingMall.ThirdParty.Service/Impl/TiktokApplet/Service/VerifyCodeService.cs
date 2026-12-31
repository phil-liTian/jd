using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Model;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Service
{
    /// <summary>
    /// 验券
    /// </summary>
    public class VerifyCodeService : TiktokAppletService<VerifyCodeModel, VerifyCodeRequest>
    {
        #region GetInstance

        private static Lazy<VerifyCodeService> _instance = new Lazy<VerifyCodeService>(() => new VerifyCodeService());
        public static VerifyCodeService GetInstance => _instance.Value;
        private VerifyCodeService()
        { }
        #endregion

        public override string ActionUrl { get => "api/apps/trade/v2/fulfillment/delivery_verify"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "验券"; set => throw new NotImplementedException(); }
    }
}
