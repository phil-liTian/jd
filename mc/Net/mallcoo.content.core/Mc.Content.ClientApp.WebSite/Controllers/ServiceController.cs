using Mc.ClientUser.Service.ContractModel;
using Mc.Content.Client;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Content.ClientApp.WebSite.Controllers
{
    public class ServiceController : BaseController
    {
        public async Task<ActionResult> List()
        {
            return View();
        }

        public async Task<ActionResult> Detail()
        {
            return View();
        }
    }
}