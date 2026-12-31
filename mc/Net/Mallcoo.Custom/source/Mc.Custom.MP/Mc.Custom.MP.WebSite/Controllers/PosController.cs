using Mc.Custom.MP.WebSite.Filters;
using Mc.Custom.MP.WebSite.Util;
using Mc.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.MP.WebSite.Controllers
{
    public class PosController : BaseController
    {
        /// <summary>
        /// 客服台积分
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.CsTicketBonusEdit)]
        public async Task<ActionResult> CsTicketBonusEdit()
        {
            var currentuser = "";
            ViewBag.currentuser = !string.IsNullOrEmpty(currentuser) ? currentuser : Identity.CMSUser.Name;

            ViewBag.mallID = Identity.MallID;
            return View();
        }

        /// <summary>
        /// 客服台积分 - 跨域访问用户中心MP接口
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="cardNoMobile"></param>
        /// <param name="postData"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.CsTicketBonusEdit)]

        public async Task<ActionResult> DoCsTicketBonusEdit(long userID, string cardNoMobile, string postData)
        {
            //try
            //{
            //    var requestString = $"userID={userID}&cardNoMobile={cardNoMobile}&postData={HttpUtility.UrlEncode(postData)}";
            //    string host = WebConfig.SiteDomain_User;
            //    if (!host.ToLower().StartsWith("http"))
            //    {
            //        host = Request.Url.Scheme + "://" + host;
            //    }
            //    string url = host + "Pos/DoCsTicketBonusEdit";


            //    string result;
            //    System.Net.WebRequest webRequest = System.Net.HttpWebRequest.Create(url);
            //    webRequest.Method = "POST";
            //    webRequest.Timeout = 3000;
            //    webRequest.ContentType = "application/x-www-form-urlencoded";
            //    webRequest.Headers.Add("cookie", Request.Headers.Get("cookie"));
            //    using (var requestStream = await webRequest.GetRequestStreamAsync())
            //    {
            //        byte[] requestBytes = Encoding.UTF8.GetBytes(requestString);
            //        await requestStream.WriteAsync(requestBytes, 0, requestBytes.Length);
            //    }
            //    var webResponse = await webRequest.GetResponseAsync();
            //    using (var responseStream = (webResponse).GetResponseStream())
            //    {
            //        using (var reader = new System.IO.StreamReader(responseStream))
            //        {

            //            result = await reader.ReadToEndAsync();
            //        }
            //    }
            //    return Content(result, "application/json");
            //}
            //catch (Exception ex)
            //{
            //    return Json(new { success = false, err = "积分操作失败", exmsg = ex.Message, ex = ex.StackTrace });
            //}
            bool flag = false;
            string msg = string.Empty;

            try
            {
                if (!string.IsNullOrEmpty(postData))
                {
                    var model = JsonConvert.DeserializeObject<Models.Pos.CsTicketBonus>(postData, settings);
                    if (model.SerialNo.Length!= 6)
                    {
                        return Json(new { success = false, err = "交易流水号必须为6位！" });
                    }
                    var mallcardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                    {
                        MallID = model.MallID,
                        CardNO = cardNoMobile,
                    });
                    if (mallcardRes.Code != 1)
                    {
                        mallcardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                        {
                            MallID = model.MallID,
                            Mobile = cardNoMobile,
                        });
                    }
                    if (mallcardRes.Code != 1)
                    {
                        return Json(new { success = false, err = "该会员卡号/手机号不存在" });
                    }
                    var mallCard = mallcardRes.Data;
                    //var model = JsonConvert.DeserializeObject<BonusHistoryUser>(postData, settings);
                    if (mallCard == null)
                    {
                        return Json(new { success = false, err = "该会员卡号/手机号不存在" });
                    }

                    if (model != null && model.TradeTime.HasValue && DateTime.Now < model.TradeTime.Value)
                    {
                        return Json(new { success = flag, err = "消费时间不能大于当前时间" });
                    }

                    //判断有效期
                    int day = 7;
                    var consumeConfig = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeConfigAsync(new ClientUser.Service.ContractModel.GetConsumeConfigRequest()
                    {
                        MallID = model.MallID
                    });
                    if (consumeConfig.Code == 1)
                    {
                        //判断是否在有效期内
                        day = consumeConfig.Data.ConsumeDay;
                    }

                    var csTicketRes = await Mc.Consume.Service.Client.APIClient.GetInstance.ModifyCsTicketBonusAsync(new Consume.Service.ContractModel.ModifyCsTicketBonusRequest()
                    {
                        MallID = model.MallID,
                        UserID = mallCard.UID,
                        Amount = model.Amount,
                        ApproverID = Identity.CMSUser.ID,
                        Approver = Identity.CMSUser.Name,
                        DeviceID = model.DeviceID,
                        PayType = model.PayType,
                        SerialNo = model.SerialNo,
                        ShopID = model.ShopID.Value,
                        CsTicketPhoto = model.CsTicketPhoto,
                        TradeTime = model.TradeTime.Value,
                        Desc = model.Desc,
                        CsTicketPhotoList = model.CsTicketPhotoList,
                        ConsumePayList = ModelConverter.ConvertObject<List<Models.Pos.CsTicketBonus.ConsumePayModel>, List<Mc.Consume.Service.ContractModel.ConsumePayDModel>>(model.ConsumePayList),
                        ConsumePromotionList = ModelConverter.ConvertObject<List<Models.Pos.CsTicketBonus.ConsumePromotionModel>, List<Mc.Consume.Service.ContractModel.ConsumePromotionDModel>>(model.ConsumePromotionList),
                        OrderTotalAmount = model.OrderTotalAmount,
                        PromotionTotalAmount = model.PromotionTotalAmount,
                        CsTicketBonusSource = ClientUser.Enum.CsTicketBonusSource.MallProjectCustomized,
                    });

                    if (csTicketRes.Code != 1)
                    {
                        return Json(new { success = false, err = csTicketRes.Message });
                    }

                    return Json(new { success = true });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag });
        }
    }
}