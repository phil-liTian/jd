using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Open.Business.Model.JD
{
    public class UpdateSkuRequest
    {
        /// <summary>
        /// SKU ID
        /// </summary>
        public string skuId { get; set; }

        public string id { get; set; }

        public string time { get; set; }

        /// <summary>
        /// 消息类型：2：商品价格变更 4：商品上下架变更 16：商品信息变更 6.商品添加、删除
        /// </summary>
        public int type { get; set; }

        /// <summary>
        ///  state : 状态（type=4，0 下架  1 上架；type=6，1添加，2删除）
        /// </summary>
        public int state { get; set; }
        
    }
}
