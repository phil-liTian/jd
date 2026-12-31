using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Model;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request;
using System;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Service
{
    /// <summary>
    /// 抖音商品保存
    /// </summary>
    public class TTProductSaveService : TiktokAppletService<DYProductSaveModel, TTProductSaveRequest>
    {

        #region GetInstance

        private static Lazy<TTProductSaveService> _instance = new Lazy<TTProductSaveService>(() => new TTProductSaveService());
        public static TTProductSaveService GetInstance => _instance.Value;
        private TTProductSaveService()
        { }
        #endregion

        public override string ActionUrl { get => "goodlife/v1/goods/product/save/"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "创建/更新商品接口"; set => throw new NotImplementedException(); }
    }
}
