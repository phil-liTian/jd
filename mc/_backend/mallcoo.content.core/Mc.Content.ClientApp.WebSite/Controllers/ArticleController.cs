using Mc.ClientUser.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Content.ClientApp.WebSite.Controllers
{
    public class ArticleController : BaseController
    {
        public async Task<ActionResult> List()
        {
            return View();
        }

        public async Task<ActionResult> Detail(long id, int ispreview = 0)
        {
            var uid = await GetUID();
            if (uid > 0)
            {
                var userReq = new UserGetRequest() { MallID = MallID, UID = uid };
                var userRes =await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(userReq);

                if (userRes.Code == 1)
                    ViewBag.NickName = userRes.Data.NickName;
            }

            var detailResult = await Mc.Content.Client.APIClient.GetInstance.GetArticleDetail(new Service.ContractModel.ArticleDetailRequest { ispreview = ispreview, ID = id, IR = 0, MallID = MallID });
            if (detailResult.Code == 1 && detailResult.Data.IsOuterLink)
            {
                return Redirect(detailResult.Data.OuterLinkUrl);
            }
            return View();
        }
    }
}