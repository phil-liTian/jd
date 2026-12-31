using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Service
{
    /// <summary>
    /// 库存扣减
    /// </summary>
   public class InventoryDeductService : DistributeService<List<InventoryModel>, InventoryRequest>
    {
        #region GetInstance

        private static Lazy<InventoryDeductService> _instance = new Lazy<InventoryDeductService>(() => new InventoryDeductService());
        public static InventoryDeductService GetInstance => _instance.Value;
        private InventoryDeductService()
        { }
        #endregion

        public override string ActionUrl { get => "/inventory/deduct"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "扣减库存"; set => throw new NotImplementedException(); }
    }
}
