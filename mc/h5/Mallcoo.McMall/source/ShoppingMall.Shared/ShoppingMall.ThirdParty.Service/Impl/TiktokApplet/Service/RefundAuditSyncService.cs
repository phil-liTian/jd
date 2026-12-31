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
    /// 同步退款审核结果
    /// </summary>
    public class RefundAuditSyncService : TiktokAppletService<TiktokAppletBaseModel, RefundAuditSyncRequest>
    {
        #region GetInstance

        private static Lazy<RefundAuditSyncService> _instance = new Lazy<RefundAuditSyncService>(() => new RefundAuditSyncService());
        public static RefundAuditSyncService GetInstance => _instance.Value;
        private RefundAuditSyncService()
        { }
        #endregion

        public override string ActionUrl { get => "api/apps/trade/v2/refund/merchant_audit_callback"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "同步退款审核结果"; set => throw new NotImplementedException(); }
    }
}
