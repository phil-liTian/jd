using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity.OutSourcing
{
    /// <summary>
    /// 小票审核规则配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class RVShopRuleConfig : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 商户是否参与消费积分
        /// </summary>
        public bool IsParticipateBonus { get; set; }
        /// <summary>
        /// 是否启用
        /// </summary>
        public bool IsEnable { get; set; }
        /// <summary>
        /// 商户审核规则描述
        /// </summary>
        public string ReplyRuleDesc { get; set; }
        /// <summary>
        /// 商户可积分小票集合
        /// </summary>
        public List<ShopReceiptConfig> ShopCanBonusReceiptList { get; set; }
        /// <summary>
        /// 商户不可以积分小票集合
        /// </summary>
        public List<ShopReceiptConfig> ShopNoBonusReceiptList { get; set; }
        /// <summary>
        /// 商户小票指引(用户侧)
        /// </summary>
        public List<ShopTicketGuide> ShopTicketGuideList { get; set; }
        #region 小票审核V5
        /// <summary>
        /// 商户积分类型
        /// </summary>
        public ShopBonusType ShopBonusType { get; set; }
        /// <summary>
        /// 金额限制-不超过
        /// </summary>
        public double NoMoreLimitAmonut { get; set; }
        /// <summary>
        /// 金额限制-不超过-商户积分规则类型
        /// </summary>
        public ShopBonusRuleType NoMoreShopBonusType { get; set; }
        /// <summary>
        /// 金额限制-不超过-规则描述
        /// </summary>
        public string NoMoreLimitAmonutDesc { get; set; }
        /// <summary>
        /// 金额限制-超过
        /// </summary>
        public double MoreLimitAmonut { get; set; }
        /// <summary>
        /// 金额限制-超过-商户积分规则类型
        /// </summary>
        public ShopBonusRuleType MoreShopBonusType { get; set; }
        /// <summary>
        /// 金额限制-超过-规则描述
        /// </summary>
        public string MoreLimitAmonutDesc { get; set; }
        /// <summary>
        /// 是否流水号去重
        /// </summary>
        public bool IsSerialNumRemoveDuplicate { get; set; }
        /// <summary>
        /// 积分规则指引（用户侧）
        /// </summary>
        public string BonusRuleGuideDefinition { get; set; }
        /// <summary>
        /// (不)可积分票类型定义
        /// </summary>
        public string BonusTicketTypeDefinition { get; set; }
        /// <summary>
        /// (不)计入积分金额类型定义
        /// </summary>
        public string IncludedBonusAmountTypeDefinition { get; set; }
        /// <summary>
        /// 消费金额取值
        /// </summary>
        public string ConsumeAmountDefinition { get; set; }
        /// <summary>
        /// 消费时间取值
        /// </summary>
        public string ConsumeTimeDefinition { get; set; }
        /// <summary>
        /// 流水号取值
        /// </summary>
        public string SerialNumberDefinition { get; set; }
        /// <summary>
        /// 流水号位数限制
        /// </summary>
        public int SerialNumLimit { get; set; }
        #endregion
        #region 基础字段
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public RVShopRuleConfig()
        {
            ShopCanBonusReceiptList = new List<ShopReceiptConfig>();
            ShopNoBonusReceiptList = new List<ShopReceiptConfig>();
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }

    /// <summary>
    /// 商户小票配置（商户是否可积分小票）
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ShopReceiptConfig : IAutoIncr<long>
    {
        [BsonId]
        /// <summary>
        ///编号
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 缩略图
        /// </summary>
        public string Thumbnail { get; set; }
        /// <summary>
        /// 模板编号
        /// </summary>
        public string TemplateNumber { get; set; }
    }
    /// <summary>
    /// 商户小票配置（商户是否可积分小票）
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ShopTicketGuide : IAutoIncr<long>
    {
        [BsonId]
        /// <summary>
        ///编号
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 缩略图
        /// </summary>
        public string Thumbnail { get; set; }
        /// <summary>
        /// 模板编号
        /// </summary>
        public string ShopTicketGuideRemark { get; set; }
    }
}
