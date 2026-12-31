using System.Drawing.Imaging;
using System.Drawing;
using Mallcoo.PMS.Client;
using Mc.Custom.MP.Models.Lease;
using Mc.Invite.MP.Areas.OAM.Controllers;
using Mc.Invite.MP.WebSite.Filters;
using Mc.Invite.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Mc.Custom.MP.Areas.OAM.Controllers
{
    /// <summary>
    /// 猫管家 控制器
    /// </summary>
    [CheckPermission(PermissionList.Lease)]
    [CheckMaint("YYSClease")]
    public class LeaseController : BaseOAController
    {

        private readonly HttpClient _httpClient;

        public LeaseController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("LeaseCustomService");
        }

        public IActionResult Index()
        {
            return View();
        }
        public ActionResult OrdersList()
        {
            return View();
        }

        [HttpPost]
        public async Task<object> CustomAPI([FromBody] CustomMPRequest request)
        {
            var data = request.Data as dynamic;
            data.Updator = Identity.CMSUser.Updator;
            data.UpdatorID = Identity.CMSUser.UpdatorID;
            request.Data = data;
            var requestContent = new StringContent(JsonConvert.SerializeObject(request.Data), 
                    System.Text.Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"leaseOA/{request.Action}", requestContent);
            var responseStr = await response.Content.ReadAsStringAsync();
            switch (request.Action)
            {
                case "LeaseConfig":
                    var config = JsonConvert.DeserializeObject<ReceiveResponse<LeaseConfigModel>>(responseStr);
                    return config;
                case "GetPayLeaseItemInfo":
                    var payLease = JsonConvert.DeserializeObject<ReceiveResponse<PayLeaseItemInfoModel>>(responseStr);
                    return payLease;
                case "GetOrderList":
                    var order = JsonConvert.DeserializeObject<ReceiveResponse<List<LeaseOrderModel>>>(responseStr);
                    return order;
                case "LeaseItem":
                    var item = JsonConvert.DeserializeObject<ReceiveResponse>(responseStr);
                    return item;
                case "CheckLeaseItem":
                    var check = JsonConvert.DeserializeObject<ReceiveResponse<GetCheckLeaseItemModel>>(responseStr);
                    return check;
                case "RetryRemand":
                    var remand = JsonConvert.DeserializeObject<ReceiveResponse>(responseStr);
                    return remand;
                case "GetStockAddresses":
                    var address = JsonConvert.DeserializeObject<ReceiveResponse<GetStockAddressesModel>>(responseStr);
                    return address;
                case "RemandItem":
                    var remandItem = JsonConvert.DeserializeObject<ReceiveResponse>(responseStr);
                    return remandItem;
                default:
                    return JsonConvert.DeserializeObject(responseStr);
            }
        }
    }
}
