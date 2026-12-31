using Mc.Mall.Enum;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    /// <summary>
    /// 提交订单 传入实体
    /// </summary>
    public class OrderSubmitSModel
    {
        public long MallID { get; set; }
        public long UserID { get; set; }
        public string UserName { get; set; }
        public string Mobile { get; set; }
        /// <summary>
        /// 用户用户购物车IDs
        /// </summary>
        public string ShoppingCartIdsStr { get; set; }
        /// <summary>
        /// 用户收货地址ID
        /// </summary>
        public long? AddrId { get; set; }

        public List<OrderProductSModel> ProductModelList { get; set; }

        /// <summary>
        /// 提交标识
        /// </summary>
        public string Guid { get; set; }
        /// <summary>
        /// 支付完成跳转地址
        /// </summary>
        public string CompletePay_Url { get; set; }
        /// <summary>
        /// 支付超时时间（单位：分钟）
        /// </summary>
        public int Pay_ExpireMintues { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        public string IdentityName { get; set; }
        /// <summary>
        /// 身份证号
        /// </summary>
        public string IdentityNo { get; set; }

        /// <summary>
        /// 来源
        /// </summary>
        public DataSource DataSource { get; set; }

        /// <summary>
        /// 优惠组件信息
        /// </summary>
        public string promotionData { get; set; }

        /// <summary>
        /// 订单类型，用来标注是普通订单、拼团订单、秒杀订单等
        /// </summary>
        public OrderType OrderType { get; set; }

        /// <summary>
        /// 用户发票信息Id
        /// </summary>
        public long UserInvoiceId { get; set; }

        /// <summary>
        /// 订阅消息 用户授权Id
        /// </summary>
        public string MsgAuthApplyId { get; set; }

        /// <summary>
        /// 腾讯广告 标识(昂捷定制)
        /// </summary>
        public string GdtVid { get; set; }


        /// <summary>
        /// 充值手机号--虚拟商品 充值类商品
        /// </summary>
        public string RechargeMobile { get; set; }

        /// <summary>
        /// 授权协议类型  1 西瓜券协议
        /// </summary>
        public int AgreementType { get; set; }

        /// <summary>
        /// 配送信息--餐饮专享
        /// </summary>
        public DeliveryMode DeliveryInfo { get; set; }


        /// <summary>
        /// 充值信息集合
        /// </summary>
        public List<RechargeItem> RechargeList { get; set; }

        /// <summary>
        /// 使用积分抵现 积分数
        /// </summary>
        public decimal UseBonus { get; set; }
    }

    /// <summary>
    /// 拥有的支付方式
    /// </summary>
    public class HavePay
    {
        /// <summary>
        /// 是否需要支付现金（true：需要）
        /// </summary>
        public bool HaveCash { get; set; }

        /// <summary>
        /// 是否需要支付积分（true：需要）
        /// </summary>
        public bool HavePoint { get; set; }

        public HavePay()
        {
            HaveCash = false;
            HavePoint = false;
        }
    }

    public class PromotionData {
        /// <summary>
        /// 订单记录字段
        /// </summary>
        public string OrderRecord { get; set; }
        /// <summary>
        /// 优惠项编号
        /// </summary>
        public string RightsID { get; set; }
       /// <summary>
       /// 优惠项名称
       /// </summary>
        public string RightsName { get; set; }
        /// <summary>
        /// 优惠类型 0 金额 1 时长
        /// </summary>
        public int RightsType { get; set; }

        /// <summary>
        /// 优惠金额 单位分
        /// </summary>
        public int Amount { get; set; }

        public int Minutes { get; set; }
    }
}
