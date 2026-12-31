using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class GetLabelActivityRequest
    {
        public long MallId { get; set; }

        public long ShopId { get; set; }

        /// <summary>
        /// 活动Id
        /// </summary>
        public long Id { get; set; }
    }
}
