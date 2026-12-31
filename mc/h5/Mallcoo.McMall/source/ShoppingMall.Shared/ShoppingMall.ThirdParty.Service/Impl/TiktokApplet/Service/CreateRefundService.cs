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
    /// 发起退款
    /// 请不要滥用退款能力，如果发现滥用退款能力，平台会进行惩处。
    /// </summary>
    public class CreateRefundService : TiktokAppletService<CreateRefundModel, CreateRefundRequest>
    {
        #region GetInstance

        private static Lazy<CreateRefundService> _instance = new Lazy<CreateRefundService>(() => new CreateRefundService());
        public static CreateRefundService GetInstance => _instance.Value;
        private CreateRefundService()
        { }
        #endregion

        public override string ActionUrl { get => "api/apps/trade/v2/refund/create_refund"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "发起退款"; set => throw new NotImplementedException(); }
    }
}
