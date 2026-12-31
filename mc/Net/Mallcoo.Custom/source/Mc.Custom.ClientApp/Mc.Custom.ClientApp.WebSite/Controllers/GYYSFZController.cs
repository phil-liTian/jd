using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 贵阳云上方舟
    /// </summary>
    public class GYYSFZController : BaseController
    {
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> IbdbotsQRLogin()
        {
            long uid = await GetUID();
            if (uid > 0)
            {
                var userInfo = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
                {
                    MallID = MallID,
                    UID = uid
                });
                if (userInfo.Code == 1)
                {
                    ViewBag.Mobile = userInfo.Data.Mobile;
                    var vipFlag = "1";
                    var mallCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                    {
                        MallID = MallID,
                        UserID = uid,
                        IsCardDegree = false,
                        ISRealBonus = false
                    });
                    if (mallCard.Code == 1)
                    {
                        if (mallCard.Data != null && !string.IsNullOrEmpty(mallCard.Data.CardNo))
                        {
                            vipFlag = "0";
                        }
                    }
                    ViewBag.VipFlag = vipFlag;
                    return View();
                }
            }
            return RedirectLogin();
        }

    }
}