using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Api.Response
{
    public class ProductChannelResponse
    {
        /// <summary>
        /// 商品库ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商品库名称
        /// </summary>
        public string Name { get; set; }
    }
}
