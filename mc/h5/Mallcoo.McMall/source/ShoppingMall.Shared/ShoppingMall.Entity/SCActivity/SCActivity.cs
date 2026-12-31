using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.SCActivity;
using System;
using System.Collections.Generic;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 电商补差
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SCActivity : Repository.IEntity.IAutoIncr<long>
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
        ///  补差优惠项目 1|优惠券 2| 秒杀 3|满减 4|拼团 5|勋章
        /// </summary>
        public RefType RefType { get; set; }

        /// <summary>
        /// 补差关联活动ID，指优惠活动ID、秒杀活动ID，满减活动ID
        /// </summary>
        public long RefID { get; set; }

        /// <summary>
        /// 补差活动开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ActivityStartTime { get; set; }

        /// <summary>
        /// 补差活动结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ActivityEndTime { get; set; }

        /// <summary>
        ///  补差类型 1| 按商场统一比例 2| 按商户设置比例
        /// </summary>
        public SCRateType SCRateType { get; set; }

        /// <summary>
        /// 商场统一补差比例，仅当SCType=1时有效
        /// </summary>
        public double SCMallRate { get; set; }

        /// <summary>
        /// 商户补差比例
        /// </summary>
        public List<SCShopRate> SCShopRateList { get; set; }

        /// <summary>
        /// SKU补差比例
        /// </summary>
        public List<SCSkuRate> SCSkuRateList { get; set; }

        /// <summary>
        /// 是否上线： true|已上线，false|已下线
        /// </summary>
        public bool IsOnline { get; set; }
        
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        #region other
        /// <summary>
        /// 排序
        /// </summary>
        public long Rank { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }
        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public SCActivity()
        {
            CreateTime = DateTime.Now;
            UpdateTime = CreateTime;
            Status = Status.Normal;

            SCShopRateList = new List<SCShopRate>();
            SCSkuRateList = new List<SCSkuRate>();
        }
    }

    /// <summary>
    /// 商户补差比例
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SCShopRate
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 比例
        /// </summary>
        public double Rate { get; set; }
    }

    /// <summary>
    /// Sku补差比例
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SCSkuRate
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商品规格属性Ids
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 比例
        /// </summary>
        public double Rate { get; set; }
    }
}
