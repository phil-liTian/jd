using ShoppingMall.ThirdParty.Service.Impl.ShoppingERP.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingERP.Service
{
    public class SfOrderPreCheckService : ERPService<object, SfOrderPreCheckRequest>
    {
        #region GetInstance

        private static Lazy<SfOrderPreCheckService> _instance = new Lazy<SfOrderPreCheckService>(() => new SfOrderPreCheckService());
        public static SfOrderPreCheckService GetInstance => _instance.Value;
        private SfOrderPreCheckService() { }
        #endregion

        private string _ActionUrl = "/logistics/sfOrderPreCheck";
        private string _ApiName = "顺丰预下单检查";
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
