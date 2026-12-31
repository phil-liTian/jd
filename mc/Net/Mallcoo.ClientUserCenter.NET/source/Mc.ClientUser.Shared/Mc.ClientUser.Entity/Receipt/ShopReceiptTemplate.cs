using Mc.ClientUser.Entity.OutSourcing;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.ClientUser.Entity.Receipt
{
    /// <summary>
    /// 店铺小票模板（一店一配置，成都IFS定制）
    /// MongoDB 索引规划（需运维手工创建）：
    /// 1. ux_mallid_shopid unique：{ MallID:1, ShopID:1 }  一店一配置，Repo 层判重
    ///    必须带 partialFilterExpression:{ Status:1 }（仅对 Status.Normal=1 的文档唯一）
    ///    ——软删（Status.Deleted=-1）文档不占唯一键，否则删除后同店重建必撞 E11000 且无法自愈
    /// 2. ix_mallid：{ MallID:1 }  按商场查询
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ShopReceiptTemplate : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        ///店铺ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        ///店铺名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        ///商家编号（冗余自Shop.ShopCode，随商户选择带出，不可编辑）
        /// </summary>
        public string ShopCode { get; set; }
        /// <summary>
        ///是否商场小票（true=商场统一收银，需POS验真）
        /// </summary>
        public bool IsMallReceipt { get; set; }
        /// <summary>
        ///对内模板图片（必填）
        /// </summary>
        public string InnerTemplatePhoto { get; set; }
        /// <summary>
        ///对内说明（选填）
        /// </summary>
        public string InnerRemark { get; set; }
        /// <summary>
        ///对客模板图片（必填）
        /// </summary>
        public string CustomerTemplatePhoto { get; set; }
        /// <summary>
        ///对客说明/积分说明（选填）
        /// </summary>
        public string CustomerRemark { get; set; }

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
        public ShopReceiptTemplate()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }
}
