using Mc.OpenPlatform.Client.Auth.Filters;
using Mc.OpenPlatform.Client.Auth.Models.DTO;
using Mc.OpenPlatform.Client.Auth.Util;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Mc.OpenPlatform.Client.Auth.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class OpenAuthController : Controller
    {
        /// <summary>
        /// 获取基础信息
        /// </summary>
        /// <returns></returns>
        public Authority GetBasicInfo()
        {
            object configValue = ViewData[nameof(WebConfig.BasicInfo)] ;
            if (configValue == null)
            {
                return null;
            }
            var config = (Authority)configValue;
            if (config == null)
            {
                return null;
            }

            return config;
        }

    }
}
