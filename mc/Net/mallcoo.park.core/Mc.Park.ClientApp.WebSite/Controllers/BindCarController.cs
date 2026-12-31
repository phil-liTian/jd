using Mc.Mobile.WebSite.Util;
using Mc.Mobile.WebSite.Util.Filters;
using Mc.Park.ClientApp.WebSite.Filters;
using Mc.Park.Service.ContractModel;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Mc.Park.ClientApp.WebSite.Util;

namespace Mc.Park.ClientApp.WebSite.Controllers
{
    public class BindCarController : BaseController
    {
        /// <summary>
        /// 车辆管理
        /// </summary>
        /// <param name="pid"></param>
        /// <returns></returns>
        [IsLogin(Order = 6)]
        [ThirdPlatformAuthID(Order = 7)]
        [WXOCheck(Order = 5)]
        public async Task<ActionResult> BindCarManage(long pid = 0,string code="")
        {
            long uidItem = await GetUID();
            if(uidItem == 0)
            {
                if(!(DataSource == Mall.Enum.DataSource.Android || DataSource == Mall.Enum.DataSource.IOS))
                {
                    string LoginUrl = string.Empty;
                    if ((MallID == 10070 || MallID == 10570 || MallID == 10571) && WebConfig.SiteDomain_Park_WebSite.IndexOf("m-t") < 0) {
                         LoginUrl = $"{WebConfig.SiteDomain_Park_WebSite}{MallID}/data/index?act={HttpUtility.UrlEncode(WebConfig.SiteDomain_Park_WebSite + Request.GetRawUrl())}";
                    } else {
                        LoginUrl = $"{SiteCommon.GetLoginUrl(MallID)}{HttpUtility.UrlEncode(WebConfig.SiteDomain_Park_WebSite + Request.GetRawUrl())}";
                    }
                    if (!string.IsNullOrWhiteSpace(LoginUrl))
                    {
                        Response.Redirect(LoginUrl);
                        return View();
                    }
                }
                else
                {
                    ViewBag.UID = 0;
                    ViewBag.code = "";
                    ViewBag.openid = "";
                    ViewBag.parkid = 0;
                    return View();
                }
            }

            ViewBag.UID = uidItem;
            if (pid == 0)//pid只用于生成底部菜单所用
            {
                //停车场列表
                var parkList = await Client.APIClient.GetInstance.GetParkListAsync(new Service.ContractModel.GetParkListRequest() { MallID = MallID });
                if (parkList.Code == 1 && parkList != null && parkList.Data.Count > 0)
                {
                    pid = parkList.Data[0].ID;
                }
            }

            var parkAuthConfig = await Client.APIClient.GetInstance.GetAuthConfigAsync(new Service.ContractModel.ParkAuthConfigRequest() { MallID = MallID });

            string openid = SiteCommon.GetCookie(WebConfig.MCOpendID);//与[WXOCheck(Order = 5)]相匹配使用
            
            ViewBag.code = code;
            ViewBag.openid = openid;
            ViewBag.parkid = pid;
            return View();
        }

        #region
        // wx6b9803871158b67b
        // 6196e9da8cce9b5638b193f799542175
        #endregion

        /// <summary>
        /// 微信免密支付中转页面
        /// </summary>
        /// <param name="pid"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>

        [WXOCheck(Order = 5)]
        public async Task<ActionResult> WeiXinNoSec(string plateNoAndPid, string fromUrl = "", string code = "")
        {
            string openid = SiteCommon.GetCookie(WebConfig.MCOpendID);//与[WXOCheck(Order = 5)]相匹配使用
            
            ViewBag.openid = openid;
            ViewBag.plateNoAndPid = plateNoAndPid;
            return View();
        }

