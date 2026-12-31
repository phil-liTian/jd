using ShoppingMall.ThirdParty.Service.Impl.WxMini.Request;
using ShoppingMall.ThirdParty.Service.Impl.WxMini.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.WxMini.Service
{
    /// <summary>
    /// 获取运力列表
    /// </summary>
    public class GetDeliveryListService : WxMiniService<GetDeliveryListModel, object>
    {
        #region GetInstance

        private static Lazy<GetDeliveryListService> _instance = new Lazy<GetDeliveryListService>(() => new GetDeliveryListService());
        public static GetDeliveryListService GetInstance => _instance.Value;


        private GetDeliveryListService()
        { }
        #endregion

        public override string ActionUrl { get => "cgi-bin/express/delivery/open_msg/get_delivery_list"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "获取运力id列表"; set => throw new NotImplementedException(); }

        public override string Method { get => "post"; set => throw new NotImplementedException(); }
    }
}
