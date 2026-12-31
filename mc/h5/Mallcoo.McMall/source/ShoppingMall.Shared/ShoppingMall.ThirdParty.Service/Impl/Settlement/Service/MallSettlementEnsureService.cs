using ShoppingMall.ThirdParty.Service.Impl.Settlement.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Settlement.Service
{
    /// <summary>
    /// 业务资金确认操作
    /// </summary>
    public class MallSettlementEnsureService : BaseSettlementService<object, MallSettlementEnsureRequest>
    {
        #region GetInstance

        private static Lazy<MallSettlementEnsureService> _instance = new Lazy<MallSettlementEnsureService>(() => new MallSettlementEnsureService());
        public static MallSettlementEnsureService GetInstance => _instance.Value;
        private MallSettlementEnsureService() { }
        #endregion

        public override string ActionUrl { get => "MallSettlement/Ensure"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "资金确认"; set => throw new NotImplementedException(); }
    }
}
