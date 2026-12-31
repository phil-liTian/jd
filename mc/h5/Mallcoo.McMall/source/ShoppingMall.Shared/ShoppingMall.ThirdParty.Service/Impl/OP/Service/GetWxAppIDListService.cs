using ShoppingMall.ThirdParty.Service.Impl.McMedal.Service;
using ShoppingMall.ThirdParty.Service.Impl.OP.Request;
using ShoppingMall.ThirdParty.Service.Impl.OP.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.OP.Service
{
    public class GetWxAppIDListService:OPService<List<GetWxAppIDListModel>,GetWxAppIDListRequest>
    {
        #region GetInstance

        private static Lazy<GetWxAppIDListService> _instance = new Lazy<GetWxAppIDListService>(() => new GetWxAppIDListService());
        public static GetWxAppIDListService GetInstance => _instance.Value;



        private GetWxAppIDListService()
        { }
        #endregion

        public override string ActionUrl { get => "wx/wxMini/getMiniAppAuthList"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "获取商场微信小程序APPID"; set => throw new NotImplementedException(); }
    }
}
