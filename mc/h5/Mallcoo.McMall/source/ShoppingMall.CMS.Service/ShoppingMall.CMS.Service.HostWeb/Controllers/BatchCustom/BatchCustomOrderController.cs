using ShoppingMall.CMS.Business.BatchCustom;
using ShoppingMall.CMS.Business.Custom;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.BatchCustom;
using ShoppingMall.CMS.BusinessModel.BatchCustom.Dto;
using ShoppingMall.CMS.BusinessModel.BatchCustom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers.BatchCustom
{
    /// <summary>
    /// 批量定制订单相关
    /// </summary>
    public class BatchCustomOrderController : BaseApiController
    {

        /// <summary>
        /// 获取批量定制单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.BatchCustomOrderList)]
        [HttpPost]
        public PageResult<List<GetBCOrderListDto>> GetPageList(GetBCustomOrderRequest request)
        {
            return BatchCustomOrderBusiness.GetInstance.GetPageList(request);
        }

        /// <summary>
        /// 添加生成定制单任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.BatchCustomOrderEdit)]
        [HttpPost]
        public Result CreateCustomOrderTask(CreateCustomOrderRequest request) {
            return BatchCustomOrderBusiness.GetInstance.CreateCustomOrderTask(request,CurrentCMSUser);
        }

        /// <summary>
        /// 线下打款确认收款接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.BatchCustomOrderConfirm)]
        public Result ConfirmRemit(ConfirmRemitRequest request)
        {
            return BatchCustomOrderBusiness.GetInstance.ConfirmRemit(request, CurrentCMSUser);
        }

        /// <summary>
        /// 获取订单发票信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.BatchCustomOrderInvoice)]
        public Result<OrderInvoiceDomain> GetInvoice(BCOrderInvoiceRequest request) {
            return BatchCustomOrderBusiness.GetInstance.GetInvoice(request);
        }

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.BatchCustomOrderExprot)]
        public async Task<Result> Export(GetBCustomOrderRequest request) {
            return await BatchCustomOrderBusiness.GetInstance.Export(request, Core.WebConfig.Export_MaxCount, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey, this.CurrentCMSUser);
        }

        /// <summary>
        /// 后台申请退款
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.BatchCustomReturnOrderExamine)]
        public Result RemarkReturn(BCApplyReturnOrderRequest request)
        {
            return BatchCustomOrderBusiness.GetInstance.ApplyReturnOrder(request,CurrentCMSUser);
        }

        /// <summary>
        /// 批量定制单取消
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.BatchCustomOrderCancel)]
        public Result OrderCancel(BCustomOrderCancelRequest request) {
            return BatchCustomOrderBusiness.GetInstance.OrderCancel(request,CurrentCMSUser);
        }

        #region 平台代下单

        /// <summary>
        /// 获取活动商品下拉选择商品
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PlatformAgentOrder)]
        public Result<List<GetActListForSelectDto>> GetActListForSelect(long mallID)
        {
            return CustomActivityBusiness.GetInstance.GetActListForSelect(mallID, true, new List<ActTypeEnum> { ActTypeEnum.Normal
                ,ActTypeEnum.TasteWine
                ,ActTypeEnum.TastWineBoxDeposit});
        }

        /// <summary>
        /// 平台代下单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.PlatformAgentOrder)]
        public async Task<Result> AgentOrderSubmit(AgentOrderSubmitRequest request) { 
        
            return await AgentOrderBusiness.GetInstance.OrderSubmit(request,CurrentCMSUser);
        }

        #endregion

    
    }
}
