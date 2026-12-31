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
    /// 根据UserCode 获取用户信息
    /// </summary>
    public class GetUserByCodeService : DistributeService<GetUserByCodeModel, GetUserByCodeRequest>
    {
        #region GetInstance

        private static Lazy<GetUserByCodeService> _instance = new Lazy<GetUserByCodeService>(() => new GetUserByCodeService());
        public static GetUserByCodeService GetInstance => _instance.Value;
        private GetUserByCodeService()
        { }
        #endregion

        public override string ActionUrl { get => "/user/getUserByCode"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "获取用户信息"; set => throw new NotImplementedException(); }
    }
}
