using ShoppingMall.ThirdParty.Service.Impl.Fulu.Request;
using ShoppingMall.ThirdParty.Service.Impl.Fulu.Response;
using System;
using System.Collections.Generic;

namespace ShoppingMall.ThirdParty.Service.Impl.Fulu.Service
{
    /// <summary>
    /// 获取商品列表
    /// </summary>
    public class FuluGetProductListService: FuluBaseService<List<FuluGetProductListModel>, FuluGetProductListRequest>
    {
        #region GetInstance

        private static Lazy<FuluGetProductListService> _instance = new Lazy<FuluGetProductListService>(() => new FuluGetProductListService());
        public static FuluGetProductListService GetInstance => _instance.Value;
        private FuluGetProductListService()
        { }
        #endregion

        public override string ActionUrl { get => "/product/list"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "获取商品列表"; set => throw new NotImplementedException(); }
    }
}
