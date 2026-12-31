using Mc.Mall.Code;
using Mc.Park.ClientApp.WebApi.Filter;
using Mc.Park.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Park.ClientApp.WebApi.Controllers
{
    /// <summary>
    /// 停车费减免
    /// </summary>
    public class ShopReductionController : BaseApiController
    {
        /// <summary>
        /// 获取余额
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetBalanceResponse> GetBalance(GetBalanceRequest request)
        {
            GetBalanceResponse result = new GetBalanceResponse();
            result.Data = new  BalanceModel();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await shopReductionService.GetBalance(request.MallID, request.ShopID);
            return result;
        }

        /// <summary>
        /// 获取统计订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetGroupOrderListResponse> GetGroupOrderList(GetOrderListRequest request)
        {
            GetGroupOrderListResponse res = new GetGroupOrderListResponse();
            if (request == null)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            res = await shopReductionService.GetGroupOrderList(request.MallID, request.ShopID, request.pageIndex, request.pageSize);

            return res;
        }

        /// <summary>
        /// 获取订单列表 (当天订单)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetOrderListByDayResponse> GetOrderListByDay(GetOrderListRequest request)
        {
            GetOrderListByDayResponse res = new GetOrderListByDayResponse();
            if (request == null)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }
            res = await shopReductionService.GetOrderListByDay(request.MallID, request.ShopID, request.Date, request.pageIndex, request.pageSize);

            return res;
        }

        /// <summary>
        /// 查询额度变动
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetChangeListResponse> GetChangeList(GetChangeListRequest request)
        {
            GetChangeListResponse result = new GetChangeListResponse();
            result.Data = new List<SPListModel>();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await shopReductionService.GetChangeList(request.MallID, request.ShopID, request.pageIndex, request.pageSize);
            return result;
        }

        /// <summary>
        /// 获取二维码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetWXCodeUrlResopnse> GetWXCodeUrl(GetWXCodeUrlRequest request)
        {
            GetWXCodeUrlResopnse result = new GetWXCodeUrlResopnse();
            result.Data = new GetWXCodeUrlModel();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await shopReductionService.GetWXCodeUrl(request.MallID);
            return result;
        }

        /// <summary>
        /// 发放权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]

        public async Task<CommitShopReductionResponse> CommitRights(CommitShopReductionRequest request)
        {
            CommitShopReductionResponse result = new CommitShopReductionResponse();
            result.Data = new CommitShopReductionModel();
            if (request == null || request.OrderPrice <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            if (string.IsNullOrWhiteSpace(request.AccountName) || (request.AccountID == 0 && request.AccountName != "系统操作"))
            {
                result.Code = -1;
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await shopReductionService.PayParkFee(request);
            return result;
        }
    }
}
