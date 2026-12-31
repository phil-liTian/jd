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

        /// <summary>
        /// 解决方案key列表
        /// 到综团购解决方案：16，到综会员解决方案：20
        /// 如果为空，则表示未进行任何授权，则前端需要进行第一步授权，取20
        /// 如果只有20，则表示第一步会员解决方案授权成功，第二步团购解决方案待授权
        /// 如果有20和16，则表示已经全部授权
        /// </summary>
        public List<SolutionKeyInfo> SolutionKeys { get; set; }

        /// <summary>
        /// 授权是否成功
        /// </summary>
        public bool AuthSuccess { get; set; }

        /// <summary>
        /// 授权信息
        /// </summary>
        public string AuthMessage { get; set; }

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

    public class SolutionKeyInfo
    {
        /// <summary>
        /// 解决方案key列表
        /// 到综团购解决方案：16，到综会员解决方案：20
        /// 如果为空，则表示未进行任何授权，则前端需要进行第一步授权，取20
        /// 如果只有20，则表示第一步会员解决方案授权成功，第二步团购解决方案待授权
        /// 如果有20和16，则表示已经全部授权
        /// </summary>
        public string SolutionKey { get; set; }

        /// <summary>
        /// 授权时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime AuthTime { get; set; }

    }
}