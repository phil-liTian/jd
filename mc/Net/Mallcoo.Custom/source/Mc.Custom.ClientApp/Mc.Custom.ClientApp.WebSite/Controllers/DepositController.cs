using Mc.Custom.ClientApp.Service.ContractModel.Deposit;
using System;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class DepositController : BaseController
    {
        //我的储蓄卡
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult MyDeposit(long? ShareUID)
        {
            ViewBag.ShareUID = ShareUID;
            //ViewBag.NoWeixinJS = true;
            return View();
        }
        /// <summary>
        /// 充值页面
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> Recharge(long? ShareUID)
        {
            if (ShareUID.HasValue)
            {
                var mallcard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    UserID = ShareUID.Value,
                    MallID = MallID
                });
                if(mallcard.Code==1&& mallcard.Data != null&&!string.IsNullOrEmpty(mallcard.Data.Mobile))
                {
                    int index = 0;
                    string tempMobile = mallcard.Data.Mobile.Substring(0,3);
                    while (index <= 3)
                    {
                        tempMobile+= "*";
                        index++;
                    }
                    tempMobile+= mallcard.Data.Mobile.Substring(7);
                    ViewBag.SharePhone = tempMobile;
                }
            }
            ViewBag.ShareUID = ShareUID;
            return View();
        }
        //开通储蓄卡、修改信息
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> CardInfo()
        {
            //if ((await GetUID()) == 0)
            //{
            //    return RedirectLogin();
            //}
            ViewBag.MallID = MallID;
            var info = await Mc.Custom.Client.APIClient.GetInstance.GetDepositMemberInfoAsync(new DepositRequest() { MallID = MallID });
            if (info.Data != null)
            {
                return View(info.Data);
            }
            return View(new DepositMemberInfoModel());
        }

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]
        public ActionResult SharePoster()
        {
            return View();
        }

        //储蓄卡订单列表
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> PayList()
        {
            //if ((await GetUID()) == 0)
            //{
            //    return RedirectLogin();
            //}
            return View();
        }

        /// <summary>
        /// 储值记录
        /// </summary>
        /// <returns></returns>
        ///
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> StoredList()
        {
            //if ((await GetUID()) == 0)
            //{
            //    return RedirectLogin();
            //}
            return View();
        }

        //储蓄卡消费列表
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> ExpenseList()
        {
            //if ((await GetUID()) == 0)
            //{
            //    return RedirectLogin();
            //}
            return View();
        }

        //修改密码
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> EditPwd()
        {
            //if ((await GetUID()) == 0)
            //{
            //    return RedirectLogin();
            //}
            return View();
        }

        //开通储蓄卡、修改信息
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> PayResult()
        {
            return View();
        }
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> EditResult()
        {
            return View();
        }

        public bool SetModelValue(string FieldName, string Value, object obj)
        {
            try
            {
                Type Ts = obj.GetType();
                object v = Convert.ChangeType(Value, Ts.GetProperty(FieldName).PropertyType);
                Ts.GetProperty(FieldName).SetValue(obj, v, null);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}