using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.ClientApp.WebSite
{
    public class CustomWebViewPage<T> : Raven.AspNet.MvcExtensions.View.CustomWebViewPage<T>
    {
        protected override bool IsAssetsCompress
        {
            get
            {
                if (Request["_debug"] == "1")
                {
                    return false;
                }
                else
                {
                    return WebConfig.IsAssetsCompress;
                }
            }
        }

        /// <summary>
        /// 商场ID
        /// </summary>
        protected long MallID
        {
            get
            {
                return HttpContextData.MallID;
            }
        }

        /// <summary>
        /// 数据来源
        /// </summary>
        protected DataSource DataSource
        {
            get
            {
                return HttpContextData.DataSource;
            }
        }

        public override string StyleUrl(string path)
        {
            return SiteCommon.AbsoluteUrl(base.StyleUrl(path));
        }

        public override string ScriptUrl(string path)
        {
            return SiteCommon.AbsoluteUrl(base.ScriptUrl(path));
        }

        public override void Execute()
        {
        }
    }
}