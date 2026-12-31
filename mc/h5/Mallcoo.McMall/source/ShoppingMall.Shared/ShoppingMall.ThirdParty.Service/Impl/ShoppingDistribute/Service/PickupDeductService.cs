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
    /// 自用提货扣减库存
    /// </summary>
    public class PickupDeductService : DistributeService<List<PickupDeductModel>, PickupDeductRequest>
    {
        #region GetInstance

        private static Lazy<PickupDeductService> _instance = new Lazy<PickupDeductService>(() => new PickupDeductService());
        public static PickupDeductService GetInstance => _instance.Value;
        private PickupDeductService()
        { }
        #endregion

        public override string ActionUrl { get => "/pickup/deduct"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "自用提货扣减库存"; set => throw new NotImplementedException(); }
    }
}
