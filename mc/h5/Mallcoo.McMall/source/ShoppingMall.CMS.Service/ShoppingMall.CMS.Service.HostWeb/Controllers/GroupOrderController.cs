using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity;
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
            return GroupOrderBusiness.GetInstance.Search(request);
        }

        /// <summary>
        /// 拼团订单导出
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.GOrderExport)]
        [CheckUltraVires]
        public async Task<Result> GOrderExport(GroupOrderSearch search)
        {
            return await GroupOrderBusiness.GetInstance.GOrderExport(search, this.CurrentCMSUser, Core.WebConfig.Export_MaxCount, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey);
        }
    }
}