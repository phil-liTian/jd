using Mc.Mall.Code;
using Mc.Park.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Microsoft.AspNetCore.Mvc;
using Mc.Park.Service.WebApi.Filter;

namespace Mc.Park.Service.WebApi.Controllers
{
    public class ParkInvoiceController : BaseApiController
    {
        /// <summary>
        /// 发票申领
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetInvoiceResponse> Apply(GetInvoiceRequest request)
        {
            GetInvoiceResponse result = new GetInvoiceResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkInvoiceService.Apply(request.MallID, request.OrderIDs, UID);
            return result;
        }

        /// <summary>
        /// 发票列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetInvoiceListResponse> List(GetInvoiceListRequest request)
        {
            GetInvoiceListResponse result = new GetInvoiceListResponse();

            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            result = await parkInvoiceService.List(request.MallID, UID);
            return result;
        }

        /// <summary>
        /// 发票详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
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
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<InvoiceCenterNotifyResponse> InvoiceCenterNotify(InvoiceCenterNotifyRequest request)
        {
            InvoiceCenterNotifyResponse result = new InvoiceCenterNotifyResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result = await parkInvoiceService.InvoiceCenterNotify(request.OrderNo, request.InvoiceStatus);
            return result;
        }
    }
}
