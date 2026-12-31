using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 批量加入购物车
    /// </summary>
    public class AddShoppingCartBatctRequest
    {
        public long MallID { get; set; }
        public long UserID { get; set; }
        public string WTFont { get; set; }
        public string WCFont { get; set; }
        public string WCFontSize { get; set; }

        public string WTPreImg { get; set; }
        public string WCPreImg { get; set; }
    }
}
