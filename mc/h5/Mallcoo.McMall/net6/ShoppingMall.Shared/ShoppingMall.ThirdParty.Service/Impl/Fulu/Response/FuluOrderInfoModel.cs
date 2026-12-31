using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Fulu.Response
{
    /// <summary>
    /// 订单详情
    /// </summary>
    public class FuluOrderInfoModel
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
        /// 订单状态：（success：成功，processing：处理中，failed：失败，untreated：未处理）
        /// </summary>
        public string orderState { get; set; }

        /// <summary>
        /// 创建时间 yyyy-MM-dd HH:mm:ss
        /// </summary>
        public string createTime { get; set; }

        /// <summary>
        /// 订单完成时间 yyyy-MM-dd HH:mm:ss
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
        /// 卡密（券码）信息，卡密商品或部分直充商品返回（注意：卡密是密文，需要进行解密使用）；只有当订单的状态是success时，才会返回卡密（券码）信息；
        /// </summary>
        public List<Card> cards { get; set; }

        /// <summary>
        /// 运营商流水号
        /// </summary>
        public string operatorSerialNumber { get; set; }
    }

    public class Card {

        /// <summary>
        /// 卡类型 0.普通卡密 1.二维码 2.短链。当商品类型是卡密时，卡类型只会是0.普通卡密，不会出现1.二维码 2.短链；只有当商品类型是直充时，才会出现这三种类型。
        /// </summary>
        public int cardType { get; set; }

        /// <summary>
        /// 卡号
        /// </summary>
        public string cardNumber { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        public string cardPwd { get; set; }

        /// <summary>
        /// 卡密有效期 yyyy-MM-dd HH:mm:ss
        /// </summary>
        public string cardDeadline { get; set; }
    }
}
