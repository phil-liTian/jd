using ShoppingMall.CMS.Business.XGCoupon;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Api.Pgae;
using ShoppingMall.CMS.BusinessModel.XGCoupon;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity.XGCoupon;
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
    /// <summary>
    /// 西瓜券
    /// </summary>
    public class XGCouponPutInController : BaseApiController
    {

        /// <summary>
        /// 获取西瓜券投放列表
        /// </summary>
        /// <param name="page"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(permission: PermissionType.PCL_OperateTool)]
        public Page<XGCouponPutIn> GetList(GetXGCouponPutInRequest request)
        {
            return XGCouponBusiness.GetInstance.GetList(request);
        }

        /// <summary>
        /// 导出券码
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(permission: PermissionType.PCL_OperateTool)]
        public async Task<Result> Export(long id)
        {
            return await XGCouponBusiness.GetInstance.Export(id, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey, this.CurrentCMSUser);
        }

        /// <summary>
        /// 确认投放
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(permission: PermissionType.PCL_OperateTool)]
        public Result ConfirmPutIn(long id)
        {
            return XGCouponBusiness.GetInstance.Confirm(id, CurrentCMSUser);
        }
    }
}
