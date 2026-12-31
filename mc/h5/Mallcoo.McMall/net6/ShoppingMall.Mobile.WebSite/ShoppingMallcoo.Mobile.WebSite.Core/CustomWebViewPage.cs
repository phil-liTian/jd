using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ShoppingMall.Mobile.WebSite.Core
{
    public class CustomWebViewPage<T> : Mc.Mobile.WebSite.Util.CustomWebViewPage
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
