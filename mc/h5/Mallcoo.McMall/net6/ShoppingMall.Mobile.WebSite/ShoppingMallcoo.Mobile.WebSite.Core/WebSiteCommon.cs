using Mc.Mall.Enum;
using Mc.Mobile.WebSite.Util;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ShoppingMall.Mobile.WebSite.Core
{
    public static class WebSiteCommon
    {
        //private const string cookie_key_uuid = "_uuid";
        //private const string cookie_key_token = "_st";

        //public const string token_name = "_token";
        //public const string type_name = "_type";
        //public const string mid_name = "mid";

        //#region 获取指定大小的图片路径

        ///// <summary>
        ///// 获取上传图片原始名称
        ///// </summary>
        ///// <returns></returns>
        //public static string GetOriginalPhoto(string photo)
        //{
        //    var str = string.Empty;
        //    if (!string.IsNullOrEmpty(photo))
        //    {
        //        var index = photo.IndexOf('/', 8);
        //        if (index > 0)
        //        {
        //            str = photo.Substring(index + 1);
        //        }
        //    }
        //    //if (!string.IsNullOrEmpty(photo) && photo.Length > 21)
        //    //{
        //    //    str = photo.Substring(21);
        //    //}
        //    return str;
        //}

        ///// <summary>
        ///// 获取图片
        ///// </summary>
        ///// <param name="imgUrl"></param>
        ///// <param name="w"></param>
        ///// <param name="h"></param>
        ///// <param name="resize"></param>
        ///// <returns></returns>
        //public static string FormatImgUrl(string imgUrl, double w = 320, double h = 0, PhotoResizeTypeEnum resize = PhotoResizeTypeEnum.Cut)
        //{
        //    var photo = GetOriginalPhoto(imgUrl);
        //    var defaultSrc = "http://i1.mallcoo.cn/mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_250x250_1_0_0.jpg";
        //    switch (resize)
        //    {
        //        case PhotoResizeTypeEnum.Cut:
        //            h = h == 0 ? w : h;
        //            break;
        //        case PhotoResizeTypeEnum.FillUp:
        //            break;
        //        case PhotoResizeTypeEnum.HeightBase:
        //            if (h == 0)
        //            {
        //                throw new ArgumentException("以高度为准进行缩放时,必须输入高度：h");
        //            }
        //            break;
        //        case PhotoResizeTypeEnum.Scaling:
        //            break;
        //        case PhotoResizeTypeEnum.WidthBase:
        //            break;
        //        default:
        //            break;
        //    }
        //    defaultSrc = "http://i1.mallcoo.cn/mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_" + w.ToString() + "x" + h.ToString() + "_" + (int)resize + "_0_0.jpg";
        //    var src = ImageUtility.GetPhotoByUrl(photo, w * 2, h * 2, resize);
        //    src = string.IsNullOrEmpty(src) ? defaultSrc : src;

        //    return src;
        //}
        //#endregion

        #region 判断请求是否来自微信客户端
        //public static bool IsFromMp(this HttpRequestBase request)
        //{
        //    return request.UserAgent.ToLower().Contains("micromessenger");
        //}

        //public static bool IsFromMp(this HttpRequest request)
        //{
        //    return request.UserAgent.ToLower().Contains("micromessenger");
        //}
        #endregion

        #region HttpCookie

        /// <summary>
        /// 获取Cookie值
        /// </summary>
        /// <param name="cookie"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        //private static string GetValue(this HttpCookie cookie, string key)
        //{
        //    if (cookie != null)
        //    {
        //        return HttpUtility.UrlDecode(cookie[key]);
        //    }
        //    else
        //    {
        //        return null;
        //    }
        //}

        #endregion

        #region 用户uuid

        /// <summary>
        /// 获取用户uuid
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        //public static string GetUUID()
        //{
        //    string uuid = Mc.Mobile.WebSite.Util.HttpContextData.UUID;
        //    if (uuid != null)
        //    {
        //        return uuid;
        //    }
        //    SetData();
        //    return Mc.Mobile.WebSite.Util.HttpContextData.UUID;
        //}

        /// <summary>
        /// 获取用户token
        /// </summary>
        /// <returns></returns>
        //public static string GetToken()
        //{
        //    var token = HttpContextData.Token;
        //    if (token != null)
        //    {
        //        return token;
        //    }
        //    SetData();
        //    return HttpContextData.Token;
        //}

        /// <summary>
        /// 设置数据
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        //private static void SetData()
        //{
        //    var cookie = HttpContext.Current.Request.Cookies[WebConfig.CookieName];
        //    if (cookie != null && HttpContextData.MallID == Convert.ToInt64(cookie["mid"]))
        //    {
        //        HttpContextData.UUID = cookie["uuid"];
        //        HttpContextData.Token = cookie["token"];
        //        HttpContextData.MallID = Convert.ToInt64(cookie["mid"]);

        //        var pDict = new Dictionary<string, string>();
        //        pDict.Add("_mid", cookie["mid"]);
        //        pDict.Add("_token", HttpContextData.Token);
        //        pDict.Add("_uuid", HttpContextData.UUID);
        //        HttpContextData.DefaultParameters = pDict;
        //    }
        //    else
        //    {
        //        var pDict = new Dictionary<string, string>();
        //        pDict.Add("_mid", Convert.ToString(HttpContextData.MallID));
        //        pDict.Add("_token", null);
        //        pDict.Add("_uuid", null);
        //        HttpContextData.DefaultParameters = pDict;
        //    }
        //}

        #endregion

        #region 默认公共参数

        /// <summary>
        /// 设置Api调用默认公共参数
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mac"></param>
        /// <param name="uid"></param>
        /// <param name="utoken"></param>
        //public static void SetDefaultParams()
        //{
        //    SetData();
        //}

        #endregion

        #region 获取apps跳转链接
        /// <summary>
        /// 
        /// </summary>
        /// <param name="siteUrl">网站地址</param>
        /// <param name="pathAndQuery"></param>
        /// <param name="openPage">apps是否新打开一个h5网页</param>
        /// <param name="appProtocolUrl"></param>
        /// <param name="_url">app回调地址</param>
        /// <returns></returns>
        public static string GetUrl(string siteUrl, string pathAndQuery = "", bool openPage = true, string appProtocolUrl = null, string _url = null)
        {
            string url = pathAndQuery;
            if (!string.IsNullOrEmpty(siteUrl))
            {
                url = siteUrl + pathAndQuery;
            }
            if (HttpContextData.DataSource == Mc.Mall.Enum.DataSource.Android || HttpContextData.DataSource == Mc.Mall.Enum.DataSource.IOS)
            {
                if (openPage)
                {
                    IDictionary<string, string> dict = new Dictionary<string, string>();
                    dict.Add("_token", HttpContextData.Token);
                    return string.Concat("mallcooapp://webview/openpage?url=", HttpUtility.UrlEncode(Common.AddUrlParams(url, dict)), string.IsNullOrWhiteSpace(_url) ? string.Empty : "&_url=" + HttpUtility.UrlEncode(_url));
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(appProtocolUrl))
                    {
                        return appProtocolUrl;
                    }
                    else
                    {
                        throw new Exception("App协议地址不能为空");
                    }
                }
            }
            else
            {
                return url;
            }
        }

        #endregion

        #region 拼接首页模板的跳转链接
        /// <summary>
        /// 拼接对应的Url
        /// </summary>
        /// <param name="imgItem"></param>
        /// <returns></returns>
        //public static string GetTemplateUrl(Template.HtmlImage imgItem)
        //{
        //    string url = string.Empty;
        //    switch (imgItem.Category)
        //    {
        //        case "0":   //Link
        //            url = imgItem.CategoryContent;
        //            break;
        //        case "1":   //WebView
        //            url = HttpUtility.UrlEncode(imgItem.CategoryContent);
        //            break;
        //        case "2":   //商品详情
        //            var hrWrapper = new HttpRequestWrapper(HttpContext.Current.Request);
        //            url = hrWrapper.GetCurrentDomain() + HttpContextData.MallID + "/Product/Detail?id=" + (imgItem.ProductID.HasValue ? imgItem.ProductID.Value : 0);
        //            break;
        //    }
        //    return url;
        //}
        #endregion
    }
}
