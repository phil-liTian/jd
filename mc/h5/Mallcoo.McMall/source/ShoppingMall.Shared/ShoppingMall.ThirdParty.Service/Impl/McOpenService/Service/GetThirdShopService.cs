using ShoppingMall.ThirdParty.Service.Impl.McOpenService.Request;
using ShoppingMall.ThirdParty.Service.Impl.McOpenService.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.McOpenService.Service
{
    public class GetThirdShopServicee : McOpenService<List<GetThirdShopModel>, GetThirdShopRequest>
    {
        #region GetInstance

        private static Lazy<GetThirdShopServicee> _instance = new Lazy<GetThirdShopServicee>(() => new GetThirdShopServicee());
        public static GetThirdShopServicee GetInstance => _instance.Value;

        private GetThirdShopServicee()
        { }
        #endregion

        public override string ActionUrl => "Third/v1/GetShopIDList/ByThird";

        public override string ApiName => "获取商场商户外部ID";
    }
}
