using ShoppingMall.CMS.Business.Custom;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
namespace ShoppingMall.CMS.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 敬酒送祝福活动
    /// </summary>
    public class WineBlessActivityController : BaseApiController
    {
        /// <summary>
        /// 获取酒局活动列表分页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.BlessActList)]
        [HttpPost]
        public PageResult<List<GetWineBlessActModel>> GetPageList(GetWineBlessActListRequest request)
        {
            return WineBlessActivityBusiness.GetInstance.GetWineBlessActList(request);
        }

        /// <summary>
        /// 获取下一期的活动期数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.BlessActList)]
        [HttpPost]
        public Result<string> GetNextActConfigRoundNo(GetActConfigRoundNoRequest request)
        {
            return WineBlessActivityBusiness.GetInstance.GetNextActConfigRoundNo(request);
        }

        /// <summary>
        /// 保存活动期数配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.BLessActSetting)]
        [HttpPost]
        public Result<WineBlessActConfigModel> UpdateActConfig(UpdateActConfigRequest request)
        {
            return WineBlessActivityBusiness.GetInstance.UpdateActConfig(request, CurrentCMSUser);
        }

        /// <summary>
        /// 获取送祝福活动配置列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.BLessActSetting)]
        [HttpPost]
        public Result<List<WineBlessActConfigModel>> GetActConfigList(GetWineBlessActConfigListRequest request)
        {
            return WineBlessActivityBusiness.GetInstance.GetWineBlessActConfigList(request);
        }

        /// <summary>
        /// 获取祝福详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.BlessActList)]
        [HttpPost]
        public PageResult<List<WineBlessDetailModel>> GetWineBlessDetail(GetWineBlessDetailRequest request)
        {
            return WineBlessActivityBusiness.GetInstance.GetWineBlessDetail(request);
        }

        /// <summary>
        /// 获取祝福得券数量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.BlessActList)]
        [HttpPost]
        public Result<WineBlessCouponDetail> GetWineBlessCouponDetail(GetWineBlessCouponDetailRequest request)
        {
            return WineBlessActivityBusiness.GetInstance.GetWineBlessCouponDetail(request);
        }

        /// <summary>
        /// 导出Excel
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.BlessActListExport)]
        public async Task<Result> ExportExcel(GetWineBlessActListRequest request)
        {
            return await WineBlessActivityBusiness.GetInstance.ExportExcel(request, Core.WebConfig.Export_MaxCount, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey, this.CurrentCMSUser);
        }

        /// <summary>
        /// 更新祝福语模板库
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.BLessActSetting)]
        public Result UpdateWineBlessContentTemp(UpdateWineBlessContentTempRequest request)
        {
            return WineBlessActivityBusiness.GetInstance.UpdateWineBlessContentTemp(request, this.CurrentCMSUser);
        }
    }
}