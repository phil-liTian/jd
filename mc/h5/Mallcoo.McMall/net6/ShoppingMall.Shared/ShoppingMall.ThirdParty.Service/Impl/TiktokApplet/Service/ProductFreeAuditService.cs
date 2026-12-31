using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Model;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request;
using System;

namespace ShoppingMall.ThirdParty.Service.Impl.Tiktok.Service
{
    /// <summary>
    /// 免审修改商品接口
    /// </summary>
    public class ProductFreeAuditService : TiktokAppletService<TiktokAppletBaseModel, ProductFreeAuditRequest>
    {
        #region GetInstance

        private static Lazy<ProductFreeAuditService> _instance = new Lazy<ProductFreeAuditService>(() => new ProductFreeAuditService());
        public static ProductFreeAuditService GetInstance => _instance.Value;
        private ProductFreeAuditService()
        { }
        #endregion
        public override string ActionUrl { get => "goodlife/v1/goods/product/free_audit/"; set => throw new System.NotImplementedException(); }
        public override string ApiName { get => "免审修改商品接口"; set => throw new System.NotImplementedException(); }
    }
}
