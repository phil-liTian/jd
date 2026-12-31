using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 拼团订单
    /// </summary>
    public class GroupOrderController : BaseApiController
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        [CheckPermission(PermissionType.GroupOrderList)]
        [HttpPost]
        [CheckUltraVires]
        public Result<GroupOrderDomain> GetList(GroupOrderSearch request)
        {
            return GroupOrderBusiness.GetInstance.Search(request, this.CurrentCMSUser);
        }

        /// <summary>
        /// 拼团订单导出
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.GOrderExport)]
        [CheckUltraVires]
        [HttpPost]
        public async Task<Result> GOrderExport(GroupOrderSearch search)
        {
            return await GroupOrderBusiness.GetInstance.GOrderExport(search, this.CurrentCMSUser, Core.WebConfig.Export_MaxCount, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey);
        }


        /// <summary>
        /// 获取列表
        /// </summary>
        [CheckPermission(PermissionType.PCL_OperateTool)]
        [HttpPost]
        [CheckUltraViresPCL]
        public Result<GroupOrderDomain> GetListForPCL(GroupOrderSearch request)
        {
            return GroupOrderBusiness.GetInstance.Search(request, this.CurrentCMSUser);
        }

        /// <summary>
        /// 拼团订单导出
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.PCL_OperateTool)]
        [CheckUltraViresPCL]
        [HttpPost]
        public async Task<Result> PCLGOrderExport(GroupOrderSearch search)
        {
            return await GroupOrderBusiness.GetInstance.GOrderExport(search, this.CurrentCMSUser, Core.WebConfig.Export_MaxCount, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey);
        }

        #region 集团层

        /// <summary>
        /// 获取列表
        /// </summary>
        [HttpPost]
        [CheckUltraViresGroup]
        public Result<GroupOrderDomain> GetListForGroup(GroupOrderSearch request)
        {
            return GroupOrderBusiness.GetInstance.Search(request, this.CurrentCMSUser);
        }

        #endregion

    }
}