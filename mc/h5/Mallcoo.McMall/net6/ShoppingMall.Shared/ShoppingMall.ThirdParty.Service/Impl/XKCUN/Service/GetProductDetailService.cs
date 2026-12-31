using Newtonsoft.Json;
using ShoppingMall.ThirdParty.Service.Impl.XKCUN.Request;
using ShoppingMall.ThirdParty.Service.Impl.XKCUN.Response;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.XKCUN.Service
{

    /// <summary>
    /// 获取商品详情
    /// </summary>
    public class GetProductDetailService : XKCUNService<GetProductDetailDto, GetProductDetailRequest>
    {

        #region GetInstance
        private static Lazy<GetProductDetailService> _instance = new Lazy<GetProductDetailService>(() => new GetProductDetailService());
        public static GetProductDetailService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private string _ActionUrl = "?s=openapiGoodsDetail";

        private string _ApiName = "获取商品详情";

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
