using ShoppingMall.ThirdParty.Service.Impl.EnterpriseWX.Request;
using ShoppingMall.ThirdParty.Service.Impl.EnterpriseWX.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.EnterpriseWX.Service
{
    /// <summary>
    /// 获取商场企微授权信息
    /// </summary>
    public class GetMallAuthorizeService : EnterpriseWXService<GetMallAuthorizeModel, EnterpriceWXBaseRequest>
    {
        #region GetInstance

        private static Lazy<GetMallAuthorizeService> _instance = new Lazy<GetMallAuthorizeService>(() => new GetMallAuthorizeService());
        public static GetMallAuthorizeService GetInstance => _instance.Value;
        private GetMallAuthorizeService()
        { }
        #endregion

        public override string ActionUrl { get => "/businessConfig/getMallAuthorize"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "获取商场企微授权信息"; set => throw new NotImplementedException(); }
    }
}
