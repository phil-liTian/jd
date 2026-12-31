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
    ///  员工代下单-定制单回滚
    /// </summary>
    public class StaffSubmitRollbackService : DistributeService<object, StaffSubmitRollbackRequest>
    {
        #region GetInstance

        private static Lazy<StaffSubmitRollbackService> _instance = new Lazy<StaffSubmitRollbackService>(() => new StaffSubmitRollbackService());
        public static StaffSubmitRollbackService GetInstance => _instance.Value;
        private StaffSubmitRollbackService()
        { }
        #endregion

        public override string ActionUrl { get => "/staffhelp/rollback"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "员工代下单-定制单回滚"; set => throw new NotImplementedException(); }
    }
}
