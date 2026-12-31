using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Service
{
    /// <summary>
    /// 获取用户基础信息
    /// </summary>
    public class GetUserInfoService : DistributeService<GetUserInfoModel, GetUserInfoRequest>
    {
        #region GetInstance

        private static Lazy<GetUserInfoService> _instance = new Lazy<GetUserInfoService>(() => new GetUserInfoService());
        public static GetUserInfoService GetInstance => _instance.Value;
        private GetUserInfoService()
        { }

        #endregion

        public override string ActionUrl { get => "/user/getUser"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "获取用户基础信息"; set => throw new NotImplementedException(); }
    }
}
