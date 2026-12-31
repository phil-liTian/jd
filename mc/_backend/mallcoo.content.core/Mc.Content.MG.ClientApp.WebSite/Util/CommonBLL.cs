using Mc.Content.Entity;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;

namespace Mc.Content.MG.ClientApp.WebSite.Util
{
    public class CommonBLL
    {

        /// <summary>
        /// 返回首页
        /// </summary>
        /// <returns></returns>
        public static void GotoError(int? id = 1, string msg = "")
        {
            string err = "对不起，该页面无法访问！";
            if (id.HasValue)
            {
                switch (id.Value)
                {
                    case 1:
                        err = "你无权访问该页面！";
                        break;
                    case 2:
                        err = "参数错误！";
                        break;
                    case 3:
                        err = "暂未开通该功能，请联系客服人员开通！";
                        break;
                    default:
                        break;
                }
            }
            var httpContext = RepositoryContainer.Resolve<IHttpContextAccessor>().HttpContext;
            httpContext.Response.Redirect(string.Format("/home/error?msg={0}", WebUtility.UrlEncode(!string.IsNullOrEmpty(msg) ? msg : err)), true);
        }


        public static string SerializeObject(object o)
        {
            string json = JsonConvert.SerializeObject(o);
            return json;
        }





        /// <summary>
        /// 图片地址转换
        /// </summary>
        /// <param name="imgUrl"></param>
        /// <param name="startStr"></param>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <param name="photoResizeType"></param>
        /// <returns></returns>
        public static string ImageFormat(string imgUrl, string startStr = "http://", double width = 300, double height = 1, Mc.Web.Util.PhotoResizeTypeEnum photoResizeType = Web.Util.PhotoResizeTypeEnum.WidthBase)
        {
            if (imgUrl.StartsWith(startStr))
                return imgUrl;
            else
                return Mc.Web.Util.ImageUtility.GetPhotoByUrl(imgUrl, width, height, photoResizeType);
        }



        #region URL添加参数
        /// <summary>
        /// URL添加参数
        /// </summary>
        /// <param name="originUrl"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static string AddUrlParams(string originUrl, IDictionary<string, string> data)
        {
            var baseUrl = string.Empty;
            var paramsStr = string.Empty;
            var baseData = GetUrlParams(originUrl, out baseUrl);

            foreach (var d in data)
            {
                baseData[d.Key] = d.Value;
            }

            baseUrl += "?";
            foreach (var d in baseData)
            {
                baseUrl += string.Format("{0}={1}&", d.Key, d.Value);
            }
            return baseUrl.Substring(0, baseUrl.Length - 1);
        }
        #endregion

        #region 获取Url参数
        /// <summary>
        /// 获取Url参数
        /// </summary>
        /// <param name="originUrl"></param>
        /// <param name="baseUrl"></param>
        /// <returns></returns>
        public static IDictionary<string, string> GetUrlParams(string originUrl, out string baseUrl)
        {
            baseUrl = string.Empty;
            var paramsStr = string.Empty;
            if (originUrl.IndexOf("?") >= 0)
            {
                var temp = originUrl.Split('?');
                if (temp.Length > 1)
                {
                    paramsStr = temp[1];
                }
                baseUrl = temp[0];
            }
            else
            {
                baseUrl = originUrl;
            }

            var _data = new Dictionary<string, string>();
            string[] paramsArray;
            if (!string.IsNullOrWhiteSpace(paramsStr))
            {
                paramsArray = paramsStr.Split('&');
                for (var i = 0; i < paramsArray.Length; i++)
                {
                    var _temp = paramsArray[i].Split('=');
                    if (_temp.Length == 2)
                    {
                        _data[_temp[0]] = _temp[1];
                    }
                }
            }

            return _data;
        }



        public static Dictionary<string, string> QueryString(string query)
        {
            var res = new Dictionary<string, string>();
            if (!string.IsNullOrWhiteSpace(query))
            {
                var temp = query.Split('&');
                foreach (var kv in temp)
                {
                    var temp2 = kv.Split('=');
                    if (temp2.Length > 1)
                    {
                        res.Add(temp2[0].ToLower(), temp2[1]);
                    }
                }
            }

            return res;
        }

        #endregion

    }
}