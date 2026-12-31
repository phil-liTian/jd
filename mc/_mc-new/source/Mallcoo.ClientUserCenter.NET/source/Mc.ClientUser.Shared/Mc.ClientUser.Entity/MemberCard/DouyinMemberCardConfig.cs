using System;
using System.Collections.Generic;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.ClientUser.Entity.MemberCard
{
    /// <summary>
    /// 抖音会员卡配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DouyinMemberCardConfig : IAutoIncr<long>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public DouyinMemberCardConfig()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }
        
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 用户会员业务池ID
        /// </summary>
        public long UserBusinessID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }


        /// <summary>
        /// 配置类型 1表示集团层 2表示商场层
        /// </summary>
        public int ConfigType { get; set; }

        /// <summary>
        /// 开启状态
        /// </summary>
        public bool IsOpen { get; set; }

        /// <summary>
        /// 抖音来客品牌ID
        /// </summary>
        public string AccountId { get; set; }

        /// <summary>
        /// 默认商场ID
        /// </summary>
        public long DefaultMallId { get; set; }

        /// <summary>
        /// 抖音门店ID与商场ID映射
        /// </summary>
        public List<PoiMallConfig> PoiMallMapping { get; set; }

        #region 基础字段
        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }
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
        #endregion
         
    }

    /// <summary>
    /// 抖音门店ID与商场ID映射
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PoiMallConfig
    {
        /// <summary>
        /// 抖音门店ID
        /// </summary>
        public string PoiId { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 抖音主播ID
        /// </summary>
        public string DouYinId { get; set; }
    }
}