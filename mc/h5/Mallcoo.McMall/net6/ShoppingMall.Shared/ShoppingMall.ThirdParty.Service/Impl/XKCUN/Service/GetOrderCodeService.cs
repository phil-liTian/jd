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
    /// 获取订单券码
    /// </summary>
    public class GetOrderCodeService : XKCUNService<List<GetOrderCodeDto>, GetOrderCodeRequest>
    {
        #region GetInstance
        private static Lazy<GetOrderCodeService> _instance = new Lazy<GetOrderCodeService>(() => new GetOrderCodeService());
        public static GetOrderCodeService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private string _ActionUrl = "?s=openapiVercodeDetail";

        private string _ApiName = "获取订单券码";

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
