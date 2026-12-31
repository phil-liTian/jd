using ShoppingMall.ThirdParty.Service.Impl.XKCUN.Request;
using ShoppingMall.ThirdParty.Service.Impl.XKCUN.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.XKCUN.Service
{
    /// <summary>
    /// 获取商品列表
    /// </summary>
    public class GetProductListService : XKCUNService<GetProductListDto, GetProductListRequest>
    {

        #region GetInstance
        private static Lazy<GetProductListService> _instance = new Lazy<GetProductListService>(() => new GetProductListService());
        public static GetProductListService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private string _ActionUrl = "?s=openapiGoodsList";

        private string _ApiName = "获取商品列表";

        public override string ActionUrl
        {
            get => _ActionUrl;
            set => _ActionUrl = value;
        }

        public override string ApiName
        {
            get => _ApiName;
            set => _ApiName = value;
        }

    }
}
