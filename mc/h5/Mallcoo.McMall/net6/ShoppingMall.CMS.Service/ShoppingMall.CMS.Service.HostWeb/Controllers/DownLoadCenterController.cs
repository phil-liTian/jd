using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business.DownLoad;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    ///  下载中心
    /// </summary>
    public class DownLoadCenterController : BaseApiController
    {
        /// <summary>
        /// 下载中心列表
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.DownLoadCenter)]
        [HttpPost]
        [CheckUltraVires]
        public Result<DownLoadDomin> Search(DownLoadReqeust search)
        {
            return DownLoadBusiness.GetInstance.Search(search, this.CurrentCMSUser);
        }

        /// <summary>
        /// 下载中心列表
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.DownLoadCenter)]
        [HttpPost]
        [CheckUltraViresGroup]
        public Result<DownLoadDomin> SearchForGroup(DownLoadReqeust search)
        {
            return DownLoadBusiness.GetInstance.Search(search, this.CurrentCMSUser);
        }

        /// <summary>
        /// 获取下载文件信息
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [CheckPermission(PermissionType.DownLoadCenter)]
        public Result<DownLoadItem> GetData([FromRouteAndQuery] long id)
        {
            return DownLoadBusiness.GetInstance.GetOne(id, this.CurrentCMSUser);
        }
    }
}
