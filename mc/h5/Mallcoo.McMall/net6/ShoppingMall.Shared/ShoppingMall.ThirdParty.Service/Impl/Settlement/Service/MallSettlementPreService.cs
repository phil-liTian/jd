using ShoppingMall.ThirdParty.Service.Impl.Settlement.Request;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Settlement.Service
{
    /// <summary>
    /// 业务资金锁定操作
    /// </summary>
    public class MallSettlementPreService : BaseSettlementService<MallSettlementPreResponse, MallSettlementPreRequest>
    {
        #region GetInstance

        private static Lazy<MallSettlementPreService> _instance = new Lazy<MallSettlementPreService>(() => new MallSettlementPreService());
        public static MallSettlementPreService GetInstance => _instance.Value;
        private MallSettlementPreService() { }
        #endregion

        public override string ActionUrl { get => "MallSettlement/Pre"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "资金锁定"; set => throw new NotImplementedException(); }
    }
}
