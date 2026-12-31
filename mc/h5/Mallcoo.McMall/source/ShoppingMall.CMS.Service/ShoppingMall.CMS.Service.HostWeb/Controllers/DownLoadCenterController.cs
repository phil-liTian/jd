using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.Business.DownLoad;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Core;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Http;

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
        public Result<DownLoadDomin> Search(DownLoadReqeust search)
        {
            return DownLoadBusiness.GetInstance.Search(search, this.CurrentCMSUser);
        }


        /// <summary>
        /// 获取下载文件信息
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [CheckPermission(PermissionType.DownLoadCenter)]
        public Result<DownLoadItem> GetData(long id)
        {
            return DownLoadBusiness.GetInstance.GetOne(id, this.CurrentCMSUser);
        }
    }
}
