using ShoppingMall.ThirdParty.Service.Impl.McOpenService.Request;
using ShoppingMall.ThirdParty.Service.Impl.McOpenService.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.McOpenService.Service
{
    public class GetThirdCodeByShopIDsService : McOpenService<List<GetThirdCodeByShopIDsModel>, GetThirdCodeByShopIDsRequest>
    {
        #region GetInstance

        private static Lazy<GetThirdCodeByShopIDsService> _instance = new Lazy<GetThirdCodeByShopIDsService>(() => new GetThirdCodeByShopIDsService());
        public static GetThirdCodeByShopIDsService GetInstance => _instance.Value;

        private GetThirdCodeByShopIDsService()
        { }
        #endregion

        public override string ActionUrl => "Third/v1/GetThirdCode/ByMultiShopIDs";

        public override string ApiName => "获取批量商户外部ID";
    }
}
