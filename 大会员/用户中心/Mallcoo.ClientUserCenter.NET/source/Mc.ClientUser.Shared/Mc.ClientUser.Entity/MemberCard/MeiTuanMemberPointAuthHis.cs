using System;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.ClientUser.Entity.MemberCard
{
    /// <summary>
    /// 美团点评会员卡无感积分授权记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MeiTuanMemberPointAuthHis : IAutoIncr<long>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public MeiTuanMemberPointAuthHis()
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
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 请求唯一ID
        /// </summary>
        public string UniqueId { get; set; }

        /// <summary>
        /// 平台用户ID（混淆）
        /// </summary>
        public string OpUserId { get; set; }

        /**
         * 三方会员卡号ID, 关联到mallCardDistributeRecord.RefID，MallCardSNS.RefID
         */
        public string MemberCard { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 所属平台，美团-MT，大众点评-DP
        /// </summary>
        public string Source { get; set; }

        /// <summary>
        /// snstype
        /// </summary>
        public SNSType SNSType { get; set; }

        /// <summary>
        /// 美团门店id（混淆）
        /// </summary>
        public string OpPoiId { get; set; }

        /// <summary>
        /// 会员卡方案适用门店三方编码
        /// </summary>
        public string PlanShopExternalCode { get; set; }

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
}