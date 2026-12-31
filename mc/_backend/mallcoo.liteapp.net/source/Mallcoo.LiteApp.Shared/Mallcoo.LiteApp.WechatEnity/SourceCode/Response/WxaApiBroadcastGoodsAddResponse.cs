using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    /// <summary>
    /// 商品添加接口返回结果
    /// </summary>
    public class WxaApiBroadcastGoodsAddResponse : BaseResponse
    {
        /// <summary>
        /// 商品ID
        /// </summary>
        public long goodsId { get; set; }

        /// <summary>
        /// 审核单ID
        /// </summary>
        public long auditId { get; set; }
    }
}
