using Mallcoo.PMS.Client;
using Mc.ClientUser.MP.WebSite.Filters;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;

namespace Mc.ClientUser.MP.WebSite.Controllers
{
    [CheckMaint("XTSCOMS")]
    //[MallPermission]
    public class HomeController : BaseController
    {
        // GET: Home
        public ActionResult Error()
        {
            return View();
        }
        [MallPermission]
        public ActionResult Config(long mallID, long groupID)
        {
            bool isThirdCRM = true;
            int crmType = 1;
            try
            {
                MallCardSettingGetRequest request = new MallCardSettingGetRequest()
                {
                    MallID = mallID
                };
                var result = ClientUser.Service.Client.APIClient.GetInstance.GetMallCardSetting(request);
                if (result != null && result.Code == 1)
                {
                    isThirdCRM = result.Data.IsThirdCRM;
                    crmType = (result.Data.CRMType == 0 ? 1 : result.Data.CRMType);
                }
            }
            catch { }
            string siteid = "";
            string appid = "";
            string crmMenuVersion = "";
            //if (!isThirdCRM)
            //{
            //    siteid = "5";
            //    appid = "6";
            //}
            //else
            //{
            //    siteid = "2";
            //    appid = "5";
            //    groupID = 5;
            //}
            //单商场crm
            if (crmType == 1)
            {
                siteid = "2";
                appid = "5";
                groupID = 5;
                crmMenuVersion = "101";
            }
            //私有化crm
            else if (crmType == 2)
            {
                siteid = "2";
                appid = "5";
                groupID = 5;
                crmMenuVersion = "100";
            }
            //云集团crm2.0
            else if (crmType == 3)
            {
                siteid = "2";
                appid = "5";
                groupID = 5;
                crmMenuVersion = "102";
            }
            //本地集团crm2.0
            else if (crmType == 4)
            {
                siteid = "2";
                appid = "5";
                groupID = 5;
                crmMenuVersion = "100";
            }
            //本地集团crm2.0
            else if (crmType == 5)
            {
                siteid = "2";
                appid = "5";
                groupID = 5;
                crmMenuVersion = "100";
            }
            //云集团crm3.0
            else if (crmType == 6)
            {
                siteid = "2";
                appid = "5";
                groupID = 5;
                crmMenuVersion = "103";
            }

            Dictionary<string, string> dicpara = new Dictionary<string, string>();
            dicpara.Add("mallID", mallID.ToString());
            dicpara.Add("shopID", "0");
            dicpara.Add("siteID", siteid);
            dicpara.Add("currentPagesUrl", "Home/Config");
            dicpara.Add("appID", appid);
            dicpara.Add("groupID", groupID.ToString());
            dicpara.Add("resetSiteID", "0");
            dicpara.Add("resetHost", "");
            dicpara.Add("version", crmMenuVersion);

            System.Net.CookieCollection cookiecoll = new System.Net.CookieCollection();

            var mp_session = System.Web.HttpContext.Current.Request.Cookies.Get("mp_session");
            if (mp_session != null)
            {
                cookiecoll.Add(new System.Net.Cookie(mp_session.Name, mp_session.Value, mp_session.Path, WebConfig.AuthDomain));
            }

            var res = HttpRequestHelper.GetResponse(WebConfig.SiteDomain_MPAuth + "API/Menu/", dicpara, cookies: cookiecoll);

            if (!string.IsNullOrEmpty(res))
            {
                JObject jodetail = JObject.Parse(res);
                if (!string.IsNullOrEmpty(jodetail["Code"].ToString()))
                {
                    if (jodetail["Code"].ToString() == "1")//成功
                    {
                        if (jodetail["Data"] != null)
                        {
                            var jumpUrl = jodetail["Data"]["FirstUrl"] != null ? jodetail["Data"]["FirstUrl"].ToString() : "";
                            if (!string.IsNullOrEmpty(jumpUrl))
                            {
                                return Redirect(jumpUrl);
                            }
                            else
                            {
                                string PermissionMsg = "登录超时或没有此权限！";
                                return Util.CommonBLL.GotoError(1, PermissionMsg, mallID.ToString(), groupID.ToString());
                            }
                        }

                    }

                }
            }
            return View();
        }

        [MallPermission]
        public ActionResult UserStatistic(long mallID, long groupID)
        {
            //Dictionary<string, string> queryString = new Dictionary<string, string>
            //{
            //    { "mallID",mallID.ToString()}
            //};
            string secretKey = WebConfig.SecretKey_BI;

            //Mallcoo.Analytics.Api.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_BIApi));

            //Mallcoo.BI.API.ContractModel.ResponseModel<string> result = Mallcoo.Analytics.Api.Client.APIClient.GetInstance.AddCRMProject(queryString, secretKey);
            //if (result != null && result.Code == 1)
            //{
            //    return Redirect(result.Data);
            //}
            //else
            //{
            //    string PermissionMsg = "登录超时或没有此权限！";
            //    Util.CommonBLL.GotoError(1, PermissionMsg, mallID.ToString(), groupID.ToString());
            //}

            try
            {
                var biUrl = string.Format("{0}biapi/api/mall/redirect/to/dashboard?mallID={1}&code={2}", WebConfig.SiteDomain_BIMp, mallID, secretKey);
                return Redirect(biUrl);
            }
            catch (Exception ex)
            {
                string PermissionMsg = "登录超时或没有此权限！";
                return Util.CommonBLL.GotoError(1, PermissionMsg, mallID.ToString(), groupID.ToString());
            }

            return View();
        }
    }
}