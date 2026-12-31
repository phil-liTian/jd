using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Service
{
    /// <summary>
    /// 分享官 excel名单校验（员工分享官首次开单奖励）
    /// </summary>
    public class CheckDistributionListService : DistributeService<object, CheckDistributionListRequest>
    {
        #region GetInstance

        private static Lazy<CheckDistributionListService> _instance = new Lazy<CheckDistributionListService>(() => new CheckDistributionListService());
        public static CheckDistributionListService GetInstance => _instance.Value;
        private CheckDistributionListService()
        { }
        #endregion

        public override string ActionUrl { get => "/customer/awardUser"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "分享官excel名单校验"; set => throw new NotImplementedException(); }
    }
}
