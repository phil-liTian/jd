using Mallcoo.Lib.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ShoppingMall.Mobile.WebSite.Core
{

    public class HttpContextData : Mc.Mobile.WebSite.Util.HttpContextData
    {
        public const string ShopIDKey = "_sid";

        public const string SourceMallIDKey = "sourcemid";

        public const string IsDebugKey = "isDebug";

        /// <summary>
        /// ShopID
        /// </summary>
        public static long? ShopID
        {
            get
            {
                if (HttpContext.Current.Items[ShopIDKey] == null)
                {
                    return null;
                }
                else
                {
                    return long.Parse(HttpContext.Current.Items[ShopIDKey].ToString());
                }
            }
            set
            {
                HttpContext.Current.Items[ShopIDKey] = value;
            }
        }

        /// <summary>
        /// 来源MallID
        /// </summary>
        public static long? SourceMallID
        {
            get
            {
                if (HttpContext.Current.Items[SourceMallIDKey] == null)
                {
                    return null;
                }
                else
                {
                    return long.Parse(HttpContext.Current.Items[SourceMallIDKey].ToString());
                }
            }
            set
            {
                HttpContext.Current.Items[SourceMallIDKey] = value;
            }
        }

        public static string IsDebug {
            get
            {
                if (HttpContext.Current.Items[IsDebugKey] == null)
                {
                    return null;
                }
                else
                {
                    return HttpContext.Current.Items[IsDebugKey].ToString();
                }
            }
            set
            {
                HttpContext.Current.Items[IsDebugKey] = value;
            }
        }
    }
}
