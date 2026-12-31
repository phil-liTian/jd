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
    public class CommentController : BaseController
    {
        public async Task<ActionResult> Add()
        {
            return View();
        }

        public async Task<ActionResult> Detail()
        {
            var uid = await GetUID();
            if (uid > 0)
            {
                var userReq = new UserGetRequest() { MallID = MallID, UID = uid };
                var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(userReq);
                var user = userRes.Data;
                ViewBag.NickName = user.NickName;
            }
            return View();
        }
    }
}