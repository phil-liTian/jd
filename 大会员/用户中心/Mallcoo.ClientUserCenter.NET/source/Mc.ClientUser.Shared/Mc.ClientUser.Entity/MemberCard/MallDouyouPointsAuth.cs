using System;
using System.Collections.Generic;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.ClientUser.Entity.MemberCard
{
    /// <summary>
    /// 商场抖音积分授权记录
    /// <para>同一商场（抖音总部账户 + 抖音商场 POI）只保留一条，由商场状态通知与门店范围通知按字段级更新共同维护：
    /// 状态流只写 EffectiveStatus/EffectiveStartTime/EffectiveEndTime/ChangeTime/ChangeMsg，
    /// 名单流只写 ShopList，互不覆盖。未收到状态流时 EffectiveStatus 为空，未收到名单流时 ShopList 为空。</para>
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MallDouyouPointsAuth : IAutoIncr<long>
    {
        /// <summary>
        /// 构造函数，默认写入本地接收时间与正常状态
        /// </summary>
        public MallDouyouPointsAuth()
        {
            CreateTime = UpdateTime = DateTime.Now;
            this.Status = Status.Normal;
        }

        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 抖音来客总部账户ID（通知 account_id）
        /// </summary>
        public string DyAccountId { get; set; }

        /// <summary>
        /// 抖音侧商场POI ID（通知 mall_poi_info.id），与 DyAccountId 共同作为判重键
        /// </summary>
        public string MallRefID { get; set; }

        /// <summary>
        /// 集团ID，由 MallID 反查商场得到，查不到时为 0
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 项目ID，取通知 mall_poi_info.code 转换结果，转换失败为 0
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 生效开始时间（平台时间，仅状态流写入）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? EffectiveStartTime { get; set; }

        /// <summary>
        /// 生效结束时间（平台时间，仅状态流写入）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? EffectiveEndTime { get; set; }

        /// <summary>
        /// 商场开通状态：1待生效 2生效中 3已失效；为空表示未收到开通状态
        /// </summary>
        public int? EffectiveStatus { get; set; }

        /// <summary>
        /// 商场状态变更时间（平台时间，仅状态流写入，用于状态流防乱序）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ChangeTime { get; set; }

        /// <summary>
        /// 变更原因文案（状态流为状态变更原因，名单流为门店范围变更原因）
        /// </summary>
        public string ChangeMsg { get; set; }

        /// <summary>
        /// 可积分门店全量名单，仅名单流写入；为空表示未收到门店通知
        /// </summary>
        public List<ShopAuthInfo> ShopList { get; set; }

        /// <summary>
        /// 首次记录时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间，同时作为本系统通知接收时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }
    }

    /// <summary>
    /// 抖音门店积分授权信息（商场可积分门店名单中的单店记录）
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ShopAuthInfo
    {
        /// <summary>
        /// 抖音侧门店POI ID（通知 scorable_store_list[].id）
        /// </summary>
        public string ShopRefID { get; set; }

        /// <summary>
        /// 猫酷侧商铺ID，取通知 scorable_store_list[].code 转换结果，转换失败为 0
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 门店生效状态：协议未提供逐店状态，落库恒为空，不参与任何判定
        /// </summary>
        public int? EffectiveStatus { get; set; }

        /// <summary>
        /// 门店范围变更时间（平台时间，取通知级 change_time）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ChangeTime { get; set; }

        /// <summary>
        /// 门店范围变更原因文案
        /// </summary>
        public string ChangeMsg { get; set; }

        /// <summary>
        /// 首次记录时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
