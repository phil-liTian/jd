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
    /// 订单明细拓展表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OrderDetailExpand : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单详情Id
        /// </summary>
        public long OrderDetailID { get; set; }
        /// <summary>
        /// 商品来源渠道类型
        /// </summary>
        public ChannelTypeEnum ChannelType { get; set; }

        /// <summary>
        /// 商品来源渠道码
        /// </summary>
        public string ChannelCode { get; set; }

        /// <summary>
        /// 发票—商品分类
        /// </summary>
        public string TaxCategoryCode { get; set; }

        /// <summary>
        /// 发票—商品编码
        /// </summary>
        public long TaxProductCode { get; set; }
        /// <summary>
        /// 税率
        /// </summary>
        public double Tax { get; set; }

        /// <summary>
        /// 开票金额
        /// </summary>
        public double TaxAmount { get; set; }

        /// <summary>
        /// 开票商品数量
        /// </summary>
        public int TaxQuantity { get; set; }

        /// <summary>
        /// 是否可以开票
        /// </summary>
        public bool IsTax { get; set; }

        #region 抽佣相关记录
        /// <summary>
        /// 是否抽佣
        /// </summary>
        public bool IsBrokerageShare { get; set; }
        /// <summary>
        /// 商场抽佣比例（MallBrokerageScale）（百分比）
        /// </summary>
        public double MBScale { get; set; }

        /// <summary>
        /// 商场抽佣金额（MallBrokerageAmount）（元）
        /// </summary>
        public double MBAmount { get; set; }

        /// <summary>
        /// 平台抽佣比例（PlatformBrokerageScale）（百分比）
        /// </summary>
        public double PBScale { get; set; }

        /// <summary>
        /// 平台抽佣金额（PlatformBrokerageAmount）（元）
        /// </summary>
        public double PBAmount { get; set; }


        /// <summary>
        /// 关联第三方sku
        /// </summary>
        public List<ThirdSku> ThirdSkuList { get; set; }

        #endregion

        #region 虚拟商品
        /// <summary>
        /// 平台限制 如 ProductPlatform 为1  则表示 1 限制下单人手机号  2 不限制
        /// </summary>
        public PlatformLimitTypeEnum PlatformLimitType { get; set; }

        /// <summary>
        /// 充值手机号
        /// </summary>
        public string RechargeMobile { get; set; }
        #endregion

        #region 物流模板相关信息
        /// <summary>
        /// 运输模板ID
        /// </summary>
        public long DeliverTemplateID { get; set; }

        /// <summary>
        /// 是否包邮
        /// </summary>
        public ShoulderFreightType ShoulderFreightType { get; set; }

        /// <summary>
        /// 满额包邮方式
        /// </summary>
        public SatisfyPinkageType SatisfyPinkageType { get; set; }
        #endregion

        #region other
        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        #endregion

        public OrderDetailExpand()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            ChannelType = ChannelTypeEnum.DGP;
            ThirdSkuList = new List<ThirdSku>();
        }
    }
}
