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
    /// 获取分账比例
    /// </summary>
    public class DistributeRateService : DistributeService<DistributeRateModel, DistributeRateRequest>
    {
        #region GetInstance

        private static Lazy<DistributeRateService> _instance = new Lazy<DistributeRateService>(() => new DistributeRateService());
        public static DistributeRateService GetInstance => _instance.Value;
        private DistributeRateService()
        { }
        #endregion

        public override string ActionUrl { get => "/profit/sharing/ratio"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "获取分账比例"; set => throw new NotImplementedException(); }
    }
}
