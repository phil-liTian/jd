using System;
using System.Collections.Generic;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.ClientUser.Entity.MemberCard
{
    /// <summary>
    /// 商场抖音积分范围规则（只读）
    /// <para>由 mc-member 后台配置写入，一个项目一条，本服务只读取用于消费积分资格判定，不做任何写入。</para>
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MallDouyinPointsRule : IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 项目ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 积分商品类型集合：1普通团购商品 2多次核销 3商场权益包 4纯买单/买单尾款
        /// </summary>
        public List<int> ProductTypeList { get; set; }

        /// <summary>
        /// 履约方式及其商户范围，含未勾选方式的保留名单
        /// </summary>
        public List<DouyinFulfillmentInfo> FulfillmentList { get; set; }

        /// <summary>
        /// 本项目无感积分开关；招商侧不校验该开关，保留字段与配置侧口径一致
        /// </summary>
        public bool PointsEnabled { get; set; }

        /// <summary>
        /// 商场核销是否积分
        /// </summary>
        public bool OpenMallPoints { get; set; }

        /// <summary>
        /// 商场核销承接商户（猫酷商户ID）
        /// </summary>
        public long? DefaultShopID { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }
    }

    /// <summary>
    /// 积分履约方式及其商户范围（对应配置侧 FulfillmentInfo）
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DouyinFulfillmentInfo
    {
        /// <summary>
        /// 履约方式：1即送 2非即送（抖音协议口径）
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 本次是否勾选；false 表示保留名单但不参与积分判定
        /// </summary>
        public bool? Enabled { get; set; }

        /// <summary>
        /// 商户范围类型：1全部商户 2指定商户
        /// </summary>
        public int? JoinType { get; set; }

        /// <summary>
        /// 参与商户集合，JoinType=2 时有效
        /// </summary>
        public List<long> ShopIdList { get; set; }
    }
}
