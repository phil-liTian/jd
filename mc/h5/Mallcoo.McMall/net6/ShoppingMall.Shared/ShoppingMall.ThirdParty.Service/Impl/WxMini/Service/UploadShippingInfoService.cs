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
    /// 发货信息录入接口
    /// </summary>
    public class UploadShippingInfoService : WxMiniService<BaseResponse, UploadShippingInfoRequest>
    {
        #region GetInstance

        private static Lazy<UploadShippingInfoService> _instance = new Lazy<UploadShippingInfoService>(() => new UploadShippingInfoService());
        public static UploadShippingInfoService GetInstance => _instance.Value;


        private UploadShippingInfoService()
        { }
        #endregion

        public override string ActionUrl { get => "wxa/sec/order/upload_shipping_info"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "发货信息录入"; set => throw new NotImplementedException(); }

        public override string Method { get => "post"; set => throw new NotImplementedException(); }
    }
}
