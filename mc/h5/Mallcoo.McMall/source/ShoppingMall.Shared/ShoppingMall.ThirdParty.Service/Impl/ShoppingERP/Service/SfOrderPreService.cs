using ShoppingMall.ThirdParty.Service.Impl.ShoppingERP.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingERP.Service
{
    /// <summary>
    /// 顺丰预下单接口
    /// </summary>
    public class SfOrderPreService : ERPService<object, SfOrderPreRequest>
    {
        #region GetInstance

        private static Lazy<SfOrderPreService> _instance = new Lazy<SfOrderPreService>(() => new SfOrderPreService());
        public static SfOrderPreService GetInstance => _instance.Value;
        private SfOrderPreService() { }
        #endregion

        private string _ActionUrl = "/logistics/sfOrderPre";
        private string _ApiName = "顺丰预下单";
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
