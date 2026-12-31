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
    /// 分销查询sku 库存
    /// </summary>
    public class InventoryQueryService : DistributeService<List<InventoryQueryModel>, InventoryQueryRequest>
    {
        #region GetInstance

        private static Lazy<InventoryQueryService> _instance = new Lazy<InventoryQueryService>(() => new InventoryQueryService());
        public static InventoryQueryService GetInstance => _instance.Value;
        private InventoryQueryService()
        { }
        #endregion

        public override string ActionUrl { get => "/inventory/query"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "库存查询"; set => throw new NotImplementedException(); }
    }
}
