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
    /// 取消运单
    /// </summary>
    public class ExpressOrderCancelService : WxMiniService<BaseResponse, ExpressOrderCancelRequest>
    {

        #region GetInstance

        private static Lazy<ExpressOrderCancelService> _instance = new Lazy<ExpressOrderCancelService>(() => new ExpressOrderCancelService());
        public static ExpressOrderCancelService GetInstance => _instance.Value;


        private ExpressOrderCancelService()
        { }
        #endregion
        public override string ActionUrl { get => "cgi-bin/express/business/order/cancel"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "取消运单"; set => throw new NotImplementedException(); }
        public override string Method { get => "post"; set => throw new NotImplementedException(); }
    }
}
