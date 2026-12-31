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
    /// 获取导入用户信息
    /// </summary>
    public class GetExportUserService : DistributeService<GetExportUserModel, GetExportUserRequest>
    {
        #region GetInstance

        private static Lazy<GetExportUserService> _instance = new Lazy<GetExportUserService>(() => new GetExportUserService());
        public static GetExportUserService GetInstance => _instance.Value;
        private GetExportUserService()
        { }
        #endregion

        public override string ActionUrl { get => "/user/getExportUser"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "获取用户导入信息"; set => throw new NotImplementedException(); }
    }
}
