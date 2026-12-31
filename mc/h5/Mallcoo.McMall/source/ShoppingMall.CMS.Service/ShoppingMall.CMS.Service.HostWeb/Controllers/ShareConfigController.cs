using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Entity.Other;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{

    /// <summary>
    /// 邀请好友分享配置
    /// </summary>
    public class ShareConfigController : BaseApiController
    {

        /// <summary>
        /// 保存配置
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        [HttpPost]
        public Result Save(ShareConfig config) {
            return ShareConfigBusiness.GetInstance.Save(config,CurrentCMSUser);
        }

        /// <summary>
        /// 获取邀请好友配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public Result<ShareConfig> Get(long mallId) {
            return ShareConfigBusiness.GetInstance.GetInfo(mallId);
        }
    }
}
