using Mc.InvoiceCenter.ClientApp.API.HostCore.Filter;
using Mc.InvoiceCenter.ClientApp.Service;
using Mc.InvoiceCenter.ClientApp.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.InvoiceCenter.ClientApp.API.HostCore.Controllers
{

    public class InvoiceOrderController : BaseApiController
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<QueryInvoiceConfigResponse> QueryInvoiceConfig(QueryInvoiceConfigRequest request)
        {
            return await InvoiceService.QueryInvoiceConfig(request);
        }

        /// <summary>
        /// 创建预开票订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<CreateInvoiceOrderResponse> CreateInvoiceOrder(CreateInvoiceOrderRequest request)
        {
            return await InvoiceService.CreateInvoiceOrder(request);
        }

        /// <summary>
        /// 查询开票订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<QueryInvoiceOrderResponse> QueryInvoiceOrder(QueryInvoiceOrderRequest request)
        {
            return await InvoiceService.QueryInvoiceOrder(request);
        }

        /// <summary>
        /// 查询开票订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        //[CheckUserToken]
        public async Task<QueryInvoiceOrderListResponse> QueryInvoiceOrderList(QueryInvoiceOrderListRequest request)
        {
            //request.UID = UID;
            return await InvoiceService.QueryInvoiceOrderList(request);
        }

        /// <summary>
        /// 开具发票
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        //[CheckUserToken]
        public async Task<OpenInvoiceResponse> OpenInvoice(OpenInvoiceRequest request)
        {
            //request.UID = UID;
            return await InvoiceService.OpenInvoice(request);
        }

        /// <summary>
        /// 查询开票状态结果
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<int>> QueryInvoiceStatus(QueryInvoiceStatusRequest request)
        {
            return await InvoiceService.QueryInvoiceStatus(request);
        }

        /// <summary>
        /// 发送邮件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        //[CheckUserToken]
        public async Task<ResponseModel> SendInvoiceEmail(SendEmailRequest request)
        {
            return await InvoiceService.SendInvoiceEmail(request);
        }

        /// <summary>
        /// 充值出票失败状态(百旺新城)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<Dictionary<long,string>>> ResetOpenInvocieStatus()
        {
            return await InvoiceService.ResetOpenInvocieStatus();
        }

        [HttpPost]
        public async Task<ResponseModel> ResetInvocieTime()
        {
            return await InvoiceService.ResetInvocieTime();
        }
    }
}
