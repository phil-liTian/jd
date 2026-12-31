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
    /// 查询运单轨迹
    /// </summary>
    public class ExpressPathGetService : WxMiniService<ExpressPathGetModel, ExpressPathGetRequest>
    {

        #region GetInstance

        private static Lazy<ExpressPathGetService> _instance = new Lazy<ExpressPathGetService>(() => new ExpressPathGetService());
        public static ExpressPathGetService GetInstance => _instance.Value;


        private ExpressPathGetService()
        { }
        #endregion
        public override string ActionUrl { get => "cgi-bin/express/business/path/get"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "查询运单轨迹"; set => throw new NotImplementedException(); }
        public override string Method { get => "post"; set => throw new NotImplementedException(); }
    }
}
