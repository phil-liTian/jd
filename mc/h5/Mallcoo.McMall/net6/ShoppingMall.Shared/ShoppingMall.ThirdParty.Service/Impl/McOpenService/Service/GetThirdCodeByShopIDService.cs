using ShoppingMall.ThirdParty.Service.Impl.McMedal.Service;
using ShoppingMall.ThirdParty.Service.Impl.McOpenService.Request;
using ShoppingMall.ThirdParty.Service.Impl.McOpenService.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.McOpenService.Service
{
    /// <summary>
    /// 获取商户外部ID
    /// </summary>
    public class GetThirdCodeByShopIDService: McOpenService<List<GetThirdCodeByShopIDModel>, GetThirdCodeByShopIDRequest>
    {
        #region GetInstance

        private static Lazy<GetThirdCodeByShopIDService> _instance = new Lazy<GetThirdCodeByShopIDService>(() => new GetThirdCodeByShopIDService());
        public static GetThirdCodeByShopIDService GetInstance => _instance.Value;

        private GetThirdCodeByShopIDService()
        { }
        #endregion

        public override string ActionUrl => "Third/v1/GetThirdCode/ByShopID";

        public override string ApiName => "获取商户外部ID";
    }
}
