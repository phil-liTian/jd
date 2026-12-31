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
    /// 查询平台 抽佣比例
    /// </summary>
    public class GetPlatformConfigService : DistributeService<GetPlatformConfigModel, GetPlatformConfigRequest>
    {
        #region GetInstance

        private static Lazy<GetPlatformConfigService> _instance = new Lazy<GetPlatformConfigService>(() => new GetPlatformConfigService());
        public static GetPlatformConfigService GetInstance => _instance.Value;
        private GetPlatformConfigService()
        { }
        #endregion

        public override string ActionUrl { get => "/platform/config"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "查询平台抽佣比例"; set => throw new NotImplementedException(); }
    }
}
