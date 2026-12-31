using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class YouZanController : BaseController
    {
        #region 有赞
        public async Task<ActionResult> YouZan(string callbackUrl)
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
            return Redirect(callbackUrl);
        }
        #endregion

        #region test
        public ActionResult Test()
        {
            return View();
        }
        #endregion
    }
}