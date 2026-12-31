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
    public class CQDirectSubmitService : CQBaseService<CQDirectSubmitModel, CQDirectSubmitRequest>
    {
        #region GetInstance

        private static Lazy<CQDirectSubmitService> _instance = new Lazy<CQDirectSubmitService>(() => new CQDirectSubmitService());
        public static CQDirectSubmitService GetInstance => _instance.Value;
        private CQDirectSubmitService()
        { }
        #endregion
        public override string ActionUrl => "order/directCharge";

        public override string ApiName => "直充下单";
    }
}
