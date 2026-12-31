using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 交易单拓展表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OrderTradeExpand : Repository.IEntity.IAutoIncr<long>
    {

        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 交易单ID
        /// </summary>
        public long OrderTradeID { get; set; }

        #region 商品积分金额换算比率
        /// <summary>
        /// 商品积分金额换算比率（金额）
        /// </summary>
        public decimal ProductMoney { get; set; }
        /// <summary>
        /// 商品积分金额换算比率（积分）
        /// </summary>
        public decimal ProductBonus { get; set; }


        #endregion

        /// <summary>
        /// 京东国际/京东全球购 商户ID
        /// </summary>
        public long JDInternationalShopID { get; set; }


        /// <summary>
        /// 腾讯广告 标识(昂捷定制)
        /// </summary>
        public string GdtVid { get; set; }

        /// <summary>
        /// 隐私协议类型 1 西瓜券隐私协议
        /// </summary>
        public int AgreementType { get; set; }
        public OrderTradeExpand()
        {
        }

        public OrderTradeExpand(long mallID, long orderTradeID, decimal productMoney, decimal productBonus)
        {
            MallID = mallID;
            OrderTradeID = orderTradeID;
            ProductMoney = productMoney;
            ProductBonus = productBonus;
        }
    }
}
