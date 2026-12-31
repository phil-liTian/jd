using Mc.MemberPro.ContractModel;
using Mc.MemberPro.ContractModel.MP.OrderRefund;
using Mc.MemberPro.MP.Service;
using Mc.MemberPro.MP.WebSite.Areas.API.Filters;
using Mc.MemberPro.MP.WebSite.Core;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Mc.MemberPro.MP.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 退单Controller
    /// </summary>
    public class OrderRefundController : BaseController
    {

        private readonly OrderRefundService orderRefundService;
        public OrderRefundController(OrderRefundService orderRefundService)
        {
            this.orderRefundService = orderRefundService;
        }

        /// <summary>
        /// 退单列表分页查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpOptions]
        [CheckApiPermission(PermissionList.OrderRefundList)]
        public async Task<ResponseModel<GetRefundPageModel>> GetRefundPage(GetRefundPageRequest request)
        {
            return await orderRefundService.GetRefundPage(request, Identity.CMSUser);
        }

        /// <summary>
        /// excel导出退单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpOptions]
        [CheckApiPermission(PermissionList.OrderRefundList)]
        public async Task<ResponseModel> ExportRefund(GetRefundPageRequest request)
        {
            return await orderRefundService.ExportRefund(request, Identity.CMSUser);
        }

        /// <summary>
        /// 获取订单退款信息展示
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckApiPermission(PermissionList.OrderRefundEdit)]
        public async Task<ResponseModel<RefundShowModel>> RefundShow(RefundShowRequest request)
        {
            return await orderRefundService.RefundShow(request);
        }


        /// <summary>
        /// 申请退款
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckApiPermission(PermissionList.OrderRefundEdit)]
        public async Task<ResponseModel> ApplyRefund(ApplyRefundRequest request)
        {
            return await orderRefundService.ApplyRefund(request, Identity.CMSUser.ID, Identity.CMSUser.NickName);
        }

        /// <summary>
        /// 重新退款
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [HttpOptions]
        [CheckApiPermission(PermissionList.OrderRefundEdit)]
        public async Task<ResponseModel> ReRefund(ReRefundRequest request)
        {
            return await orderRefundService.ReRefund(request, Identity.CMSUser.ID, Identity.CMSUser.NickName);
        }


        /// <summary>
        /// 获取退单详情
        /// </summary>
        /// <param name="request">接口入参Model</param>
        /// <returns></returns>
        [HttpPost]
        [HttpOptions]
        [CheckApiPermission(PermissionList.OrderRefundList)]
        public async Task<ResponseModel<GetRefundDetailModel>> GetRefundDetail(GetRefundDetailRequest request)
        {
            return await orderRefundService.GetRefundDetail(request, Identity.CMSUser);
        }


        /// <summary>
        /// 退款单审核
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        [HttpPost]
        [HttpOptions]
        [CheckApiPermission(PermissionList.OrderRefundAudit)]
        public async Task<ResponseModel> RefundAudit(RefundAuditRequest request)
        {
            return await orderRefundService.RefundAudit(request, Identity.CMSUser.ID, Identity.CMSUser.NickName);
        }
    }
}