using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;


namespace Mc.ClientUser.Entity.MemberCard
{

    [BsonIgnoreExtraElements]
    public class DouyinUserSNSInfo : IAutoIncr<long>
    {

        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 抖音用户唯一标识
        /// </summary>
        public string OpenId { get; set; }

        /// <summary>
        /// 抖音商户ID
        /// </summary>
        public string PoiId { get; set; }

        /// <summary>
        /// 抖音品牌商ID
        /// </summary>
        public string AccountId { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long ProjectConfigID { get; set; }

        /// <summary>
        /// 是否新会员
        /// </summary>
        public bool? IsNewMember { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 抖音主播ID
        /// </summary>
        public string DouYinId { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long? GroupID { get; set; }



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


        public DouyinUserSNSInfo()
        {
            CreateTime = UpdateTime = DateTime.Now;
            this.Status = Status.Normal;
        }
    }
}
