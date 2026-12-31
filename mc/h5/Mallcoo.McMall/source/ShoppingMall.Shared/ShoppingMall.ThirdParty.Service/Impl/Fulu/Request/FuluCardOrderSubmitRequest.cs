using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Fulu.Request
{
    /// <summary>
    /// 卡密商品下单
    /// </summary>
    public class FuluCardOrderSubmitRequest
    {
        /// <summary>
        /// 外部订单编号，每次请求必须唯一
        /// </summary>
        public string outOrderNo { get; set; }

        /// <summary>
        /// 商品编号
        /// </summary>
        public long productId { get; set; }

        /// <summary>
        /// 购买数量 1-5000
        /// </summary>
        public long buyNum { get; set; }

        /// <summary>
        /// 外部销售价，使用BigDecimal转String表示
        /// </summary>
        //public string customerPrice { get; set; } = "";

        /// <summary>
        /// 店铺类型（PDD、淘宝、天猫、京东、苏宁、其他；非必填字段，可忽略）
        /// </summary>
        public string shopType { get; set; } = "";

        /// <summary>
        /// 透传字段
        /// </summary>
        public string externalBizId { get; set; } = "";
    }
}
