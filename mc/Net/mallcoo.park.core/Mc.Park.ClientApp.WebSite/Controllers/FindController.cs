using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Park.ClientApp.WebSite.Controllers
{
    public class FindController : BaseController
    {
        /// <summary>
        /// 寻车
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> FindCar()
        {
            //停车场列表
            var parkList = await Client.APIClient.GetInstance.GetParkListAsync(new Service.ContractModel.GetParkListRequest() { MallID = MallID });

            ViewBag.park = Newtonsoft.Json.JsonConvert.SerializeObject(parkList.Data[0], setting);

            return View();
        }
    }
}