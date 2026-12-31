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
    /// 库存校验
    /// </summary>
    public class InventoryCheckService : DistributeService<List<InventoryModel>, InventoryRequest>
    {
        #region GetInstance

        private static Lazy<InventoryCheckService> _instance = new Lazy<InventoryCheckService>(() => new InventoryCheckService());
        public static InventoryCheckService GetInstance => _instance.Value;
        private InventoryCheckService()
        { }
        #endregion

        public override string ActionUrl { get => "/inventory/check"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "校验库存"; set => throw new NotImplementedException(); }

      


    }
}
