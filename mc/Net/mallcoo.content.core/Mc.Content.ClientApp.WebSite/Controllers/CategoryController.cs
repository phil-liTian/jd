using Mc.Content.ClientApp.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Content.ClientApp.WebSite.Controllers
{
    public class CategoryController : BaseController
    {
        public async Task<ActionResult> List(long? pid)
        {
            var res = await Mc.Content.Client.APIClient.GetInstance.GetRootCategory(new CategoryDetailRequest { MallID = MallID });
            if (res.Code == 1)
            {
                if (!pid.HasValue || pid.Value == res.Data.ID)
                    ViewBag.Title = res.Data.Title;
            }
            return View();
        }
    }
}