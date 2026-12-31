using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// crm2.0 升级 crm3.0 设置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CrmTwoUpgradeThreeSetting : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 集团Name
        /// </summary>
        public string GroupName { get; set; }

        /// <summary>
        /// 子集团ID
        /// </summary>
        public long SubGroupID { get; set; }

        /// <summary>
        /// 子集团Name
        /// </summary>
        public string SubGroupName { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public List<SubGroupMall> MallList { get; set; }

        /// <summary>
        /// 积分池ID
        /// </summary>
        public long BonusPoolID { get; set; }

        /// <summary>
        /// 会员池ID
        /// </summary>
        public long MemberPoolID { get; set; }

        /// <summary>
        /// 升级状态：0代表默认值（未开始），1代表进行中，2代表升级成功，3代表升级失败
        /// </summary>
        public int UpgradeStatus { get; set; }

        /// <summary>
        /// CRM类型（1：mallcoocrm(云单商场)，2：本地第三方crm，3：mallcoo集团crm2.0,4:本地mallcoocrm(2.0)5:本地mallcoocrm(3.0),6:mallcoo集团crm3.0）
        /// </summary>
        public int CRMType { get; set; }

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
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// 升级详情
        /// </summary>
        public string UpgradeDetails { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 升级进度
        /// </summary>
        public int UpgradeSpeed { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 积分池ID-crm3.0
        /// </summary>
        public long CrmBonusPoolID { get; set; }

        /// <summary>
        /// 会员池ID-crm3.0
        /// </summary>
        public long CrmMemberPoolID { get; set; }

    }

    /// <summary>
    /// 清零详情
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SubGroupMall
    {
        /// <summary>
        /// 清零MallID
        /// </summary>
        public long MallID { get; set; }
               /// <summary>
        /// 商场名称
        /// </summary>
        //[BsonIgnore]
        public string MallName { get; set; }
    }
}
