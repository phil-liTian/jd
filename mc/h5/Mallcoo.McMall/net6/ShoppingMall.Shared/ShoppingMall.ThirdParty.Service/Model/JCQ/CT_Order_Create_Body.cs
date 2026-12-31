using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.JCQ
{
    public class CT_Order_Create_Body
    {
        /// <summary>
        /// 京东订单号
        /// </summary>
        public long orderId { get; set; }

        /// <summary>
        /// 直接父单号，没拆单值为0；如，订单A拆成B和C，订单B再拆成D和E， 订单E的订单创建消息为：dParentOrderId的值为B，rootOrderId的值为A；
        /// </summary>
        public long dParentOrderId { get; set; }

        /// <summary>
        /// 顶级父单号，没拆单值为0 [TODO: 这种情况很少见，本次暂不处理]
        /// </summary>
        public long rootOrderId { get; set; }

        /// <summary>
        /// 渠道订单号
        /// </summary>
        public string channelOrderId { get; set; }

        /// <summary>
        /// 是否有效：1有效，0无效。如果无效，说明订单已取消
        /// </summary>
        public int yn { get; set; }

        /// <summary>
        /// 订单创建时间
        /// </summary>
        public string createTime { get; set; }

        /// <summary>
        /// 订单总应付金额（包含订单运费金额） 单位：元
        /// </summary>
        public decimal totalFee { get; set; }

        /// <summary>
        /// 订单运费金额 单位：元
        /// </summary>
        public string freightFee { get; set; }

        /// <summary>
        /// 商品详情
        /// </summary>
        public List<CT_Order_Sku> skuList { get; set; }
    }

    /// <summary>
    /// 商品详情
    /// [部分字段未接入，具体请参考JCQ文档]
    /// </summary>
    public class CT_Order_Sku
    {
        public long skuId { get; set; }

        public string skuName { get; set; }

        public string quantity { get; set; }

    }
}
