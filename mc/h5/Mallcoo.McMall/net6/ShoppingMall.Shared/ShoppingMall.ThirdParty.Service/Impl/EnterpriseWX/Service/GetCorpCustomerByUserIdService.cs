using ShoppingMall.ThirdParty.Service.Impl.EnterpriseWX.Request;
using ShoppingMall.ThirdParty.Service.Impl.EnterpriseWX.Response;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.EnterpriseWX.Service
{
    /// <summary>
    /// 根据猫酷用户ID取企微客户
    /// </summary>
    public class GetCorpCustomerByUserIdService: EnterpriseWXService<GetCorpCustomerByUserIdModel, GetCorpCustomerByUserIdRequest>
    {
        #region GetInstance

        private static Lazy<GetCorpCustomerByUserIdService> _instance = new Lazy<GetCorpCustomerByUserIdService>(() => new GetCorpCustomerByUserIdService());
        public static GetCorpCustomerByUserIdService GetInstance => _instance.Value;
        private GetCorpCustomerByUserIdService()
        { }
        #endregion

        public override string ActionUrl { get => "/corpCustomer/getCorpCustomerByMcUserId"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "根据猫酷用户ID取企微客户"; set => throw new NotImplementedException(); }
    }
}
