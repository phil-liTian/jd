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
    /// 上下架商品
    /// </summary>
    public class ProductOperateService : TiktokAppletService<TiktokAppletBaseModel, ProductOperateRequest>
    {
        #region GetInstance

        private static Lazy<ProductOperateService> _instance = new Lazy<ProductOperateService>(() => new ProductOperateService());
        public static ProductOperateService GetInstance => _instance.Value;
        private ProductOperateService()
        { }
        #endregion
        public override string ActionUrl { get => "goodlife/v1/goods/product/operate/"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "上下架商品"; set => throw new NotImplementedException(); }
    }
}
