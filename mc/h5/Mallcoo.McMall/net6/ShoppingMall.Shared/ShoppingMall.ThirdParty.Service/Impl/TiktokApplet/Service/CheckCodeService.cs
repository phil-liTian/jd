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
    /// 验券准备
    /// </summary>
    public class CheckCodeService : TiktokAppletService<CheckCodeModel, CheckCodeRequest>
    {
        #region GetInstance

        private static Lazy<CheckCodeService> _instance = new Lazy<CheckCodeService>(() => new CheckCodeService());
        public static CheckCodeService GetInstance => _instance.Value;
        private CheckCodeService()
        { }
        #endregion

        public override string ActionUrl { get => "api/apps/trade/v2/fulfillment/delivery_prepare"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "验券准备"; set => throw new NotImplementedException(); }
    }
}
