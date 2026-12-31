using ShoppingMall.ThirdParty.Service.Impl.ChengQuan.Request;
using ShoppingMall.ThirdParty.Service.Impl.ChengQuan.Response;
using ShoppingMall.ThirdParty.Service.Impl.EnterpriseWX.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ChengQuan.Service
{
    /// <summary>
    /// 查询余额
    /// </summary>
    public class CQGetBalanceService : CQBaseService<CQGetBalanceModel, CQBaseRequest>
    {
        #region GetInstance

        private static Lazy<CQGetBalanceService> _instance = new Lazy<CQGetBalanceService>(() => new CQGetBalanceService());
        public static CQGetBalanceService GetInstance => _instance.Value;
        private CQGetBalanceService()
        { }
        #endregion
        public override string ActionUrl { get => "user/balance/get"; }
        public override string ApiName { get => "查询余额"; }
    }
}
