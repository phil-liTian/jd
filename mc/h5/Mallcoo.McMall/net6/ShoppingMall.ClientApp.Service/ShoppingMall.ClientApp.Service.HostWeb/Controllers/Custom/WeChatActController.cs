using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ClientApp.Service.Custom;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using ShoppingMall.ClientApp.ServiceModel;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 加企微送券活动
    /// </summary>
    [Route("[controller]/[action]")]
    public class WeChatActController : BaseApiController
    {

        /// <summary>
        /// 推送奖励 (url 上需拼接统一的mallid参数)
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public ResponseModel PushAward() {
            return WeChatActService.GetInstance.PushAward(MallID, UID);
        }


        /// <summary>
        /// 京东外呼推送奖励 (url 上需拼接统一的mallid参数)
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public ResponseModel PushAwardForJD() {
            return WeChatActService.GetInstance.PushAwardForJD(MallID, UID);
        }
    }
}
