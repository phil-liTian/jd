using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.ClientUser.Entity
{

    /// <summary>
    /// crm1.0 升级 crm3.0 设置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CrmOneUpgradeThreeSetting : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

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
    }
}