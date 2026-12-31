using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel
{
    /// <summary>
    /// 运费信息
    /// </summary>
    public class OrderConfirmDeliverBModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 渠道ID
        /// </summary>
        public long ChannelID { get; set; }
        /// <summary>
        /// 包含的商品的ID
        /// </summary>
        public HashSet<long> ProductIDList { get; set; }

        /// <summary>
        /// 包含的京东商品的sku，Key为商品组code，List为skus
        /// Iteml为skuID
        /// Item2为购买数量
        /// Item3为成本价
        /// </summary>
        public Dictionary<long,List<Tuple<string,int,decimal?>>> JDSkus { get; set; }

        /// <summary>
        /// 是否包邮
        /// </summary>
        public ShoulderFreightType ShoulderFreightType { get; set; }

        /// <summary>
        /// 满额包邮方式
        /// </summary>
        public SatisfyPinkageType SatisfyPinkageType { get; set; }

        /// <summary>
        /// 配送方式
        /// </summary>
        public TransportFormType TransportForm { get; set; }

        /// <summary>
        /// 第三方商品来源
        /// </summary>
        public ProductSource3TP SourceType { get; set; }

        /// <summary>
        /// 运送方式
        /// </summary>
        public DeliverType DeliverType { get; set; }

        /// <summary>
        /// 原金额
        /// </summary>
        public decimal OrlAmount { get; set; }

        /// <summary>
        /// 单位金额
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 京东速配运费/第三方运费
        /// </summary>
        public decimal JDSendAmount { get; set; }

        /// <summary>
        /// 单位金额转换的积分
        /// </summary>
        public decimal AmountToBonus { get; set; }

        /// <summary>
        /// 商品数量（计算方式：商品1数量 + 商品2数量 + ……）
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Sku总价总和（计算方式：选中规格1总价 * 选中规格1数量 + 选中规格2总价 * 选中规格2数量 + ……）
        /// </summary>
        public decimal SumSkuMarketPrice { get; set; }

        /// <summary>
        /// 运费模板详情
        /// </summary>
        public DeliverTemplateDetail DeliverTemplateDetail { get; set; }

        /// <summary>
        /// 京东速配校验失败code
        /// </summary>
        public int JDSendCheckCode { get; set; }

        /// <summary>
        /// 京东速配校验失败原因
        /// </summary>
        public string JDSendCheckMessage { get; set; }


        /// <summary>
        /// 商品是否需要预约
        /// </summary>
        public bool PrePickUp { get; set; }

        /// <summary>
        /// 提货地点
        /// </summary>
        public List<PickUpConfigModel> PickUpList { get; set; }


        /// <summary>
        /// 构造函数
        /// </summary>
        public OrderConfirmDeliverBModel()
        {
            Amount = 0;
            Quantity = 0;
            PickUpList=new List<PickUpConfigModel>();
        }
    }
}
