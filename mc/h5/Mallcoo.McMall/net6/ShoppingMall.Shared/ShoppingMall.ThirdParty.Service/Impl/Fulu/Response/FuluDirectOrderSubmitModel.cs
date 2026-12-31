using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Fulu.Response
{
    /// <summary>
    /// 直充商品下单
    /// </summary>
    public class FuluDirectOrderSubmitModel
    {
        /// <summary>
        /// 订单编号
        /// </summary>
        public string orderNo { get; set; }

        /// <summary>
        /// 外部订单号，每次请求必须唯一
        /// </summary>
        public string outOrderNo { get; set; }

        /// <summary>
        /// 商品Id
        /// </summary>
        public int productId { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string productName { get; set; }

        /// <summary>
        /// 充值账号
        /// </summary>
        public string chargeAccount { get; set; }

        /// <summary>
        /// 购买数量
        /// </summary>
        public int buyNum { get; set; }

        /// <summary>
        /// 3-卡密 4-直充
        /// </summary>
        public int orderType { get; set; }

        /// <summary>
        /// 交易单价
        /// </summary>
        public string orderPrice { get; set; }

        /// <summary>
        /// 订单状态：（success：成功，processing：处理中，failed：失败，untreated：未处理）
        /// </summary>
        public string orderState { get; set; }

        /// <summary>
        /// 创建时间 yyyy-MM-dd HH:mm:ss
        /// </summary>
        public string createTime { get; set; }

        /// <summary>
        /// 订单完成时间，查单接口返回
        /// </summary>
        public string finishTime { get; set; }

        /// <summary>
        /// 充值区
        /// </summary>
        public string area { get; set; }

        /// <summary>
        /// 充值服
        /// </summary>
        public string server { get; set; }

        /// <summary>
        /// 计费方式
        /// </summary>
        public string type { get; set; }

        /// <summary>
        /// 运营商流水号
        /// </summary>
        public string operatorSerialNumber { get; set; }
    }
}
