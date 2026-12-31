using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Attributes;
using Mc.Park.Enum;

using Repository.IEntity;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 消费优惠配置，每个等级拥有一个配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ParkPurchaseBenefits : IAutoIncr<long>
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
        /// 车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 是否含有消费优惠
        /// </summary>
        public bool isHavePurchase { get; set; }

        /// <summary>
        /// 优惠单位（金额优惠=0，时长优惠=1）
        /// </summary>
        public MallAllowanceType DeductionUnit { get; set; }

        /// <summary>
        /// 按会员等级设置不同的消费优惠等级
        /// </summary>
        public List<PurchaseBenefitItem> PurchaseBenefitItems { get; set; }

        /// <summary>
        /// 是否含有扫码添加消费小票功能
        /// </summary>
        public bool isHaveScanCode { get; set; }

        #region 创建更新信息及状态
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        #endregion
        public ParkPurchaseBenefits()
        {
            MallID = 0;
            ParkID = 0;
            isHavePurchase = false;
            DeductionUnit = 0;
            PurchaseBenefitItems = new List<PurchaseBenefitItem>();
            isHaveScanCode = false;
        }
    }


    /// <summary>
    /// 设置消费-优惠比
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class PurchaseBenefitItem
    {
        /// <summary>
        /// 会员等级Id
        /// </summary>
        public long MemberID { get; set; }

        /// <summary>
        /// 会员等级
        /// </summary>
        public string MemberLevel { get; set; }

        /// <summary>
        /// 每日上限 0为不限
        /// </summary>
        public int UpperLimitByDay { get; set; }

        /// <summary>
        /// 消费-优惠比
        /// </summary>
        public List<PurchaseBenefitRatio> purchaseBenefitRatio { get; set; }

        public PurchaseBenefitItem()
        {
            UpperLimitByDay = 0;
            purchaseBenefitRatio = new List<Entity.PurchaseBenefitRatio>();
        }
    }

    /// <summary>
    /// 设置消费-优惠比
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class PurchaseBenefitRatio
    {
        /// <summary>
        /// 消费金额
        /// </summary>
        public int PurchaseLevel { get; set; }

        /// <summary>
        /// 优惠多少
        /// </summary>
        public int Discount { get; set; }

        public PurchaseBenefitRatio()
        {
            PurchaseLevel = 0;
            Discount = 0;
        }
    }
}
