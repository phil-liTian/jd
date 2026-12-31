using ShoppingMall.ThirdParty.Service.Impl.Fulu.Request;
using ShoppingMall.ThirdParty.Service.Impl.Fulu.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Fulu.Service
{
    /// <summary>
    /// 获取商品充值模板
    /// </summary>
    public class FuluProductTemplateService : FuluBaseService<FuluProductTemplateModel, FuluProductTemplateRequest>
    {
        #region GetInstance

        private static Lazy<FuluProductTemplateService> _instance = new Lazy<FuluProductTemplateService>(() => new FuluProductTemplateService());
        public static FuluProductTemplateService GetInstance => _instance.Value;
        private FuluProductTemplateService()
        { }
        #endregion

        public override string ActionUrl { get => "/product/tpl"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "获取商品充值模板"; set => throw new NotImplementedException(); }
    }
}
