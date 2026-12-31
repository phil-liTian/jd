using Mc.Content.MP.WebSite.Controllers;
using Mc.Content.MP.WebSite.Filters;
using Mc.Content.MP.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Mc.Content.MP.Repository.Survey;
using System.Threading.Tasks;
using Mc.Content.Entity.Survey;
using Newtonsoft.Json;
using Mc.Survey.Business;
using Microsoft.AspNetCore.Mvc;
using Mc.Content.Entity;

namespace Mc.Content.MP.WebSite.Areas.Survey.Controllers
{
    [Area("Survey")]
    public class AccountController : BaseController
    {
        private AccountRepo accountRepo => RepositoryContainer.Resolve<AccountRepo>();

        [CheckPermission(PermissionList.SurveyAccount)]
        //[Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCSurvey")]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "XTSCOMS")]
        public async Task<ActionResult> Index(long mallId)
        {
            ViewBag.ShowNotice = true;
            var account = await accountRepo.GetAsync(mallId);
            if (account != null)
            {
                return View(account);
            }
            return View();
        }

        [CheckPermission(PermissionList.SurveyAccount)]
        //[Mallcoo.PMS.Client.CheckMaint(prodCode: "YYSCSurvey")]
        [Mallcoo.PMS.Client.CheckMaint(prodCode: "XTSCOMS")]
        public async Task<ActionResult> Create(Account account)
        {
            account.Creator = Identity.CMSUser.Name;
            account.CreatorID = Identity.CMSUser.ID;

            if (await accountRepo.IsExist(account.UserName))
            {
                return Json(new { success = false, err = "用户名已经存在" });
            }
            await accountRepo.Add(account);
            Mc.Survey.Business.Util.GetResult(WenJuanInterface.Login(account.UserName, account.Email));
            return Json(new { success = true });
        }


    }
}