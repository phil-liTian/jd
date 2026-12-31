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
    /// 员工代下单-定制单提交
    /// </summary>
    public class StaffSubmitService : DistributeService<List<StaffSubmitModel>, StaffSubmitRequest>
    {
        #region GetInstance

        private static Lazy<StaffSubmitService> _instance = new Lazy<StaffSubmitService>(() => new StaffSubmitService());
        public static StaffSubmitService GetInstance => _instance.Value;
        private StaffSubmitService()
        { }
        #endregion

        public override string ActionUrl { get => "/staffhelp/submit"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "员工代下单-定制单提交"; set => throw new NotImplementedException(); }
    }
}
