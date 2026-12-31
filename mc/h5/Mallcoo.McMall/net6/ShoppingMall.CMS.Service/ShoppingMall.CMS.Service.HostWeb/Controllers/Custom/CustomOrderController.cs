using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business.Custom;
using ShoppingMall.CMS.Business.Flush.Custom;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.Service.HostWeb.Core;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 定制单相关
    /// </summary>
    public class CustomOrderController : BaseApiController
    {

        /// <summary>
        /// 猫管家-获取订单明细
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result<GetCOrderDetailDto> GetOrderDetail(GetCOrderDetailRequest request)
        {
            return CustomBusiness.GetInstance.GetOrderDetail(request);
        }

        /// <summary>
        /// 猫管家-获取发货信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result<GetSendModel> GetSendDetail(GetSendDetailRequest request)
        {
            return CustomBusiness.GetInstance.GetSendDetail(request);
        }

        /// <summary>
        /// 猫管家-获取发货单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result<List<GetDispatchListDto>> GetDispatchList(GetDispatchListRequest request)
        {
            var result = new Result<List<GetDispatchListDto>>();
            result.Data = new List<GetDispatchListDto>();
            return CustomBusiness.GetInstance.GetDispatchList(request);
        }


        /// <summary>
        /// 后台 -  定制单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions(PermissionType.CustomOrderList, PermissionType.JiuCustom)]
        public Result<GetCOrderListResponse> GetCOrderList(GetCOrderListRequest request)
        {
            return CustomOrderBusiness.GetInstance.GetCOrderList(request);
        }

        /// <summary>
        /// 后台 -  定制单详情
        /// </summary>
        /// <param name="customOrderID"></param>
        /// <returns></returns>
        [CheckPermissions(PermissionType.CustomOrderDetail, PermissionType.JiuCustom)]
        [HttpPost]
        [HttpGet]
        public Result<CustomOrderRoot> GetCustomOrderDetail(long customOrderID)
        {
            return CustomOrderBusiness.GetInstance.GetCustomOrderDetail(customOrderID);
        }

        /// <summary>
        /// 猫管家-获取转库记录
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result<List<GetRenewOrderDto>> GetRenewOrder(GetRenewOrdersRequest request)
        {
            var result = new Result<List<GetRenewOrderDto>>();
            result.Data = new List<GetRenewOrderDto>();
            return CustomOrderBusiness.GetInstance.GetRenewOrder(request);
        }

        /// <summary>
        /// 猫管家-转库单确认转库
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result RennewOrderDeposit(RennewOrderDepositRequest request)
        {
            return CustomOrderBusiness.GetInstance.RennewOrderDeposit(request, this.CurrentCMSUser);
        }

        /// <summary>
        /// 后台 -  定制单导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions(PermissionType.CustomExport, PermissionType.JiuCustom)]
        public async Task<Result> Export(GetCOrderListRequest request)
        {
            return await CustomOrderBusiness.GetInstance.Export(request, Core.WebConfig.Export_MaxCount, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey, this.CurrentCMSUser);
        }



        /// <summary>
        /// 获取用户订单信息（智齿客服）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions(PermissionType.JiuCustomKF, PermissionType.JiuCustom)]
        public Result<GetUserOrderModel> GetUserOrders(GetUserOrdersRequest request)
        {
            return CustomOrderBusiness.GetInstance.GetUserOrders(request, 10);
        }



        /// <summary>
        /// 修改订单物流信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions(PermissionType.JiuCustomKF, PermissionType.JiuCustom)]
        public Result UpdateReceiveAddress(UpdateReceiveAddressRequest request)
        {
            return CustomOrderBusiness.GetInstance.UpdateReceiveAddress(request, CurrentCMSUser);
        }


        #region 定制信息修改相关

        /// <summary>
        /// 获取指定订单的定制明细
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions(PermissionType.JiuCustomKF, PermissionType.JiuCustom)]
        public Result<GetCustomizeInfoModel> GetCustomizeInfo(GetCustomizeInfoRequest request)
        {
            return CustomOrderBusiness.GetInstance.GetCustomizeInfo(request);
        }

        /// <summary>
        /// 修改定制信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        [HttpPost]
        [CheckPermissions(PermissionType.JiuCustomKF, PermissionType.JiuCustom)]
        public Result UpdateCustomizeInfo(UpdateCustomizeInfoRequest request)
        {
            return new Result
            {
                Code = CodeEnum.Error,
                Message = "该功能已下线，不支持"
            };
            //return CustomOrderBusiness.GetInstance.UpdateCustomizeInfo(request, CurrentCMSUser);
        }
        #endregion


        /// <summary>
        /// 导出对账单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions(PermissionType.CustomExport, PermissionType.JiuCustom)]
        public async Task<Result> AccountStatementExport(GetCOrderListRequest request)
        {
            return await CustomOrderBusiness.GetInstance.AccountStatementExport(request, Core.WebConfig.Export_MaxCount, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey, this.CurrentCMSUser);
        }

        /// <summary>
        /// 订单取消
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions(PermissionType.CustomCancel, PermissionType.JiuCustom)]
        public Result OrderCancel(OrderCancelRequest request)
        {
            return CustomOrderBusiness.GetInstance.OrderCancel(request.MallID, request.OrderTradeID, CurrentCMSUser.ID, CurrentCMSUser.Name);
        }

        /// <summary>
        /// 更新寄语相关信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions(PermissionType.JiuCustomKF, PermissionType.JiuCustom)]
        public async Task<Result> UpdateWish(UpdateWishRequest request)
        {
            string env = WebConfig.EnvironmentType == "0" ? "-t" : "";
            return await CustomOrderBusiness.GetInstance.UpdateWish(request, env);
        }

        #region 刷数据接口

        /// <summary>
        /// 酉无忌订单添加消费积分任务
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public string AddConsumeTask(long mallID)
        {

            CustomOrderBusiness.GetInstance.AddConsumeTask(mallID);
            return "OK";
        }

        /// <summary>
        /// 添加订单来源任务
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        [HttpGet]
        [CheckPermission(PermissionType.DevelopOperate)]
        public string AddCustomOrderSourceTask(long mallID, long userID)
        {
            var count = CustomOrderFlushBusiness.GetInstance.AddCustomOrderSourceTask(mallID, userID);
            return $"本次共执行{count}条数据";
        }
        #endregion


        /// <summary>
        /// 后台 -  定制单导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions(PermissionType.CustomOrderSendExport)]
        public async Task<Result> OrderSendExport(OrderSendExportRequest request)
        {
            return await CustomOrderBusiness.GetInstance.OrderSendExport(request, Core.WebConfig.Export_MaxCount, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey, this.CurrentCMSUser);
        }

        /// <summary>
        /// 保存订单备注
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermissions(PermissionType.CustomOrderNoteSave)]
        public Result SaveOrderNote(SaveOrderNoteRequest request)
        {
            return CustomOrderBusiness.GetInstance.SaveOrderNote(request, this.CurrentCMSUser);
        }


        /// <summary>
        /// 退押金
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public Result ReturnDeposit(ReturnDepositRequest request)
        {
            return CustomOrderBusiness.GetInstance.ReturnDeposit(request, this.CurrentCMSUser);
        }


    }
}
