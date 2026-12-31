using ShoppingMall.ThirdParty.Service.Impl.JDJingXuan.Request;
using ShoppingMall.ThirdParty.Service.Impl.JDJingXuan.Response;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDJingXuan.Service
{
    /// <summary>
    /// 权益包信息查询接口
    /// </summary>
    public class JDJXQueryPckListService:JDJXService<JDJXQueryPckListModel, JDJXQueryPckListRequest>
    {

        #region GetInstance

        private static Lazy<JDJXQueryPckListService> _instance = new Lazy<JDJXQueryPckListService>(() => new JDJXQueryPckListService());
        public static JDJXQueryPckListService GetInstance => _instance.Value;

      

        private JDJXQueryPckListService()
        { }
        #endregion

        protected override string ActionUrl => "activity-front/act/tob/platform/queryPackageList";

        protected override string ApiName => "权益包信息查询接口";


    }
}
