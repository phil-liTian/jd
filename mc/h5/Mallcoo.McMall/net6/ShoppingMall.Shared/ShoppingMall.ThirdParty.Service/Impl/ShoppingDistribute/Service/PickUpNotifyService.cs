using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Service
{
    public class PickUpNotifyService : DistributeService<object, PickUpNotifyRequest>
    {
        #region GetInstance

        private static Lazy<PickUpNotifyService> _instance = new Lazy<PickUpNotifyService>(() => new PickUpNotifyService());
        public static PickUpNotifyService GetInstance => _instance.Value;
        private PickUpNotifyService()
        { }
        #endregion

        public override string ActionUrl { get => "/customer/order/startCustom"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "拣货通知"; set => throw new NotImplementedException(); }
    }
}
