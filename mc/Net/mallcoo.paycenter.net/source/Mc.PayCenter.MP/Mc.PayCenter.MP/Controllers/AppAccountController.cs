using Mc.MPUserIdentity.Enum;
using Mc.PayCenter.Entity.App;
using Mc.PayCenter.Enum;
using Mc.PayCenter.MP.Filters;
using Mc.PayCenter.MP.Util;
using Mc.PayCenter.Service;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.MP.Controllers
{
    [CheckPermission(PayCenterPermissionList.AppAccountEdit)]
    public class AppAccountController : BaseController
    {
        private AppAccountService _service = AppAccountService.Instance;

        static SPMallService _mallService = GlobalAppContext.ServiceProvider.GetRequiredService<SPMallService>();

        public ActionResult List()
        {
            return View();
        }

        public async Task<ActionResult> ListView(int id, string name, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            int skip = (pageIndex - 1) * pageSize;
            var responseResult = await _service.GetList(id, name, skip: skip, limit: pageSize);
            var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, responseResult.Item2, jsFunc + "({0})");
            var list = responseResult.Item1;
            ViewBag.pager = pager;
            ViewBag.List = list;

            return View();
        }

        public async Task<ActionResult> AppAccountEdit(int id)
        {
            ViewBag.Title = "新增";

            if (id > 0)
            {
                ViewBag.appAccountModel = await _service.GetById(id);
                ViewBag.Title = "编辑";
            }

            if (Identity.CMSUser.IdentityType == CMSUserType.InnerUser)
                ViewBag.MallList = _mallService.GetAll();
            else
                ViewBag.MallList = _mallService.GetMallListByIDList(Identity.CMSUser.MallIDList);

            return View();
        }

        [HttpPost]
        public async Task<JsonResult> Delete(int id)
        {
            long count = await _service.Delete(id,Identity.CMSUser.ID, Identity.CMSUser.Name);
            if (count > 0)
            {
                return Json(new { Code = Enum.Code.Success, Message = Enum.Code.Success.Description() });
            }
            else
            {
                return Json(new { Code = Enum.Code.Failure, Message = "删除失败" });
            }
        }

        [HttpPost]
        public async Task<JsonResult> PostAppAccountEdit(AppAccount appAccount, bool isEdit)
        {
            appAccount.UpdateUserId = Identity.CMSUser.ID;
            appAccount.UpdateUserName = Identity.CMSUser.Name;
            appAccount.UpdateTime = DateTime.Now;
            if (isEdit)
            {
                
                await _service.Edit(appAccount);
            }
            else
            {
                if (await _service.IsAppAccountExists(appAccount.ID))
                {
                    return Json(new { Code = Enum.Code.AppAccountRepeat, Message = Enum.Code.AppAccountRepeat.Description() });
                }
                await _service.Add(appAccount);
            }

            return Json(new { Code = Enum.Code.Success, Message = Enum.Code.Success.Description() });
        }
    }
}