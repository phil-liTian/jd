using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class FocusPhotosSearch
    {
        public long MallID { get; set; }

        public long ShopID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public FocusPhotosType FocusPhotosType { get; set; }
    }
}
