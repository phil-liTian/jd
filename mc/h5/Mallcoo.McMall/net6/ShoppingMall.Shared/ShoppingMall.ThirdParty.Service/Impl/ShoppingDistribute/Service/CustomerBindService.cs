using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Service
{
    /// <summary>
    /// 绑定客户
    /// </summary>
    public class CustomerBindService : DistributeService<object, CustomerBindRequest>
    {
        #region GetInstance

        private static Lazy<CustomerBindService> _instance = new Lazy<CustomerBindService>(() => new CustomerBindService());
        public static CustomerBindService GetInstance => _instance.Value;
        private CustomerBindService()
        { }
        #endregion

        public override string ActionUrl { get => "/customer/bind"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "绑定客户"; set => throw new NotImplementedException(); }
    }
}
