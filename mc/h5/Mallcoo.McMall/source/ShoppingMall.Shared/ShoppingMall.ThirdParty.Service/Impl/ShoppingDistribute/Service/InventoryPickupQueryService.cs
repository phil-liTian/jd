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
    /// 自用提货 库存查询
    /// </summary>
    public class InventoryPickupQueryService : DistributeService<InventoryPickupQueryModel, InventoryPickupQueryRequest>
    {
        #region GetInstance

        private static Lazy<InventoryPickupQueryService> _instance = new Lazy<InventoryPickupQueryService>(() => new InventoryPickupQueryService());
        public static InventoryPickupQueryService GetInstance => _instance.Value;
        private InventoryPickupQueryService()
        { }
        #endregion

        public override string ActionUrl { get => "/pickup/query"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "自用提货库存查询"; set => throw new NotImplementedException(); }

    }
}
