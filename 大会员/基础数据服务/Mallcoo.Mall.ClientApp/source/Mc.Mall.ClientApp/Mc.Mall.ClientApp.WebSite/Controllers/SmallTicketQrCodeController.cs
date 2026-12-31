using Mc.Coupon.API.ContractModel;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mobile.WebSite.Util.Filters;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Mall.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 小票二维码
    /// </summary>
    public class SmallTicketQrCodeController: BaseController
    {
        #region service
        //private PQRTCodeService pqrtSer = new PQRTCodeService();
        #endregion

        #region 使用小票二维码

        /// <summary>
        /// 使用小票二维码 - 领取积分
        /// </summary>
        /// <param name="id">小票二维码明细ID</param>
        /// <returns></returns>
        public async Task<ActionResult> PlusBonus(string id)
        {
            var result = await Plus(Enum.JumpType.GetPointsPage, id);
            if (result.Item1 != null)
            {
                return result.Item1;
            }
            ViewBag.Data = result.Item2;
            ViewBag.ID = id;
            return View();
        }

        /// <summary>
        /// 使用小票二维码 - 领取抽奖机会
        /// </summary>
        /// <param name="id">小票二维码明细ID</param>
        /// <returns></returns>
        public async Task<ActionResult> PlusLotteryChance(string id)
        {
            var isLogin = IsLogin() ? 1 : 0;
            ViewBag.IsLoginIn = isLogin;
            var result = await Plus(Enum.JumpType.Lottery, id);
            if (result.Item1 != null)
            {
                return result.Item1;
            }
            ViewBag.Data = result.Item2;
            ViewBag.ID = id;
            return View();
        }

        /// <summary>
        /// 根据类别获取其对应的小票二维码详细信息
        /// </summary>
        /// <param name="jumpType"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        private async Task<Tuple<RedirectResult, string>> Plus(Enum.JumpType jumpType, string id)
        {
            RedirectResult rResult = null;
            //var request = new GetSTQRCodeInfoParam()
            //{
            //    ID = id,
            //    MallID = MallID,
            //    JumpType = jumpType
            //};
            
            //var response = await pqrtSer.GetSTQrCodeInfo(request);

            var request = new Mall.Service.ContractModel.GetSTQRCodeInfoParam()
            {
                ID=id,
                MallID=MallID,
                JumpType= jumpType
            };
            try
            {
                await Mc.Mall.Client.APIClient.GetInstance.GetSTQrCodeInfo(request: request);
            }catch(Exception ex)
            {
                ;
            }
            var response = await Mc.Mall.Client.APIClient.GetInstance.GetSTQrCodeInfo(request: request);

            if (response.Code != 1)
            {
                #region 不同类别的错误关键字提示
                string errMsg = string.Empty;
                switch (jumpType)
                {
                    case Enum.JumpType.Lottery:
                        errMsg = "机会";
                        break;
                    case Enum.JumpType.GetPointsPage:
                        errMsg = "积分";
                        break;
                }
                #endregion
                if (response.Code == 613)
                {
                    rResult = GotoError(string.Format("数据不存在或{0}已被别人领取", errMsg));
                }
                else if (response.Code == 617)
                {
                    rResult = GotoError(string.Format("{0}已过有效期，无法领取", errMsg));
                }
            }
            var responseStr = Newtonsoft.Json.JsonConvert.SerializeObject(response);
            Tuple<RedirectResult, string> tup = new Tuple<RedirectResult, string>(rResult, responseStr);
            return tup;
        }

        #endregion

        #region 发券页面

        /// <summary>
        /// 发券页面
        /// </summary>
        /// <returns></returns>
        [CheckLogin]
        public async Task<ActionResult> Send(string id, int type = 1,string __mnp_homeUrl = "",string __mnp_version = "")
        {
           
            try
            {
                //var pqrtParam = new GetPQRTCodeCouponInfoBySTQCID();
                //pqrtParam.STQCID = id;

                //var result =await pqrtSer.GetCardVoucherRuleBySCIID(pqrtParam);

                var request = new Mall.Service.ContractModel.GetPQRTCodeCouponInfoBySTQCID()
                {
                    STQCID=id
                };
                var callbackUrl = Mobile.WebSite.Util.BasicWebConfig.SiteDomain_Home + MallID;

                callbackUrl = System.Net.WebUtility.UrlEncode(callbackUrl);

                if (!string.IsNullOrEmpty(__mnp_homeUrl))
                {
                    callbackUrl += $"&__mnp_homeUrl={System.Net.WebUtility.UrlEncode(__mnp_homeUrl)}";                  
                }
                if (!string.IsNullOrEmpty(__mnp_version))
                {
                    callbackUrl += $"&__mnp_version={System.Net.WebUtility.UrlEncode(__mnp_version)}";
                }

                var result = await Mc.Mall.Client.APIClient.GetInstance.GetCardVoucherRuleBySCIID(request: request);

                if (result.Code == 0)
                {
                    return GotoError("数据不存在", callbackUrl);
                }

                if (result.Code == 3)
                {
                    return GotoError(result.Message, callbackUrl);
                }

                if (result.Code == 638)
                {
                    return GotoError("亲，这张券已经被领取过了哦", callbackUrl);
                }
                ViewBag.JsonData = JsonConvert.SerializeObject(result.Data);
                ViewBag.Data = result.Data;
            }
            catch (Exception ex)
            {
                return GotoError("获取券信息失败");
            }
            return View();
        }

        #endregion

    }
}