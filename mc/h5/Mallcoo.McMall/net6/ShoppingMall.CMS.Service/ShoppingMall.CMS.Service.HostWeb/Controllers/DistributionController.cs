using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Distribution;
using ShoppingMall.CMS.Service.HostWeb.Core;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Distribution;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 分销活动
    /// </summary>
    public class DistributionController : BaseApiController
    {
        /// <summary>
        /// 获取分销活动列表
        /// </summary>
        [CheckPermission(PermissionType.DistributionActivityList)]
        [HttpPost]
        [CheckUltraVires]
        public Result<List<DActivityModel>, long> GetList(DActivityListRequest request)
        {
            return DistributionBusiness.GetInstance.GetList(request);
        }

        /// <summary>
        /// 获取分销活动基础信息
        /// </summary>
        [CheckPermission(PermissionType.DistributionActivityEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result<DistributionActivity> GetDetail(DisBaseRequest request)
        {
            return DistributionBusiness.GetInstance.GetDetail(request);
        }

        /// <summary>
        /// 获取分销活动内容列表
        /// </summary>
        [CheckPermission(PermissionType.DistributionActivityEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result<List<DItemModel>> GetDItemList(DItemListRequest request)
        {
            return DistributionBusiness.GetInstance.GetDItemList(request);
        }

        /// <summary>
        /// 获取商品规格信息
        /// </summary>
        [CheckPermission(PermissionType.DistributionActivityEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result<GetDisProductSpecDomain> GetProductAndSpecList(GetDisProductSpecRequest request)
        {
            return DistributionBusiness.GetInstance.GetProductAndSpecList(request);
        }

        /// <summary>
        /// 保存拼团活动
        /// </summary>
        [CheckPermission(PermissionType.DistributionActivityEdit)]
        [HttpPost]
        public Result Save(DActivitySaveRequest entity)
        {
            var hasVires = CheckLoginUtil.CheckCurrentUserHasMallPermission(mallID: Convert.ToInt64(entity?.Activity?.MallID ?? 0));
            if (!hasVires)
            {
                return Result.Error(CodeEnum.Error, "无权限");
            }
            return DistributionBusiness.GetInstance.Save(entity, this.ToUser());
        }

        #region 上线、下线、删除操作

        /// <summary>
        /// 上线
        /// </summary>
        [CheckPermission(PermissionType.DistributionActivityEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result Online(DisBaseRequest request)
        {
            return DistributionBusiness.GetInstance.Online(request, CurrentUID, CurrentUName);
        }

        /// <summary>
        /// 下线
        /// </summary>
        [CheckPermission(PermissionType.DistributionActivityEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result OffLine(DisBaseRequest request)
        {
            return DistributionBusiness.GetInstance.Offline(request, CurrentUID, CurrentUName);
        }

        /// <summary>
        /// 删除
        /// </summary>
        [CheckPermission(PermissionType.DistributionActivityEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result Delete(DisBaseRequest request)
        {
            return DistributionBusiness.GetInstance.Delete(request, CurrentUID, CurrentUName);
        }

        #endregion

        /// <summary>
        /// 活动导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DistributionActivityEdit)]
        [CheckUltraVires]
        public async Task<Result> Export(DActivityListRequest request) {
            return await DistributionBusiness.GetInstance.Export(request, this.CurrentCMSUser, Core.WebConfig.Export_MaxCount, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey);
        }

        /// <summary>
        /// 查询分销配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DistributionActivityEdit)]
        [CheckUltraVires]
        public Result<DistributionConfig> GetDistributionConfig(GetDistributionConfigRequest request)
        {
            return DistributionBusiness.GetInstance.GetDistributionConfig(request);
        }

        /// <summary>
        /// 编辑分销配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DistributionActivityEdit)]
        [CheckUltraVires]
        public Result EditDistributionConfig(DisConfigEditRequest request)
        {
            return DistributionBusiness.GetInstance.EditDistributionConfig(request, this.ToUser());
        }
    }
}