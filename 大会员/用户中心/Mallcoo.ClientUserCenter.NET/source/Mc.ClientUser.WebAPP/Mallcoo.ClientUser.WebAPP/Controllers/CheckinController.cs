using Mc.ClientUser.WebAPP.Filters;
using Mc.Mobile.WebSite.Util.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.WebAPP.Controllers
{
    public class CheckinController : BaseController
    {
        /// <summary>
        /// 签到详情
        /// </summary>
        /// <returns></returns>
        [CheckLogin(businessSourceID: "10")]
        [CheckHadCard(businessSourceID: "10")]
        [CheckHadCardForALi(businessSourceID: "10")]
        public async Task<ActionResult> Detail()
        {
            var request = new Service.ContractModel.IsOpenCheckInRequest
            {
                MallID = MallID
            };
            var res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetIsOpenCheckInAsync(request);
            bool isOpenCheckIn = false;
            if (res != null && res.Data != null)
            {
                isOpenCheckIn = res.Data.IsOpenCheckIn;
                if (!res.Data.IsOpenCheckIn)
                {
                    return View("NotOpenCheckTip");
                }
            }

            return View();
        }

        /// <summary>
        /// 签到规则
        /// </summary>
        /// <returns></returns>
        [CheckLogin(businessSourceID: "10")]
        [CheckHadCard(businessSourceID: "10")]
        [CheckHadCardForALi(businessSourceID: "10")]
        public ActionResult Rule()
        {
            return View();
        }

        [CheckLogin]
        public ActionResult NotOpenCheckTip()
        {
            return View();
        }
    }
}