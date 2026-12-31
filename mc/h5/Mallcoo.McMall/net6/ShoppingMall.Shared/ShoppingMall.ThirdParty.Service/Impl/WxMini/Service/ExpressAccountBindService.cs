using ShoppingMall.ThirdParty.Service.Impl.OP.Service;
using ShoppingMall.ThirdParty.Service.Impl.WxMini.Request;
using ShoppingMall.ThirdParty.Service.Impl.WxMini.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.WxMini.Service
{
    /// <summary>
    /// 绑定/解绑物流账号
    /// </summary>
    public class ExpressAccountBindService:WxMiniService<BaseResponse, ExpressAccountBindRequest>
    {
        #region GetInstance

        private static Lazy<ExpressAccountBindService> _instance = new Lazy<ExpressAccountBindService>(() => new ExpressAccountBindService());
        public static ExpressAccountBindService GetInstance => _instance.Value;

     
        private ExpressAccountBindService()
        { }
        #endregion

        public override string ActionUrl { get => "cgi-bin/express/business/account/bind"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "绑定/解绑物流账号"; set => throw new NotImplementedException(); }

        public override string Method { get => "post"; set => throw new NotImplementedException(); }

    }
}