        /// <summary>
        /// 添加您的爱车
        /// </summary>
        /// <param name="pid"></param>
        /// <returns></returns>
        // [NeedCheckLogin(Order = 4)]
        [IsLogin(Order = 6)]
        [ThirdPlatformAuthID(Order = 7)]
        [WXOCheck(Order = 5)]
        public async Task<ActionResult> AddBindCar(/*long pid = 0, */string plate = "")
        {
            long uidItem = await GetUID();
            if (uidItem == 0)
            {
                if (!(DataSource == Mall.Enum.DataSource.Android || DataSource == Mall.Enum.DataSource.IOS))
                {
                    string LoginUrl = string.Empty;
                    if ((MallID == 10070 || MallID == 10570 || MallID == 10571) && WebConfig.SiteDomain_Park_WebSite.IndexOf("m-t") < 0)
                    {
                        LoginUrl = $"{WebConfig.SiteDomain_Park_WebSite}{MallID}/data/index?act={HttpUtility.UrlEncode(WebConfig.SiteDomain_Park_WebSite + Request.GetRawUrl() + "?plate="+ plate)}";
                    }
                    else
                    {
                        LoginUrl = $"{SiteCommon.GetLoginUrl(MallID)}{HttpUtility.UrlEncode(WebConfig.SiteDomain_Park_WebSite + Request.GetRawUrl() + "?plate=" + plate)}";
                    }
                    if (!string.IsNullOrWhiteSpace(LoginUrl))
                    {
                        Response.Redirect(LoginUrl);
                        return View();
                    }
                }
                else
                {
                    ViewBag.UID = 0;
                    ViewBag.Data = "{\"m\":1,\"d\":null,\"e\":null}";
                    ViewBag.config = "{\"m\":1,\"d\":null,\"e\":null}";
                    ViewBag.offlineDeductionTypes = "";
                    ViewBag.IsSupportRightsPay = false;
                    ViewBag.IsSupportNoPwdPay = false;
                    ViewBag.openid = "";
                    ViewBag.AuthChannels = new List<Enum.AuthChannel>();
                    return View();
                }
            }

            ViewBag.UID = uidItem;

            string openId = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
            var data = await Client.APIClient.GetInstance.GetCommonPlateListV2Async(new Service.ContractModel.CommonPlateListRequest() { MallID = MallID, /*ParkID = pid,*/ OpenId = openId });
            if (!string.IsNullOrEmpty(plate) && data.Data != null)
            {
                data.Data.DefaultPlateNo = plate;
            }
            ViewBag.Data = Newtonsoft.Json.JsonConvert.SerializeObject(data, setting);

            //获取车场高级配置
            var config = await Client.APIClient.GetInstance.GetAuthConfigAsync(new Service.ContractModel.ParkAuthConfigRequest() { MallID = MallID });
            ViewBag.config = Newtonsoft.Json.JsonConvert.SerializeObject(config, setting);
            if (config.Data != null)
            {
                ViewBag.IsSupportNoPwdPay = config.Data.IsSupportNoPwdPay;
                ViewBag.IsSupportRightsPay = config.Data.IsSupportRightsPay;
                ViewBag.AuthChannels = config.Data.AuthChannels;
            }
            var offlineDeductionTypes = await Client.APIClient.GetInstance.GetOfflineOrderRecordV3Async(new Service.ContractModel.OfflineDeductionTypesRequest() { MallID = MallID });
            ViewBag.offlineDeductionTypes = offlineDeductionTypes.Data?.OfflineOrderRecord;
            ViewBag.deduContent = offlineDeductionTypes.Data?.DeduContent;
            ViewBag.OrderRecordName = offlineDeductionTypes.Data?.OrderRecordName;
            ViewBag.openid = SiteCommon.GetCookie(WebConfig.MCOpendID) ?? ""; ;//与[WXOCheck(Order = 5)]相匹配使用
            var userDeductionTypes = await Client.APIClient.GetInstance.GetUserDeductionTypesAsync(new Service.ContractModel.GetUserAuthInfoRequest() { MallID = MallID });
            if (userDeductionTypes.Data != null)
            {
                ViewBag.userDeductionTypes = userDeductionTypes.Data.AllowOrderRecord;
            }
            return View();
        }

        /// <summary>
        /// 我的权益
        /// </summary>
        /// <param name="pid"></param>
        /// <returns></returns>
        public async Task<ActionResult> UserDeductionTypes(/*long pid*/)
        {
            var userDeductionTypes = await Client.APIClient.GetInstance.GetUserDeductionTypesAsync(new Service.ContractModel.GetUserAuthInfoRequest() { MallID = MallID });
            var offlineDeductionTypes = await Client.APIClient.GetInstance.GetOfflineOrderRecordV3Async(new Service.ContractModel.OfflineDeductionTypesRequest() { MallID = MallID });
            
            if (offlineDeductionTypes.Data != null)
            {
                ViewBag.offlineDeductionTypes = offlineDeductionTypes.Data.OfflineOrderRecord;
                ViewBag.deduContent = offlineDeductionTypes.Data.DeduContent;
                ViewBag.OrderRecordName = offlineDeductionTypes.Data.OrderRecordName;
            }
            if (userDeductionTypes.Data != null)
            {
                ViewBag.userDeductionTypes = userDeductionTypes.Data.AllowOrderRecord;
            }

            string openId = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
            ViewBag.openid = openId ?? "";
            return View();
        }

