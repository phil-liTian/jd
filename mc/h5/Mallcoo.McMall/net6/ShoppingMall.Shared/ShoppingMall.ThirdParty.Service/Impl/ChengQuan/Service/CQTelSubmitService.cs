using ShoppingMall.ThirdParty.Service.Impl.ChengQuan.Request;
using ShoppingMall.ThirdParty.Service.Impl.ChengQuan.Response;
using ShoppingMall.ThirdParty.Service.Impl.JCQ.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ChengQuan.Service
{
    /// <summary>
    /// 话费下单接口
    /// </summary>
    public class CQTelSubmitService : CQBaseService<CQTelSubmitModel, CQTelSubmitRequest>
    {
        #region GetInstance

        private static Lazy<CQTelSubmitService> _instance = new Lazy<CQTelSubmitService>(() => new CQTelSubmitService());
        public static CQTelSubmitService GetInstance => _instance.Value;
        private CQTelSubmitService()
        { }
        #endregion
        public override string ActionUrl => "order/tel/pay";

        public override string ApiName => "话费下单";
    }
}
