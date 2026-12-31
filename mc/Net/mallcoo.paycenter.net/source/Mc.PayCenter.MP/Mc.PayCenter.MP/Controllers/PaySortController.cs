using Mc.PayCenter.Enum;
using Mc.PayCenter.Service;
using Mc.PayCenter.Service.PayAccountConfig;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.MP.Controllers
{
    public class PaySortController : BaseController
    {
        static PaySortService _service = GlobalAppContext.ServiceProvider.GetRequiredService<PaySortService>();
        static PayChannelService _payChannelService = new PayChannelService();
        public ActionResult List(long mallID)
        {
            ViewBag.MallID = mallID;
            return View();
        }

        // GET: PaySort
        public async Task<ActionResult> ListView(long mallID)
        {
            var paySortModel = await _service.GetAsyncByMallId(mallID);

            return View(paySortModel);
        }

        [HttpPost]
        public async Task<JsonResult> UpdateSort(long mallId, int groupId, int sort)
        {
            try
            {
                var paySortModel = await _service.GetAsyncByMallId(mallId);
                if (paySortModel != null)
                {
                    var group = paySortModel.GroupSorts.FirstOrDefault(x => x.ID == groupId);
                    if (group == null)
                        return Json(new { Code = Enum.Code.Failure, Message = "该记录不存在" });
                    var oldSort = group.Sort;
                    var newSort = oldSort+sort;
                    foreach (var groupSort in paySortModel.GroupSorts)
                    {
                        if (groupSort.ID == group.ID)
                            groupSort.Sort = newSort;
                        else if (groupSort.Sort == newSort)
                            groupSort.Sort = oldSort;
                    }
                    await _service.Edit(paySortModel);
                    return Json(new { Code = Enum.Code.Success, Message = Enum.Code.Success.Description() });
                }
                else
                {
                    return Json(new { Code = Enum.Code.Failure, Message = "该记录不存在" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { Code = Enum.Code.Failure, Message = ex.ToString() });
            }
        }

    }
}