        /// <summary>
        /// 我的权益
        /// </summary>
        /// <param name="pid"></param>
        /// <returns></returns>
        public async Task<ActionResult> GetUserDeductionTypes(/*long pid*/)
        {

            var userDeductionTypes = await Client.APIClient.GetInstance.GetUserDeductionTypesAsync(new Service.ContractModel.GetUserAuthInfoRequest() { MallID = MallID });

            if (userDeductionTypes.Data != null)
            {

                return Json(new { success = true, AllowDeductionTypes = Newtonsoft.Json.JsonConvert.SerializeObject(userDeductionTypes.Data.AllowOrderRecord, setting) });
            }
            else
            {
                return Json(new { success = true, AllowDeductionTypes = "" });
            }
        }

        /// <summary>
        /// 我的权益跳转页
        /// </summary>
        /// <param name="pid"></param>
        /// <param name="plateno"></param>
        /// <returns></returns>
        public async Task<ActionResult> BindPayer(/*long pid, */string plateno)
        {
            var agreementQuery = new Service.ContractModel.AgreementQueryResponse();
            
            var parkAuthConfig = await Client.APIClient.GetInstance.GetAuthConfigAsync(new Service.ContractModel.ParkAuthConfigRequest() { MallID = MallID });
            if (parkAuthConfig.Data.AuthChannels.Contains(Enum.AuthChannel.AliPay))
            {
                agreementQuery = await Client.APIClient.GetInstance.GetAgreementQueryAsync(new Service.ContractModel.AgreementQueryRequest() { mallID = MallID, car_number = plateno });
            }
            if (parkAuthConfig.Data.AuthChannels.Contains(Enum.AuthChannel.WeiXinPay))
            {

            }
            ViewBag.parkAuthConfig = Newtonsoft.Json.JsonConvert.SerializeObject(parkAuthConfig, setting);
            ViewBag.agreementQuery = Newtonsoft.Json.JsonConvert.SerializeObject(agreementQuery, setting);

            ViewBag.plateno = plateno;
            ViewBag.uid = await GetUID();
            return View();
        }

        /// <summary>
        /// 车辆管理编辑
        /// </summary>
        /// <param name="pid"></param>
        /// <param name="plateno"></param>
        /// <returns></returns>
        public async Task<ActionResult> BindCarManageEdit(/*long pid, */string plateno)
        {
            var parkAuthConfig = await Client.APIClient.GetInstance.GetAuthConfigAsync(new Service.ContractModel.ParkAuthConfigRequest() { MallID = MallID });
            ViewBag.Data = Newtonsoft.Json.JsonConvert.SerializeObject(parkAuthConfig, setting);

            if (parkAuthConfig != null && parkAuthConfig.Data != null && parkAuthConfig.Data.AuthChannels != null
                && parkAuthConfig.Data.AuthChannels.Contains(Enum.AuthChannel.WXPayPointPark))
            {
                var wxPayPointPath = await Client.APIClient.GetInstance.GetWXPayPointPathAsync(new Service.ContractModel.ParkAuthConfigRequest() { MallID = MallID });
                ViewBag.wxPayPointPath = HttpUtility.UrlEncode(wxPayPointPath.Trim('"'));
            }
            else
            {
                ViewBag.wxPayPointPath = "";
            }
            return View();
        }

        public async Task<ActionResult> Redirect(string url)
        {
            Response.Redirect(System.Web.HttpUtility.UrlDecode(url));
            return View();
        }

