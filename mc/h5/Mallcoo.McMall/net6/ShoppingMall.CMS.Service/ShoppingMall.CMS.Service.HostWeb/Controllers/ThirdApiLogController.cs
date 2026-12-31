using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 第三方接口日志
    /// </summary>
    public class ThirdApiLogController : BaseApiController
    {

        /// <summary>
        /// 获取第三方接口日志记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.PCL_OperateTool)]
        public PageResult<List<ThirdApiLogDTO>> GetList(ThidApiLogRequest request)
        {
            return ThirdApiLogBusiness.GetInstance.GetList(request);
        }
    }
}
