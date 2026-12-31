using ShoppingMall.ThirdParty.Service.Impl.McMedal.Request;
using ShoppingMall.ThirdParty.Service.Impl.McMedal.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.McMedal.Service
{
    /// <summary>
    /// 获取用户勋章列表
    /// </summary>
    public class GetUserMedalService : McMedalService<List<GetUserMedalDTO>, GetUserMedalRequest>
    {

        #region GetInstance

        private static Lazy<GetUserMedalService> _instance = new Lazy<GetUserMedalService>(() => new GetUserMedalService());
        public static GetUserMedalService GetInstance => _instance.Value;
        private GetUserMedalService()
        { }
        #endregion

        private string _ActionUrl = "/Medal/getUserMedalListByUserID";
        private string _ApiName = "获取用户勋章列表";
        public override string ActionUrl
        {
            get => _ActionUrl;
            set => _ActionUrl = value;
        }
        public override string ApiName {
            get => _ApiName;
            set => _ApiName = value;
        }
    }
}
