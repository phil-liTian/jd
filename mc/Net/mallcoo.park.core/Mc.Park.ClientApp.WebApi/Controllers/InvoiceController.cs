using Mc.Mall.Code;
using Mc.Park.ClientApp.WebApi.Filter;
using Mc.Park.Service.ContractModel;
using Mc.Park.Service.ContractModel.Custom;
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
    /// 停车场发票控制器
    /// </summary>
    public class InvoiceController : BaseApiController
    {
        /// <summary>
        /// 对接“发票中心”记录12
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetInvoiceCenterResponse> ApplyIC(GetInvoiceCenterRequest request)
        {
            GetInvoiceCenterResponse result = new GetInvoiceCenterResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            if (request.IsPark == 1)
            {
                string Busnumber = request.PkIds[0].ToString();
                result = await parkInvoiceService.ApplyIC(request.MallID, request.OrderIDs, UID, request.ReturnUrl, request.IsPark, Busnumber, request.UUID);
            }
            else
            {
                result = await parkInvoiceService.ApplyIC(request.MallID, request.OrderIDs, UID, request.ReturnUrl, UUID: request.UUID);
            }

            return result;
        }
        
        /// <summary>
        /// 发票申领
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetInvoiceResponse> Apply(GetInvoiceRequest request)
        {
            GetInvoiceResponse result = new GetInvoiceResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkInvoiceService.Apply(request.MallID, request.OrderIDs, UID, request.UUID);
            return result;
            //return Mc.Park.Service.Client.ServiceClient.GetInstance.ApplyAsync(request);
        }

        /// <summary>
        /// 发票列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetInvoiceListResponse> List(GetInvoiceListRequest request)
        {
            GetInvoiceListResponse result = new GetInvoiceListResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkInvoiceService.List(request.MallID, UID, request.UUID);
            return result;
            //return Mc.Park.Service.Client.ServiceClient.GetInstance.ListAsync(request);
        }

        /// <summary>
        /// 发票详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken(false)]
        public async Task<GetInvoiceResponse> Detail(GetInvoiceRequest request)
        {
            GetInvoiceResponse result = new GetInvoiceResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await parkInvoiceService.Detail(request.InvoiceID, request.InvoiceOrderNo);
            return result;
            //return Mc.Park.Service.Client.ServiceClient.GetInstance.DetailAsync(request);
        }

        [HttpPost]
        public async Task<GetInvoiceSetResponse> InvoiceSet(GetInvoiceSetRequest request)
        {
            GetInvoiceSetResponse result = new GetInvoiceSetResponse();
            if (request == null || request.MallID == 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await parkInvoiceService.GetInvoiceSet(request.MallID);
            return result;
            //return Mc.Park.Service.Client.ServiceClient.GetInstance.DetailAsync(request);
        }

        /// <summary>
        /// 定制开票
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetInvoiceSetDZResponse> InvoiceSetDZ(GetInvoiceSetDZRequest request)
        {
            GetInvoiceSetDZResponse result = new GetInvoiceSetDZResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await parkInvoiceService.GetInvoiceSetDZ(request.MallID, request.OrderTradeNo);
            return result;
            //return Mc.Park.Service.Client.ServiceClient.GetInstance.DetailAsync(request);
        }

    }
}
