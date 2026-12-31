using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.ClientUser.Util
{
    public class MpShare
    {
        /// <summary>
        /// 设置微信分享内容
        /// </summary>
        /// <param name="siteUrl"></param>
        /// <param name="mName"></param>
        /// <param name="title"></param>
        /// <param name="content"></param>
        /// <param name="image"></param>
        /// <returns></returns>
        public string SetMpShare(string siteUrl, string mName, string title = null, string content = null, string image = null)
        {
            string strTitle = "", strContent = "", strImage = "", strUrl = "";

            if (title != null || content != null || image != null)
            {
                strTitle = title;
                strContent = content;
            }
            else
            {
                strTitle = "【" + mName + "】微官网，等你来体验";
                strContent = "商户指南、优惠、地图、娱乐......指尖上的【" + mName + "】，全在这里。";
            }
            strImage = image;
            strUrl = siteUrl + HttpContext.Current.Request.Url.PathAndQuery;

            return "{'Title':'" + strTitle + "','Content':'" + strContent + "','Image':'" + strImage + "','Url':'" + strUrl + "'}";
        }
    }
}
