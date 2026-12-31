using Microsoft.AspNetCore.Mvc;

namespace Mc.Park.ClientApp.WebSite.Controllers
{
    public class MessageController : BaseController
    {
        public async Task<ActionResult> Message()
        {
            //停车场列表
            var parkList = await Client.APIClient.GetInstance.GetParkListAsync(new Service.ContractModel.GetParkListRequest() { MallID = MallID });
            ViewBag.parkCount = parkList.Data.Count;

            return View();
        }
    }
}