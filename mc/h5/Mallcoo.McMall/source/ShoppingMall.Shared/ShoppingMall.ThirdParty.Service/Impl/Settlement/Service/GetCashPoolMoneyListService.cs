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
    /// 获取一批指定项目的资金池余额
    /// </summary>
    public class GetCashPoolMoneyListService : BaseSettlementService<List<GetCashPoolMoneyListModel>, GetCashPoolMoneyListRequest>
    {
        #region GetInstance

        private static Lazy<GetCashPoolMoneyListService> _instance = new Lazy<GetCashPoolMoneyListService>(() => new GetCashPoolMoneyListService());
        public static GetCashPoolMoneyListService GetInstance => _instance.Value;
        private GetCashPoolMoneyListService() { }
        #endregion

        public override string ActionUrl { get => "MallSettlement/GetCashPoolMoneyList"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "批量获取项目资金池余额"; set => throw new NotImplementedException(); }
    }
}
