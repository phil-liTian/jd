using Mc.Mall.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.Business.Report;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Report;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    public class OrderStatisticsController : BaseApiController
    {
        /// <summary>
        /// 获取订单汇总数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderMallReport)]
        [HttpPost]
        [CheckUltraVires]
        public Result<OrderStatisticsResponse> GetStatistics(OrderStatisticsRequest request)
        {
            var result = OrderStatisticsBusiness.GetInstance.GetStatisticsForTotal(request);
            return result;
        }

        /// <summary>
        /// 根据商场Id 获取商场下所有的商户 包括禁用的商户
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderMallReport)]
        [HttpGet]
        [CheckUltraVires]
        public Result GetShopByMallId(long mallId)
        {
            var result = new Result<List<ShopInfoModel>>();
            result.Data = MallShopBusiness.GetInstance.GetShopByMallID(mallId);
            return result;
        }

        /// <summary>
        /// 订单统计导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderMallReport)]
        [HttpPost]
        [CheckUltraVires]
        public async Task<Result> OrderStatisticsExport(OrderStatisticsRequest request)
        {
            return await OrderStatisticsBusiness.GetInstance.OrderStatisticsExportTask(request, this.CurrentCMSUser, Core.WebConfig.Search_Minute);
        }

        /// <summary>
        /// 获取订单汇总数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderShopReport)]
        [HttpPost]
        [CheckUltraVires]
        public Result<OrderStatisticsResponse> GetStatisticsForShop(OrderStatisticsRequest request)
        {
            var result = OrderStatisticsBusiness.GetInstance.GetStatistics(request);
            return result;
        }
        /// <summary>
        /// 订单统计导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.OrderShopReport)]
        [HttpPost]
        [CheckUltraVires]
        public async Task<Result> OrderStatisticsExportForShop(OrderStatisticsRequest request)
        {
            return await OrderStatisticsBusiness.GetInstance.OrderStatisticsExportTask(request, this.CurrentCMSUser, Core.WebConfig.Search_Minute);
        }


        /// <summary>
        /// 获取订单汇总数据 | 猫管家
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.OrderShopReport)]
        [CheckUltraVires]
        public Result<OrderStatisticsResponse> GetStatisticsForMc(OrderStatisticsRequest request)
        {
            if (request.shopId <= 0) {
                return Result<OrderStatisticsResponse>.Error(CodeEnum.ParamError, "参数错误");
            }
            request.pageIndex = 1;
            request.pageSize = 1;
            var result = OrderStatisticsBusiness.GetInstance.GetStatisticsForTotal(request);
            return result;
        }
    }
}
