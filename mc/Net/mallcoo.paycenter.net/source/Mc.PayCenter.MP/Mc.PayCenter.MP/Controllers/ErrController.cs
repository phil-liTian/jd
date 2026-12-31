using Mc.PayCenter.Repository;
using Mc.PayCenter.Service;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace Mc.PayCenter.MP.Controllers
{
    public class ErrController : Controller
    {
        static ManualRefundService _service = GlobalAppContext.ServiceProvider.GetRequiredService<ManualRefundService>();

        // GET: Err
        public ActionResult Error(string msg)
        {
            if (string.IsNullOrEmpty(msg))
            {
                ViewBag.Message = "您没有该权限";
            }
            else
            {
                ViewBag.Message = msg;
            }

            return View();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<ActionResult> ReRefundFromSystem(string[] ids)
        {
            try
            {
                if (ids == null || !ids.Any())
                    return Json(new { Code = -1, Message = "请选择需要重新退款的订单" });
                var sb = new StringBuilder();
                foreach (var id in ids)
                {
                    try
                    {
                        var result = await _service.ReRefund(id, 0, "系统");
                        var msg = string.IsNullOrEmpty(result) ? "处理成功" : result;
                        sb.Append($"<p>{id}:{msg}</p>");
                    }
                    catch (Exception ex)
                    {
                        sb.Append($"<p>{id}:{ex.Message}</p>");
                    }
                }

                return Json(new { Code = 1, Message = sb.ToString() });
            }
            catch (Exception ex)
            {
                return Json(new { Code = -1, Message = ex.Message });
            }
        }
    }
}