        /// <summary>
        /// 我的权益跳转页
        /// </summary>
        /// <param name="pid"></param>
        /// <param name="plateno"></param>
        /// <returns></returns>
        public async Task<ActionResult> CMBCallBack()
        {
            string res = "ok";
            try
            {
                var content = Request.Form[Request.Form.Keys.First()].ToString();
                JObject contentJO = JObject.Parse(content.Replace("\\", ""));
                JObject noticeDataJO = JObject.Parse(contentJO["noticeData"].ToString());
                if ((string)noticeDataJO["rspCode"] == "SUC0000")
                {
                    string noticePara = (string)noticeDataJO["noticePara"];
                    var paraList = noticePara.Split('|');
                    if (paraList.Length == 3)
                    {
                        long mallID = long.Parse(paraList[0]);
                        long uid = long.Parse(paraList[1]);
                        string plateNo = paraList[2];
                        res = string.Format("{0}{1}{2}", mallID, uid, plateNo);
                        GetCMBNetPaymentCallBackRequest request = new GetCMBNetPaymentCallBackRequest();
                        request.MallID = mallID;
                        request.UID = uid;
                        request.PlateNo = plateNo;

                        var call = await Client.APIClient.GetInstance.GetCMBNetPayment_CallBack(request);
                    }
                    // 记录接受内容
                    try
                    {
                        GetCMBNetPaymentCallBackRequest request1 = new GetCMBNetPaymentCallBackRequest();
                        request1.PlateNo = Newtonsoft.Json.JsonConvert.SerializeObject(contentJO);
                        await Client.APIClient.GetInstance.GetCMBCallBack(request1);
                    }
                    catch (Exception ex) { }
                }
            }
            catch(Exception ex)
            {
                res = "error";
            }

            return Content(res);
        }

        /// <summary>
        /// 解约
        /// </summary>
        /// <param name="pid"></param>
        /// <param name="plateno"></param>
        /// <returns></returns>
        public async Task<ActionResult> CMBUnBindCallBack()
        {
            string res = "ok";
            // 记录接受内容
            JObject contentJO = new JObject();
            try
            {
                var content = Request.Form[Request.Form.Keys.First()].ToString();
                contentJO = JObject.Parse(content.Replace("\\", ""));
                JObject noticeDataJO = JObject.Parse(contentJO["noticeData"].ToString());
                if ((string)noticeDataJO["rspCode"] == "SUC0000")
                {
                    string noPwdPay = (string)noticeDataJO["noPwdPay"];
                    if (noPwdPay == "N")
                    {
                        string agrNo = (string)noticeDataJO["agrNo"];
                        res = agrNo;
                        // 取消绑定
                        try
                        {
                            GetCMBNetPaymentCallBackRequest request = new GetCMBNetPaymentCallBackRequest();
                            request.PlateNo = agrNo;

                            var call = await Client.APIClient.GetInstance.GetCMBCancel_CallBack(request);
                        }
                        catch (Exception ex) { }
                    }
                }
            }
            catch (Exception ex) { }
            // 记录接受内容
            try
            {
                GetCMBNetPaymentCallBackRequest request1 = new GetCMBNetPaymentCallBackRequest();
                request1.PlateNo = "CMBUnBindCallBack:" + Newtonsoft.Json.JsonConvert.SerializeObject(contentJO);
                await Client.APIClient.GetInstance.GetCMBCallBack(request1);
            }
            catch (Exception ex) { }
            return Content(res);
        }

        public ActionResult BindCarManageCMB()
        {
            return View();
        }

        public async Task<ActionResult> JDPAYCallBack()
        {
            string res = "ok";
            try
            {
                var content = Request.Form[Request.Form.Keys.First()].ToString();
                res = content;
                //JObject contentJO = JObject.Parse(content.Replace("\\", ""));
                //JObject noticeDataJO = JObject.Parse(contentJO["noticeData"].ToString());
                //if ((string)noticeDataJO["rspCode"] == "SUC0000")
                //{
                //    string noticePara = (string)noticeDataJO["noticePara"];
                //    var paraList = noticePara.Split('|');
                //    if (paraList.Length == 3)
                //    {
                //        long mallID = long.Parse(paraList[0]);
                //        long uid = long.Parse(paraList[1]);
                //        string plateNo = paraList[2];
                //        res = string.Format("{0}{1}{2}", mallID, uid, plateNo);
                //        GetCMBNetPaymentCallBackRequest request = new GetCMBNetPaymentCallBackRequest();
                //        request.MallID = mallID;
                //        request.UID = uid;
                //        request.PlateNo = plateNo;

                //        var call = await Client.APIClient.GetInstance.GetCMBNetPayment_CallBack(request);
                //    }
                //}
                GetJDPayNetPaymentCallBackRequest request = new GetJDPayNetPaymentCallBackRequest();
                request.MallID = 10008;
                request.UID = 1777569;
                request.OrderId = res;
                var call = await Client.APIClient.GetInstance.GetJDPayNetPayment_CallBack(request);
            }
            catch (Exception ex)
            {
                res = "error";
            }

            return Content(res);
        }

    }
}