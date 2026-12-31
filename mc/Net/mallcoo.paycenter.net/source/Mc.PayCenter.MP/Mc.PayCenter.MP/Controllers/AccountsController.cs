using Mc.PayCenter.MP.Models.AccountConfig;
using Mc.PayCenter.MP.Util;
using Mc.PayCenter.Repository;
using Mc.PayCenter.Service.PayAccountConfig;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.MP.Controllers
{
    public class AccountsController : BaseController
    {
        PayAccountService _service = GlobalAppContext.ServiceProvider.GetRequiredService<PayAccountService>();


        // GET: Accounts
        public ActionResult PopList(long mallId)
        {
            ViewBag.mallId = mallId;
            return View();
        }
        public async Task<ActionResult> PopListView(ShopPayAccountSearchModel model, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            var tupleItem = await _service.GetPopList(model.MallId, model.ShopName, model.AccountType,model.ApplyMentStatus, pageIndex, pageSize);
            var list = tupleItem.Item1;
            ViewBag.list = list;
            ViewBag.pager = new Pager().GetJumperForAjax(pageIndex, pageSize, tupleItem.Item2, jsFunc + "({0})");
            return View();
        }
    }
}