using Mc.Common.Cache;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class TestController : Controller
    {

        [HttpGet]
        public async Task<ContentResult> Invoke()
        {
            var cnf =  await CommonCache.Instance.GetAsync(30008, CommonCache.CommonCacheEnum.ProjectID);
            await CommonCache.Instance.DeleteAsync(30008, CommonCache.CommonCacheEnum.ProjectID);
            return Content("OK,"+ cnf);
        }
    }
}