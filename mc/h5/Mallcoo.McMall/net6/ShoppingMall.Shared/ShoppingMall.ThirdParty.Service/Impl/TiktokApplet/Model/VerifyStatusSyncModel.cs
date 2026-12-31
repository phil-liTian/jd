using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Model
{
    /// <summary>
    /// 核销通知
    /// </summary>
    public class VerifyStatusSyncModel : TiktokAppletBaseModel
    {

        /// <summary>
        /// 每张券的核销结果通知
        /// </summary>
        public List<VerifyResult> verify_results { get; set; }
    }

    public class VerifyResult
    {

        /// <summary>
        /// 核销时间，13 位毫秒级时间戳
        /// </summary>
        public long verify_time { get; set; }

        /// <summary>
        /// 交易系统里对应的商品单 id
        /// </summary>
        public string item_order_id { get; set; }

        /// <summary>
        /// 代表一张券码的标识
        /// </summary>
        public string certificate_id { get; set; }

        /// <summary>
        /// 代表券码一次核销的唯一标识。开发者可用于撤销核销
        /// </summary>
        public string verify_id { get; set; }
    }
}
