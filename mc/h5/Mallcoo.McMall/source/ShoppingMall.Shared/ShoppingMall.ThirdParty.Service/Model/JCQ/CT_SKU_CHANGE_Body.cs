using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.JCQ
{
    public class CT_SKU_CHANGE_Body
    {
        /// <summary>
        /// 京东商品编号
        /// </summary>
        public long skuId { get; set; }

        /// <summary>
        /// 0-删除（京东商品删除） 1-新增 2-修改 3-删除恢复（京东商品删除恢复）
        /// </summary>
        public int type { get; set; }

        public long channelId { get; set; }

        public long customerId { get; set; }

        public string timestamp { get; set; }

    }
}
