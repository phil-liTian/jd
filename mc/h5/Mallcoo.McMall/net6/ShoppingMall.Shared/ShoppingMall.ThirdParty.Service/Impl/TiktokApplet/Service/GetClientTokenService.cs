using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Model;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request;
using ShoppingMall.ThirdParty.Service.Impl.JDPOP.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Service
{
    /// <summary>
    /// 获取应用授权调用凭证
    /// </summary>
    public class GetClientTokenService : TiktokAppletService<GetClientTokenModel, GetClientTokenRequest>
    {

        #region GetInstance

        private static Lazy<GetClientTokenService> _instance = new Lazy<GetClientTokenService>(() => new GetClientTokenService());
        public static GetClientTokenService GetInstance => _instance.Value;
        private GetClientTokenService()
        { }
        #endregion

        public override string ActionUrl { get => "oauth/client_token/"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "获取应用授权调用凭证"; set => throw new NotImplementedException(); }
    }
}
