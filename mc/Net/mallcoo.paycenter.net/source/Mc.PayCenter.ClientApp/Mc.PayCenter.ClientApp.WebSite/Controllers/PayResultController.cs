using Mc.PayCenter.Client;
using Mc.PayCenter.Protocol;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ClientApp.WebSite.Controllers
{
    public class PayResultController : BaseController
    {
        // GET: PayCallback
        public async Task<ActionResult> Index(string id)
        {
            PayResultModel model = new PayResultModel();
            model.OrderId = id;
            model.MallId = MallID;
            if (!string.IsNullOrEmpty(id))
            {
                try
                {
                    var res = await PayService.Instance.OrderQueryAsync(new Protocol.OrderQueryRequest() { OrderNo = id });
                    if (res != null && res.Data != null)
                    {
                        model.HasOrder = true;
                        if (res.Code == (int)PayCenter.Enum.ResponseCode.Success)
                        {
                            model.OrderState = res.Data.PayOrderState;
                            model.DetailUrl = res.Data.ReturnUrl;
                        }
                    }
                }
                catch { }
            }
            return View("Index", model);
        }
        /// <summary>
        /// 支付宝wap
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> Alipaywap(string orderId)
        {
            return await Index(orderId);
        }

        public ActionResult Alipay()
        {
            return View("Index");
        }
        public async Task<ActionResult> PaPay(string mercOrderNo)
        {
            var order = await PayService.Instance.OrderQueryAsync(new OrderQueryRequest {OrderNo = mercOrderNo});
            if (!string.IsNullOrEmpty(order?.Data?.ReturnUrl))
                return Redirect(order.Data.ReturnUrl);
            return RedirectToAction("index", new {id = mercOrderNo});
        }
        public async Task<ActionResult> PaPayCancel(string id)
        {
            return await PaPay(id);
        }
    }

    public class PayResultModel
    {
        public long MallId { get; set; }

        public string OrderId { get; set; }

        public string DetailUrl { get; set; }

        public Enum.PayState OrderState { get; set; }

        public bool HasOrder { get; set; }
    }
}