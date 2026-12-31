using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.TiktokApplet.Request
{
    /// <summary>
    /// 商品审核通知内容
    /// </summary>
    public class TiktokProductSyncRequest: TiktokNotifyBaseRequest
    {

        /// <summary>
        /// 商品ID
        /// </summary>
        public string product_id { get; set; }

        /// <summary>
        /// 审核状态，枚举如下 PASS: 通过 FAIL: 失败
        /// </summary>
        public string status { get; set; }

        /// <summary>
        /// 审核失败原因
        /// </summary>
        public string reason { get; set; }


        public string operate_type { get; set; }
    }
}
