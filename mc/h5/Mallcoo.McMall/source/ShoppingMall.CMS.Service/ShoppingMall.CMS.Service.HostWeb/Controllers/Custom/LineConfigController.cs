using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.CMS.Business.Custom;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 产线配置
    /// </summary>
    public class LineConfigController : BaseApiController
    {
        #region 查询数据
        /// <summary>
        /// 获取产线配置列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuLineConfig)]
        public Result<GetLineConfigListResponse> GetLineList(GetLineConfigListRequest request)
        {
            return LineConfigBusiness.GetInstance.GetLineList(request: request);
        }
        #endregion

        #region 状态变更
        /// <summary>
        /// 状态变更
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuLineConfig)]
        public Result ChangeLineStatus(ChangeStatusRequest request)
        {
            return LineConfigBusiness.GetInstance.ChangeStatus(request: request, userId: Identity.CMSUser.ID, userName: Identity.CMSUser.Name);
        }
        #endregion

        /// <summary>
        /// 保存产线配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuLineConfig)]
        public Result SavePrintProgram(SavePrintProgramRequest request)
        {
            return LineConfigBusiness.GetInstance.SavePrintProgram(request: request, userId: Identity.CMSUser.ID, userName: Identity.CMSUser.Name);
        }

        /// <summary>
        /// 保存车间配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuLineConfig)]
        public Result SaveWorkShopConfig(SaveWorkShopRequest request)
        {
            return LineConfigBusiness.GetInstance.SaveWorkShopConfig(request: request, userId: Identity.CMSUser.ID, userName: Identity.CMSUser.Name);
        }

        /// <summary>
        /// 获取车间配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuLineConfig)]
        public Result<GetWorkShopConfigModel> GetWorkShopConfig(GetWorkShopConfigRequest request)
        {
            return LineConfigBusiness.GetInstance.GetWorkShopConfig(request: request);
        }


        #region 打印机相关

        /// <summary>
        /// 获取产线打印机配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuLineConfig)]
        public Result<List<GetPrinterModel>> GetPrinters(GetPrinterRequest request)
        {
            return PrinterBusiness.GetInstance.GetPrinters(request);
        }

        /// <summary>
        /// 保存产线打印机信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuLineConfig)]
        public Result SavePrinter(SavePrinterRequest request)
        {
            return PrinterBusiness.GetInstance.SavePrinter(request, CurrentCMSUser);
        }
        #endregion
    }
}