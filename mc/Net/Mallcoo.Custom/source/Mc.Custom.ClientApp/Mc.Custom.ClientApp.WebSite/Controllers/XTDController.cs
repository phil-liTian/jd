using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class XTDController : BaseController
    {

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult Home()
        {
            return View();
        }

        /// <summary>
        /// 选择项目
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> MyOrderType()
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
            ViewBag.MallId = MallID;

            return View();
        }

        #region 首页
        /// <summary>
        /// 商城列表
        /// </summary>
        /// <returns></returns>
        public ActionResult MallList()
        {
            return View();
        }

        /// <summary>
        /// 首页头部登录及状态插条
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult HomeTop()
        {
            return View();
        }
        /// <summary>
        /// 首页任务插条
        /// </summary>
        /// <returns></returns>
        public ActionResult HomeTask()
        {
            return View();
        }
        /// <summary>
        /// 首页活动列表插条
        /// </summary>
        /// <returns></returns>
        public ActionResult HomeActivityList()
        {
            return View();
        }
        /// <summary>
        /// 首页竖屏banner
        /// </summary>
        /// <returns></returns>
        public ActionResult HomeBanner()
        {
            return View();
        }
        #endregion

        #region 个人中心
        /// <summary>
        /// 个人中心头部组件
        /// </summary>
        /// <returns></returns>
        public ActionResult CenterTop()
        {
            return View();
        }
        public ActionResult XCXCenterTop()
        {
            return View();
        }
        #endregion

        #region 会员权益
        /// <summary>
        /// 会员权益列表页
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> Rights()
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
            return View();
        }
        /// <summary>
        /// 会员权益详情页
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult RightsDetail()
        {

            return View();
        }
        #endregion

        #region 车场
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult ParkList()
        {
            return View();
        }

        /// <summary>
        /// 停车场景聚合页
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult Parking()
        {
            return View();
        }

        #endregion

        #region 意见反馈
        /// <summary>
        /// 意见反馈入口页
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult FeedbackEntry()
        {
            return View();
        }

        /// <summary>
        /// 意见反馈 常见问题
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult FAQ()
        {
            return View();
        }
        #endregion

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult TuanList()
        {
            return View();
        }


        #region 积分商城
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult GiftList()
        {
            return View();
        }
        #endregion

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> QR()
        {
            var uid = await GetUID();
            //if (uid == 0)
            //{
            //    return RedirectLogin();
            //}
            //var res = await Mc.OPService.Client.APIClient.GetInstance.GetPerQrCodeForMallAsync(new OPService.ContractModel.MPConfigRequest()
            //{
            //    MallID = MallID
            //});

            //if (res != null && res.Code == Mc.OPService.Code.CodeEnum.Success && res.Data != null)
            //{
            //    ViewBag.WeiXinQR = res.Data;
            //}
            ViewBag.UID = uid;
            return View();
        }


        #region 业主认证功能

        /// <summary>
        /// 业主认证
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult OwnerValidate()
        {
            return View();
        }

        /// <summary>
        /// 认证成功
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult ValidateSucceed()
        {
            return View();
        }

        /// <summary>
        /// 认证失败
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult ValidateFailed(string house)
        {
            ViewBag.House = house;
            return View();
        }

        /// <summary>
        /// 勋章列表页
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> Medals()
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
            return View("MedalsV2");
            ////return View();
        }
        /// <summary>
        /// 勋章详情页
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult MedalDetail()
        {
            return View();
        }


        #endregion

        #region 活动优惠列表
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult ActivityList()
        {
            return View();
        }

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult OfferList()
        {
            return View();
        }
        #endregion

        #region 做任务
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> QuestList()
        {
            var uid = await GetUID();
            if (uid == 0)
            {
                return RedirectLogin();
            }
            ViewBag.UID = uid;
            return View();
        }
        #endregion


        #region 停车券定制页面
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult ParkCoupon()
        {
            return View();
        }
        #endregion

        #region 邀请
        /// <summary>
        /// 邀请
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> Invite()
        {
            var uid = await GetUID();
            if (uid == 0)
            {
                return RedirectLogin();
            }
            ViewBag.UID = uid;
            return View();
        }
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> InvitedHistory()
        {
            var uid = await GetUID();
            if (uid == 0)
            {
                return RedirectLogin();
            }
            ViewBag.UID = uid;
            return View();
        }
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> InviteRewardList()
        {
            var uid = await GetUID();
            if (uid == 0)
            {
                return RedirectLogin();
            }
            ViewBag.UID = uid;
            return View();
        }
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> InviteEntrance()
        {
            var uid = await GetUID();
            ViewBag.UID = uid;
            return View();
        }
        #endregion

        #region 权益联盟
        /// <summary>
        /// 权益联盟首页
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult Union()
        {
            return View();
        }

        /// <summary>
        /// 东航积分兑礼
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> CeAirBonus()
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
            return View();
        }

        /// <summary>
        /// 兑换结果页面
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult CeAirResult()
        {
            return View();
        }

        /// <summary>
        /// 外币兑换 foreign currency exchange
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult FCExchange()
        {
            return View();
        }
        #endregion

        #region 空白登陆页
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult BlankLand(string DeviceNo)
        {
            ViewBag.DeviceNo = DeviceNo;
            return View();
        }

        #endregion

        #region 大屏登录页
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult ScanLogin()
        {
            return View();
        }
        #endregion

        #region 智能客服嵌入页
        /// <summary>
        /// 企点客服
        /// </summary>
        /// <returns></returns>
        public ActionResult QiDianCustomService()
        {
            return View();
        }
        #endregion
    }
}