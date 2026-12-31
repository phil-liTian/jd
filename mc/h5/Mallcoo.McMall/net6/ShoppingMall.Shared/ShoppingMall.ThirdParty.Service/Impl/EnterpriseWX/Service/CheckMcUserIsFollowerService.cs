using ShoppingMall.ThirdParty.Service.Impl.EnterpriseWX.Request;
using ShoppingMall.ThirdParty.Service.Impl.EnterpriseWX.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.EnterpriseWX.Service
{
    /// <summary>
    /// 判断用户是否添加过指定企业微信号
    /// </summary>
    public class CheckMcUserIsFollowerService : EnterpriseWXService<GetCorpCustomerByUserIdModel, CheckMcUserIsFollowerRequest>
    {
        #region GetInstance

        private static Lazy<CheckMcUserIsFollowerService> _instance = new Lazy<CheckMcUserIsFollowerService>(() => new CheckMcUserIsFollowerService());
        public static CheckMcUserIsFollowerService GetInstance => _instance.Value;
        private CheckMcUserIsFollowerService()
        { }
        #endregion

        public override string ActionUrl { get => "/corpUser/checkMcUserIsFollower"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "判断用户是否添加过指定企业微信号"; set => throw new NotImplementedException(); }
    }
}
