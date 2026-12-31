using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.Gift.ClientApp.Service;
using Mc.Gift.ClientApp.ContractModel;
using Mc.Gift.Entity;
using Microsoft.AspNetCore.Mvc;
using Mc.Mobile.API.Util.Controllers;

namespace Mc.Gift.Service.API.Controllers
{
    public class TestController : BaseApiController
    {
        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }


        [HttpGet]
        public string InvokeV2(string  str)
        {
            return str;
        }
    }
}
