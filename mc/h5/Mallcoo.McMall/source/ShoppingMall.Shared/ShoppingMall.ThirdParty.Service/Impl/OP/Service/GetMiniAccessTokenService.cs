using ShoppingMall.ThirdParty.Service.Impl.OP.Request;
using ShoppingMall.ThirdParty.Service.Impl.OP.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.OP.Service
{
    /// <summary>
    /// 获取微信小程序AccessToken
    /// </summary>
    public class GetMiniAccessTokenService : OPService<string, GetMiniAccessTokenRequest>
    {
        #region GetInstance

        private static Lazy<GetMiniAccessTokenService> _instance = new Lazy<GetMiniAccessTokenService>(() => new GetMiniAccessTokenService());
        public static GetMiniAccessTokenService GetInstance => _instance.Value;


        private GetMiniAccessTokenService()
        { }
        #endregion


        public override string ActionUrl { get => "Wx/WxMini/GetMiniAccessToken"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "获取微信小程序token"; set => throw new NotImplementedException(); }

    }
}
