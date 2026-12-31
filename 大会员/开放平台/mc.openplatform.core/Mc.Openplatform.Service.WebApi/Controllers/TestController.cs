using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.Service.WebApi.Controllers
{
    public class TestController : Controller
    {
        /// <summary>
        /// 测试项目是否正常
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }
    }
}
