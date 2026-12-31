using Mc.Mobile.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Park.ClientApp.WebSite.Controllers
{
    [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID(10, false)]
    public class BindCarController : BaseController
    {
        public async Task<ActionResult> BindCarManage(long pid)
        {
            var verSionNumber = await Client.APIClient.GetInstance.GetVerSionNumberAsync(new Service.ContractModel.GetVerSionRequest() { MallID = MallID });
            if (verSionNumber.Data.VerSion == Enum.VerSionNumber.VerSion_3)
            {
                string url = WebConfig.SiteDomain_Park_WebSite.Replace("/a/park/", "/a/parking/") + MallID + "/BindCar/BindCarManage?pid=" + pid;
                return Redirect(url);
            }
            //var bindCarManageInfo = await Client.APIClient.GetInstance.GetBindCarManageInfoAsync(new Service.ContractModel.BindCarManageInfoRequest() { MallID = MallID, ParkID = pid });
            //ViewBag.Data = Newtonsoft.Json.JsonConvert.SerializeObject(bindCarManageInfo, setting);
            ViewBag.UID = await GetUID();
            
            return View();
        }

        public async Task<ActionResult> AddBindCar(long pid)
        {
            string openId = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
            var data = await Client.APIClient.GetInstance.GetCommonPlateListAsync(new Service.ContractModel.CommonPlateListRequest() { MallID = MallID, ParkID = pid, OpenId = openId });
            ViewBag.Data = Newtonsoft.Json.JsonConvert.SerializeObject(data, setting);

            return View();
        }

        public async Task<ActionResult> UserDeductionTypes(long pid)
        {
            var userDeductionTypes = await Client.APIClient.GetInstance.GetUserDeductionTypesAsync(new Service.ContractModel.GetUserAuthInfoRequest() { MallID = MallID });
            var offlineDeductionTypes = await Client.APIClient.GetInstance.GetOfflineDeductionTypesAsync(new Service.ContractModel.OfflineDeductionTypesRequest() { ParkID = pid });

            if (offlineDeductionTypes.Data != null)
            {
                ViewBag.offlineDeductionTypes = offlineDeductionTypes.Data.OfflineDeductionTypes;
                ViewBag.deduContent = offlineDeductionTypes.Data.DeduContent;
            }
            if (userDeductionTypes.Data != null)
            {
                ViewBag.userDeductionTypes = userDeductionTypes.Data.AllowDeductionTypes;
            }

            return View();
        }

        public ActionResult BindCarSuccess()
        {
            return View();
        }

        public async Task<ActionResult> BindPayer(long pid, string plateno)
        {
            var agreementQuery = new Service.ContractModel.AgreementQueryResponse();
            var parkAuthConfig = await Client.APIClient.GetInstance.GetParkAuthConfigAsync(new Service.ContractModel.ParkAuthConfigRequest() { MallID = MallID, ParkID = pid });
            if (parkAuthConfig.Data.AuthChannels.Contains(Enum.AuthChannel.AliPay))
            {
                agreementQuery = await Client.APIClient.GetInstance.GetAgreementQueryAsync(new Service.ContractModel.AgreementQueryRequest() { mallID = MallID, car_number = plateno });
            }
            if (parkAuthConfig.Data.AuthChannels.Contains(Enum.AuthChannel.WeiXinPay))
            {

            }

            ViewBag.parkAuthConfig = Newtonsoft.Json.JsonConvert.SerializeObject(parkAuthConfig, setting);
            ViewBag.agreementQuery = Newtonsoft.Json.JsonConvert.SerializeObject(agreementQuery, setting);

            return View();
        }


        public async Task<ActionResult> BindCarManageEdit(long pid, string plateno)
        {
            var parkAuthConfig = await Client.APIClient.GetInstance.GetParkAuthConfigAsync(new Service.ContractModel.ParkAuthConfigRequest() { MallID = MallID, ParkID = pid });
            var agreementQuery = await Client.APIClient.GetInstance.GetAgreementQueryAsync(new Service.ContractModel.AgreementQueryRequest() { mallID = MallID, car_number = plateno });
            ViewBag.Data = Newtonsoft.Json.JsonConvert.SerializeObject(parkAuthConfig, setting);
            ViewBag.agreementQuery = Newtonsoft.Json.JsonConvert.SerializeObject(agreementQuery, setting);

            return View();
        }
    }
}