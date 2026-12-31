using Mc.CardVoucher.ContractModel.DTO.Lapp;
using Mc.CardVoucher.Service.Client;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.ClientApp.WebSite.Filters;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Mc.CardVoucher.Enum;
using System.Drawing.Imaging;
using Mc.Mobile.WebSite.Util.Filters;
using Mc.CardVoucher.ContractModel;

namespace Mc.Mall.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 券相关控制器
    /// </summary>
    [CheckLogin]
    public class CouponController : BaseController
    {
        #region Page

        /// <summary>
        /// 券包页面
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            return Redirect(WebConfig.MyCoupon + MallID);
        }

        /// <summary>
        /// 历史券页面
        /// </summary>
        /// <returns></returns>
        public ActionResult HistoryCoupon()
        {
            return View();
        }

        /// <summary>
        /// 券分类页面
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> CouponType(int type = 1)
        {
            ViewBag.Title = ((CardVoucher.Enum.CardVoucherType)type).Description();
            ViewBag.Data = JsonConvert.SerializeObject(await GetCouponByType_api(type, 0, 10));

            return View();
        }

        #region 券详情页面

        /// <summary>
        /// 券详情页面
        /// </summary>
        /// <param name="couponID">券详情ID</param>
        /// <returns></returns>
        public async Task<ActionResult> Details(long couponID)
        {
            return Redirect(WebConfig.MyCoupon + MallID + "/MyCoupon/Details?couponID=" + couponID);

            //var couponinfo = new CardVoucher.ContractModel.Response<Mc.CardVoucher.ContractModel.DTO.Lapp.CouponInfoModel>();

            //var uid = await GetUID();
            //if (uid == 0)
            //{
            //    return RedirectToAction("index", "Error", new { msg = "用户信息不存在" });
            //}

            //try
            //{
            //    couponinfo = await APIClient.GetInstance.GetMallByUser_Lapp(MallID, uid, couponID);
            //    if (couponinfo.Code != CardVoucher.Enum.Code.Success || couponinfo.Data == null)
            //    {
            //        return RedirectToAction("index", "Error", new { msg = "数据不存在" });
            //    }
            //}
            //catch (Exception ex)
            //{
            //    return RedirectToAction("index", "Error", new { msg = "获取券信息失败【" + ex.ToString() + "】" });
            //}

            ////如果是第三方券码，则在生成和展示的VCode中去掉前面两位
            //if (couponinfo.Data.ShowType == CouponShowType.ThirdPartyBarCode)
            //{
            //    couponinfo.Data.VCode = couponinfo.Data.VCode.Substring(2);
            //}

            //string BarCodeUrl = string.Format("/service/CreateBarCode?code={0}&w={1}&h={2}", couponinfo.Data.VCode, 460, 152);
            //string QrCodeUrl = string.Format("/service/CreateQrCode?code={0}&w={1}&h={2}", HttpUtility.UrlEncode(Mc.Web.Util.Common.WyDesEncrypt(couponinfo.Data.VCode, WebConfig.PwdKey)), 288, 288);

            //string desc = string.Empty;
            //switch (couponinfo.Data.Type)
            //{
            //    case CardVoucherType.DiscountCoupon:
            //        desc = string.Format("凭此券消费打{0}折", couponinfo.Data.DiscountAmount.ToString());
            //        break;
            //    case CardVoucherType.ParkingTicket:
            //        if (couponinfo.Data.InsteadTime == 0)
            //        {
            //            desc = string.Format("凭此券可以抵用停车费{0}元", couponinfo.Data.InsteadMoney.ToString());
            //        }
            //        else
            //        {
            //            desc = string.Format("凭此券可以免费停车{0}分钟;", couponinfo.Data.InsteadTime.ToString());
            //        }
            //        break;
            //    case CardVoucherType.Vouchers:
            //        if (couponinfo.Data.Deductible == 0 || !couponinfo.Data.Deductible.HasValue)
            //        {
            //            desc = string.Format("价值{0}元代金券一张", couponinfo.Data.ReduceMoney.ToString());
            //        }
            //        else
            //        {
            //            desc = string.Format("价值{0}元代金券一张，满{1}元可以使用", couponinfo.Data.ReduceMoney.ToString(), couponinfo.Data.Deductible.ToString());
            //        }
            //        break;
            //    case CardVoucherType.ExchangeVoucher:
            //        desc = couponinfo.Data.ExchangeInfo;
            //        break;
            //    case CardVoucherType.Coupon:
            //        desc = couponinfo.Data.YouHuiInfo;
            //        break;
            //    default:
            //        desc = couponinfo.Data.Desc;
            //        break;
            //}

            //var typeName = couponinfo.Data.Type.Description().Substring(0, 1);
            //typeName = typeName == "优" ? "惠" : typeName;

            //var model = new Models.CouponInfoModel()
            //{
            //    ID = couponinfo.Data.ID,
            //    TypeID = (int)couponinfo.Data.Type,
            //    TypeName = typeName,
            //    Name = couponinfo.Data.Name,
            //    Subtitle = couponinfo.Data.Subtitle,
            //    ValidityPeriod = couponinfo.Data.EnableTime.ToString("yyyy.MM.dd") + "-" + couponinfo.Data.OverdueTime.ToString("yyyy.MM.dd"),
            //    OverdueTime = couponinfo.Data.OverdueTime.ToString("yyyy.MM.dd HH:mm:ss"),
            //    OperatorTime = couponinfo.Data.OperatorTime.ToString("yyyy.MM.dd HH:mm:ss"),
            //    Desc = desc,
            //    PartTime = GetPartTime(couponinfo.Data.PartTimeList, couponinfo.Data.DPTList),
            //    ConsumerHotline = couponinfo.Data.ConsumerHotline,
            //    UseDesc = couponinfo.Data.UseDesc,
            //    UseState = (int)couponinfo.Data.UseState,
            //    IsPwdForVerify = couponinfo.Data.IsPwdForVerify,
            //    VCode = couponinfo.Data.VCode,
            //    SplitVCode = Mc.Web.Util.StringUtility.SplitVRCode(couponinfo.Data.VCode, 4),
            //    Verification = (int)couponinfo.Data.Verification,
            //    imgUrl = (couponinfo.Data.ShowType == CouponShowType.QRCode ? QrCodeUrl : BarCodeUrl),
            //    cvrID = couponinfo.Data.CardVoucherRuleID
            //};

            //ViewBag.JsonData = JsonConvert.SerializeObject(model);
            //ViewBag.Data = model;

            //return View();
        }

        #endregion

        #region 发券页面

        /// <summary>
        /// 发券页面
        /// </summary>
        /// <returns></returns>
        [CheckLogin]
        public async Task<ActionResult> SendCoupon(string id, int type = 1)
        {
            //跳转到卡券项目中的地址
            return Redirect(string.Format("{0}{1}//SendCoupon/Send?id={2}&type={3}", WebConfig.MyCoupon, MallID, id, type));

            var result = new Response<GetCardVoucherRuleBySCIIDModel>();

            try
            {
                var param = new GetCardVoucherRuleBySCIIDParam();
                param.SCIID = id;
                param.Type = type;
                result = await APIClient.GetInstance.GetCardVoucherRuleBySCIID(param);

                if (result.Code == CardVoucher.Enum.Code.ParameterError)
                {
                    return RedirectToAction("index", "Error", new { msg = "数据不存在" });
                }

                if (result.Code == CardVoucher.Enum.Code.DataError)
                {
                    return RedirectToAction("index", "Error", new { msg = result.Message });
                }

                if (result.Code == CardVoucher.Enum.Code.CouponReceive)
                {
                    return RedirectToAction("index", "Error", new { msg = "亲，这张券已经被领取过了哦", hn = "提示" });
                }
            }
            catch (Exception ex)
            {
                return RedirectToAction("index", "Error", new { msg = "获取券信息失败" });
            }

            ViewBag.JsonData = JsonConvert.SerializeObject(result.Data);
            ViewBag.Data = result.Data;

            return View();
        }

        #endregion

        #endregion

        #region 方法

        #region 获取用户手机号码是否通过验证

        /// <summary>
        /// 获取用户手机号码是否通过验证
        /// </summary>
        /// <returns></returns>
        private async Task<bool> GetMobileNumberAuth(long mallID = 0)
        {
            var uid = await GetUID();
            mallID = mallID == 0 ? MallID : mallID;
            var data = await ClientUser.Service.Client.APIClient.GetInstance.GetAuthStatusByOauthIDAsync(new ClientUser.Service.ContractModel.GetAuthStatusByOauthIDRequest() { MallID = mallID, UserID = uid });
            if (data.Code == 1)
            {
                return data.Data == ClientUser.Enum.AuthStatus.Authenticated ? true : false;
            }
            return false;
        }

        #endregion

        #region 获取时段

        /// <summary>
        /// 获取时段
        /// </summary>
        /// <param name="PartTimeList">每周可用时段</param>
        /// <param name="DPTList">每日可用时段</param>
        /// <returns></returns>
        private string GetPartTime(List<int> PartTimeList, List<DailyPartTime> DPTList)
        {
            string msg = string.Empty;

            if (PartTimeList.Count == 7 && PartTimeList.Contains(1) && PartTimeList.Contains(2) && PartTimeList.Contains(3) && PartTimeList.Contains(4) && PartTimeList.Contains(5) && PartTimeList.Contains(6) && PartTimeList.Contains(7))
            {
                msg = "周一至周日";
            }

            if (PartTimeList.Count == 6 && PartTimeList.Contains(1) && PartTimeList.Contains(2) && PartTimeList.Contains(3) && PartTimeList.Contains(4) && PartTimeList.Contains(5) && PartTimeList.Contains(6))
            {
                msg = "周一至周六";
            }

            if (PartTimeList.Count == 5 && PartTimeList.Contains(1) && PartTimeList.Contains(2) && PartTimeList.Contains(3) && PartTimeList.Contains(4) && PartTimeList.Contains(5))
            {
                msg = "周一至周五";
            }

            if (PartTimeList.Count == 4 && PartTimeList.Contains(1) && PartTimeList.Contains(2) && PartTimeList.Contains(3) && PartTimeList.Contains(4))
            {
                msg = "周一至周四";
            }


            if (PartTimeList.Count == 3 && PartTimeList.Contains(1) && PartTimeList.Contains(2) && PartTimeList.Contains(3))
            {
                msg = "周一至周三";
            }

            if (DPTList.Count > 0 && !string.IsNullOrEmpty(msg))
            {
                foreach (var item in DPTList.FindAll(x => x.Week == 1))
                {
                    msg += string.Format("  {0}:{1} - {2}:{3}、", TimeConvertToZero(item.TimeBegin.Hours), TimeConvertToZero(item.TimeBegin.Minutes), TimeConvertToZero(item.TimeEnd.Hours), TimeConvertToZero(item.TimeEnd.Minutes));
                }
                return msg.Substring(0, msg.Length - 1);
            }

            if (!string.IsNullOrEmpty(msg))
            {
                return msg;
            }

            string PartTime = "";
            int week = 0;

            if (PartTimeList.Contains(1))
            {
                PartTime += PartTime == "" ? "周一" : "、周一";
                week = 1;
            }
            if (PartTimeList.Contains(2))
            {
                PartTime += PartTime == "" ? "周二" : "、周二";
                week = 2;
            }
            if (PartTimeList.Contains(3))
            {
                PartTime += PartTime == "" ? "周三" : "、周三";
                week = 3;
            }
            if (PartTimeList.Contains(4))
            {
                PartTime += PartTime == "" ? "周四" : "、周四";
                week = 4;
            }
            if (PartTimeList.Contains(5))
            {
                PartTime += PartTime == "" ? "周五" : "、周五";
                week = 5;
            }
            if (PartTimeList.Contains(6))
            {
                PartTime += PartTime == "" ? "周六" : "、周六";
                week = 6;
            }
            if (PartTimeList.Contains(7))
            {
                PartTime += PartTime == "" ? "周日" : "、周日";
                week = 7;
            }

            if (DPTList.Count > 0)
            {
                foreach (var item in DPTList.FindAll(x => x.Week == week))
                {
                    PartTime += string.Format("  {0}:{1} - {2}:{3}、", TimeConvertToZero(item.TimeBegin.Hours), TimeConvertToZero(item.TimeBegin.Minutes), TimeConvertToZero(item.TimeEnd.Hours), TimeConvertToZero(item.TimeEnd.Minutes));
                }
                PartTime = PartTime.Substring(0, PartTime.Length - 1);
            }

            return PartTime;
        }

        /// <summary>
        /// 转换
        /// </summary>
        /// <param name="tiem"></param>
        /// <returns></returns>
        private string TimeConvertToZero(int tiem)
        {
            return tiem == 0 ? "00" : tiem.ToString();
        }

        #endregion

        #endregion

        #region API

        /// <summary>
        /// 获取分类下的券
        /// </summary>
        /// <param name="type">券分类</param>
        /// <param name="minID">当前页最小ID[因为是倒序](首页则填写0)</param>
        /// <param name="pageSize">每页显示的数量</param>
        /// <returns></returns>
        private async Task<ResponseModel<Tuple<List<Mc.CardVoucher.ContractModel.DTO.Lapp.CouponInfoModel>, long>>> GetCouponByType_api(int type, long minID, int pageSize)
        {
            var uid = await GetUID();
            CouponSearchCriteriaRequest cscr = new CouponSearchCriteriaRequest();
            cscr.MallID = MallID;
            cscr.UserID = uid;
            cscr.Type = (CardVoucher.Enum.CardVoucherType)type;
            cscr.UseState = CardVoucher.Enum.UseCouponState.Normal;
            cscr.State = CardVoucher.Enum.State.Normal;
            cscr.PageSize = pageSize;
            cscr.MinID = minID;
            ResponseModel<Tuple<List<Mc.CardVoucher.ContractModel.DTO.Lapp.CouponInfoModel>, long>> rm = new ResponseModel<Tuple<List<Mc.CardVoucher.ContractModel.DTO.Lapp.CouponInfoModel>, long>>();
            try
            {
                //查询非即将到期的券
                var data = await APIClient.GetInstance.GetUserCouponByMallList_Lapp(cscr);
                rm.Code = data.Code == CardVoucher.Enum.Code.Failure ? 0 : (int)data.Code;
                rm.Message = data.Message;
                rm.Data = data.Data;
            }
            catch (Exception ex)
            {
                rm.Code = 0;
                rm.Message = "失败";
                rm.Data = null;
            }

            return rm;
        }

        /// <summary>
        /// 检查手机号码是否通过验证
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckLogin]
        public async Task<JsonResult> CheckMobileAuth(long mid)
        {
            var result = new ResponseModel<bool>();
            result.Code = (int)Code.CodeEnum.Success;
            result.Message = Code.CodeEnum.Success.Description();
            result.Data = await GetMobileNumberAuth(mid);
            return Json(result);
        }

        #endregion
    }
}