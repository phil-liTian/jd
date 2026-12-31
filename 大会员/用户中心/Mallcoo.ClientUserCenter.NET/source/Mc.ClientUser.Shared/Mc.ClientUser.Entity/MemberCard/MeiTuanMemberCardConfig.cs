using System;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.ClientUser.Entity.MemberCard
{
    /// <summary>
    /// 美团点评会员卡配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MeiTuanMemberCardConfig : IAutoIncr<long>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public MeiTuanMemberCardConfig()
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
        /// 是否启用美团点评会员卡功能
        /// </summary>
        public bool IsEnabled { get; set; }
        
        /// <summary>
        /// 美团门店ID
        /// </summary>
        public string MeiTuanPoiId { get; set; }

        /// <summary>
        /// 美团店铺名称
        /// </summary>
        public string MeiTuanName { get; set; }

        /// <summary>
        /// 美团门店ID（混淆）
        /// </summary>
        public string OpMeiTuanPoiId { get; set; }

        /// <summary>
        /// 美团门店ID（混淆）获取失败原因
        /// </summary>
        public string OpMeiTuanPoiIdErrMsg { get; set; }

        /// <summary>
        /// 点评门店ID
        /// </summary>
        public string DianPingPoiId { get; set; }
        
        /// <summary>
        /// 点评门店ID（混淆）
        /// </summary>
        public string OpDianPingPoiId { get; set; }

        /// <summary>
        /// 点评门店ID（混淆）获取失败原因
        /// </summary>
        public string OpDianPingPoiIdErrMsg { get; set; }

        /// <summary>
        /// 是否启用美团点评支付即积分
        /// </summary>
        public bool IsEnablePointAuth { get; set; }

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