using ShoppingMall.ThirdParty.Service.Impl.WxMini.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.WxMini.Service
{
    /// <summary>
    /// 获取所有绑定的物流账号
    /// </summary>
    public class ExpressAccountListService : WxMiniService<ExpressAccountListModel, object>
    {

        #region GetInstance

        private static Lazy<ExpressAccountListService> _instance = new Lazy<ExpressAccountListService>(() => new ExpressAccountListService());
        public static ExpressAccountListService GetInstance => _instance.Value;


        private ExpressAccountListService()
        { }
        #endregion

        public override string ActionUrl { get => "cgi-bin/express/business/account/getall"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "获取所有绑定的物流账号"; set => throw new NotImplementedException(); }
        public override string Method { get => "get"; set => throw new NotImplementedException(); }
    }
}
