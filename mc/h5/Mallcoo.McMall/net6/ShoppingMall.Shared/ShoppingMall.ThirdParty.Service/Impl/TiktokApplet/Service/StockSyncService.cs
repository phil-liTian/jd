using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Model;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request;
using System;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Service
{
    /// <summary>
    ///  同步库存
    /// </summary>
    public class StockSyncService : TiktokAppletService<TiktokAppletBaseModel, StockSyncRequest>
    {
        #region GetInstance

        private static Lazy<StockSyncService> _instance = new Lazy<StockSyncService>(() => new StockSyncService());
        public static StockSyncService GetInstance => _instance.Value;
        private StockSyncService()
        { }
        #endregion
        public override string ActionUrl { get => "goodlife/v1/goods/stock/sync/"; set => throw new System.NotImplementedException(); }
        public override string ApiName { get => "同步库存"; set => throw new System.NotImplementedException(); }
    }
}
