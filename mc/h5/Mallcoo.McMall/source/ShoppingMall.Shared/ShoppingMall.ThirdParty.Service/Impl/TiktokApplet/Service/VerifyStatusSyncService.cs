using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Model;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request;
using System;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Service
{
    /// <summary>
    /// 推送核销状态
    /// </summary>
    public class VerifyStatusSyncService : TiktokAppletService<VerifyStatusSyncModel, VerifyStatusSyncRequest>
    {

        #region GetInstance

        private static Lazy<VerifyStatusSyncService> _instance = new Lazy<VerifyStatusSyncService>(() => new VerifyStatusSyncService());
        public static VerifyStatusSyncService GetInstance => _instance.Value;
        private VerifyStatusSyncService()
        { }
        #endregion

        public override string ActionUrl { get => "api/apps/trade/v2/fulfillment/push_delivery"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "推送核销状态"; set => throw new NotImplementedException(); }
    }
}
