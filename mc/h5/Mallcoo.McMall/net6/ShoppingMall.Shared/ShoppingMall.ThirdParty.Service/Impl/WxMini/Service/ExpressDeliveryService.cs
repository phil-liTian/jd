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
    /// 获取支持的快递公司列表
    /// </summary>
    public class ExpressDeliveryService : WxMiniService<ExpressDeliveryModel, object>
    {


        #region GetInstance

        private static Lazy<ExpressDeliveryService> _instance = new Lazy<ExpressDeliveryService>(() => new ExpressDeliveryService());
        public static ExpressDeliveryService GetInstance => _instance.Value;


        private ExpressDeliveryService()
        { }
        #endregion

        public override string ActionUrl { get => "cgi-bin/express/business/delivery/getall"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "获取支持的快递公司列表"; set => throw new NotImplementedException(); }

        public override string Method { get => "get"; set => throw new NotImplementedException(); }
    }
}
