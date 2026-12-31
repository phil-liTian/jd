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
    /// 获取商场勋章
    /// </summary>
    public class GetMallMedalService : McMedalService<List<GetMallMedalDTO>, GetMallMedalRequest>
    {

        #region GetInstance

        private static Lazy<GetMallMedalService> _instance = new Lazy<GetMallMedalService>(() => new GetMallMedalService());
        public static GetMallMedalService GetInstance => _instance.Value;
        private GetMallMedalService()
        { }
        #endregion

        private string _ActionUrl = "/Medal/getMedalListByMallID";
        private string _ApiName = "获取商场勋章";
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
