using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Service
{
    /// <summary>
    /// 退还库存
    /// </summary>
    public class InventoryRecoveryService : DistributeService<object, InventoryRecoveryRequest>
    {
        #region GetInstance

        private static Lazy<InventoryRecoveryService> _instance = new Lazy<InventoryRecoveryService>(() => new InventoryRecoveryService());
        public static InventoryRecoveryService GetInstance => _instance.Value;
        private InventoryRecoveryService()
        { }
        #endregion

        public override string ActionUrl { get => "/inventory/recovery"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "退还库存"; set => throw new NotImplementedException(); }
    }
}
