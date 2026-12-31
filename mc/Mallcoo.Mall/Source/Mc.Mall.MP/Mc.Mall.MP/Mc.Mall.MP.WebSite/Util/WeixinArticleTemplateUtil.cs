using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.MP.WebSite.Util
{
    public static class WeixinArticleTemplateUtil
    {
        public static string GetArticlePublishStatusInfo(int publishStatus)
        {
            if (publishStatus == 1)
            {
                return "内容发布中，请稍后刷新页面查看";
            }

            if (publishStatus != 0)
            {
                return "发布失败，失败原因“平台审核不通过”";
            }

            return "";
        }
    }
}