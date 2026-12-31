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
    /// 配置面单打印员
    /// </summary>
    public class UpdatePrinterService: WxMiniService<BaseResponse, UpdatePrinterRequest>
    {
        #region GetInstance

        private static Lazy<UpdatePrinterService> _instance = new Lazy<UpdatePrinterService>(() => new UpdatePrinterService());
        public static UpdatePrinterService GetInstance => _instance.Value;


        private UpdatePrinterService()
        { }
        #endregion

        public override string ActionUrl { get => "cgi-bin/express/business/printer/update"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "配置面单打印员"; set => throw new NotImplementedException(); }

        public override string Method { get => "post"; set => throw new NotImplementedException(); }
    }
}
