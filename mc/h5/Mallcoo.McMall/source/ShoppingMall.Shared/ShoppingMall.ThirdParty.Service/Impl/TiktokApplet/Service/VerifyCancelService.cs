using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Model;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Service
{
    /// <summary>
    /// 撤销核销
    /// https://developer.open-douyin.com/docs/resource/zh-CN/mini-app/develop/server/trade-system/agency-trade-system/fulfillment/third-code/verify-cancel
    /// </summary>
    public class VerifyCancelService : TiktokAppletService<TiktokAppletBaseModel, VerifyCancelRequest>
    {
        #region GetInstance

        private static Lazy<VerifyCancelService> _instance = new Lazy<VerifyCancelService>(() => new VerifyCancelService());
        public static VerifyCancelService GetInstance => _instance.Value;
        private VerifyCancelService()
        { }
        #endregion

        public override string ActionUrl { get => "api/trade/v2/fulfillment/verify_cancel"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "撤销核销"; set => throw new NotImplementedException(); }
    }
}
