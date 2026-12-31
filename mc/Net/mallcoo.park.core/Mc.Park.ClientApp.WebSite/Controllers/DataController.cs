using Mc.ClientUser.Service.ContractModel;
using Mc.Park.ClientApp.WebSite.Util;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Mc.Park.ClientApp.WebSite.Controllers
{
    public class DataController : BaseController
    {
        /// <summary>
        /// 在成都万象城登录以后回调这个地址
        /// </summary>
        /// <param name="token"></param>
        /// <param name="mob"></param>
        /// <param name="sign"></param>
        /// <returns></returns>
        public async Task<ActionResult> FetchToken(string token, string mob, string sign, string act = "")
        //public async Task<ActionResult> FetchToken(string token= "0ee78ac0f6844cde86d78bdb293432f6", string mob= "15821058514", string sign= "4fe436ab851d08db195a788086736ac3", string act = "")
        {
            if (string.IsNullOrEmpty(act))
            {
                act = "/home/index";
            }
            //如果获取到了token以后，把token缓存下来,并当作验证登录的凭据
            if (!string.IsNullOrEmpty(token))
            {
                Response.Cookies.Append(ChenWanTokenCookie, token, new CookieOptions {Expires= DateTime.Now.AddDays(29) });
            }
            else
            {
                return Content("获取token失败");
            }

            string memberid = "";
            SdkResult<string> res = SdkKit.GetMemberIdFromERp(token);
            if (res.code == 0)
            {
                //return Content(res.data);
                memberid = res.data;
            }
            else
            {
                return Content("获取Memberid失败,失败原因：" + res.message);
            }

            //Response.Redirect(Url.Action("Auth", "home", new { mobile = mob, memberid = memberid }));
            Response.Redirect(WebConfig.SiteDomain_Park_WebSite + MallID + "/data/Auth?mobile=" + mob + "&memberid=" + memberid + "&act=" + HttpUtility.UrlEncode(act));

            return View();
        }


        /// <summary>
        /// 入口
        /// </summary>
        /// <returns></returns>
        public ActionResult Index(string act = "")
        {
            string backurl = WebConfig.SiteDomain_Park_WebSite + MallID + "/data/FetchToken?act=" + act;
            //string url = "http://test.mixcapp.com/wechat/index.php?r=third/token&mallNo=0205A101&backurl=" + Server.UrlEncode(backurl);
            string url = SdkSetting.tokenUrl + WebUtility.UrlEncode(backurl);
            Response.Redirect(url);
            return View();
        }


        /// <summary>
        /// 授权页
        /// </summary>
        /// <param name="mobile"></param>
        /// <param name="memberid"></param>
        /// <returns></returns>
        //public ActionResult Auth(string mobile= "13316584360", string memberid = "1-16ZE-1356", string act = "https%3a%2f%2fm.mallcoo.cn%2fa%2fparking%2f10008%2forder%2flist")
        public ActionResult Auth(string mobile , string memberid , string act = "")
        {
            //https://m.mallcoo.cn/a/parking/10008/data/Auth?mobile=13316584360&memberid=1-16ZE-1356&act=https%3a%2f%2fm.mallcoo.cn%2fa%2fparking%2f10008%2forder%2flist
            //act = HttpUtility.UrlEncode("/Promotion/Detail?pid=1");
            long uid = 0;
            if (Request.Cookies[ChenWanTokenCookie] != null)
            {
                //没有cookie有两种情况，一种是清除了cookie，一种是没有创建用户
                UserGetRequest checkrequest = new UserGetRequest() { MallID = MallID, Mobile = mobile };
                var res = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUser(checkrequest);
                if (res.Code == 1 && res.Data != null)
                {
                    uid = res.Data.ID;

                    LoginForThirdRequest loginRequest = new LoginForThirdRequest()
                    {
                        MallID = MallID,
                        Mobile = mobile,
                        //MemberID = memberid
                    };
                    var response = Mc.ClientUser.Service.Client.APIClient.GetInstance.LoginForThird(loginRequest);
                    if (response.Code == 1)
                    {
                        string token = response.Data.Token;

                        Response.Cookies.Append("_token",token,new CookieOptions { Expires= DateTime.Now.AddDays(29) });

                        Response.Cookies.Append("_uid", uid.ToString(), new CookieOptions { Expires = DateTime.Now.AddDays(29) });

                    }
                    else
                    {
                        return Content("登录不成功，错误信息为：" + response.Message);
                    }

                }
                else
                {
                    MallCardPostRequestV2 request = new MallCardPostRequestV2();
                    //DataSource需要改成8，当时定的是ParkChenWan
                    request.MallCardPostCModel = new MallCardPostCModel() { DataSource = Mall.Enum.DataSource.Park_ChenWan, Mobile = mobile, MallID = MallID, RefID = memberid };

                    var res_create = Mc.ClientUser.Service.Client.APIClient.GetInstance.PostMallCard(request);

                    if (res_create.Code == 1 && res_create.Data != null)
                    {//第一次登录/注册,需要创建用户，并登录用户，创建cookie
                        uid = res_create.Data.UID;
                        LoginForThirdRequest loginRequest = new LoginForThirdRequest() {
                            MallID=MallID,
                            Mobile=mobile,
                            //MemberID=memberid
                        };
                        var response = Mc.ClientUser.Service.Client.APIClient.GetInstance.LoginForThird(loginRequest);
                        if (response.Code == 1)
                        {
                            string token = response.Data.Token;

                            Response.Cookies.Append("_token", token, new CookieOptions { Expires = DateTime.Now.AddDays(29) });

                            Response.Cookies.Append("_uid", uid.ToString(), new CookieOptions { Expires = DateTime.Now.AddDays(29) });
                        }
                        else
                        {
                            return Content("登录不成功，错误信息为：" + response.Message);
                        }
                        
                    }
                    else
                    {
                        return Content("创建用户不成功，错误信息为：" + res.Message);
                    }
                }
            }
            else
            {
                return Content("token过期");
            }
            //有cookie时，直接跳转到绑定页面
            if (act.IndexOf("http") >= 0)
            {
                Response.Redirect(HttpUtility.UrlDecode(act));
            }
            else
            {
                Response.Redirect(WebConfig.SiteDomain_Park_WebSite + MallID.ToString() + HttpUtility.UrlDecode(act));
            }
            return View();
        }

        /// <summary>
        /// 清除cookie
        /// </summary>
        /// <returns></returns>
        public ActionResult Clear()
        {
            foreach (var item in Request.Cookies)
            {
                Response.Cookies.Append(item.Key, item.Value, new CookieOptions { Expires = DateTime.Now.AddDays(-1) });
            }
           
            return Content("cookie清除成功");
        }
    }
}