using Mallcoo.Lib.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace ShoppingMall.Mobile.WebSite.Core
{
    public class CustomWebViewPage<T> : Mc.Mobile.WebSite.Util.CustomWebViewPage<T>
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        protected long? ShopID
        {
            get
            {
                return HttpContextData.ShopID;
            }
        }
    }
}
