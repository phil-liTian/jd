using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.ThirdPlatform.Request;
using ShoppingMall.ContractModel.ThirdPlatform.Response;
using ShoppingMall.Entity.ThirdPlatform;
using ShoppingMall.ThirdParty.Service.Impl.Settlement;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Request;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.ChengQuan
{
    /// <summary>
    /// 基础信息
    /// </summary>
    public class CQConfigService
    {
        #region GetInstance
        private static Lazy<CQConfigService> _lazy = new Lazy<CQConfigService>(() => { return new CQConfigService(); });
        public static CQConfigService GetInstance
        {
            get { return _lazy.Value; }
        }
        private CQConfigService() { }





        #endregion

        /// <summary>
        /// 查询余额
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetAccountBalanceForCQModel>> GetBalance(BaseForVirtualRequest request)
        {
            var req = new GetCashPoolMoneyListRequest();
            req.CashPlatformID = SettlementConfig.CashPlatformID;
            req.MallIDList = new List<long> { request.MallID };
            req.ISPNO = SettlementConfig.ISPNOChengQuan;

            var res = await GetCashPoolMoneyListService.GetInstance.Execute(req, request.MallID, req.ISPNO);
            if (res.Code != 1)
            {
                return ResponseModel<GetAccountBalanceForCQModel>.Fail((int)DownstreamApiCode.BalanceQueryError, "系统异常，查询余额失败，请重试或者联系客服处理");
            }
            var data = res.Data?.FirstOrDefault();
            if (data == null)
            {
                return ResponseModel<GetAccountBalanceForCQModel>.Fail((int)DownstreamApiCode.BalanceQueryError, "系统异常，查询余额失败，请重试或者联系客服处理");
            }
            var model = new GetAccountBalanceForCQModel();
            model.Balance = Convert.ToDecimal(data.AvailableMoney / Convert.ToDecimal(100.00));
            return ResponseModel<GetAccountBalanceForCQModel>.Success(model);
        }


    }
}
