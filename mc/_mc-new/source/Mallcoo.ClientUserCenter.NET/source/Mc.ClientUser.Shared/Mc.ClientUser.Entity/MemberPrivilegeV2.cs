using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 会员特权V2
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MemberPrivilegeV2 : IAutoIncr<long>
    {
        public MemberPrivilegeV2()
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
        /// 权益名称，不超过10个字符
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 副标题，不超过10个字符
        /// </summary>
        public string SubTitle { get; set; }

        /// <summary>
        /// 权益类型
        /// </summary>
        public PrivilegeType PrivilegeType { get; set; }

        /// <summary>
        /// 展示期限是否为长期有效
        /// </summary>
        public bool ShowForever { get; set; }

        /// <summary>
        /// 展示期限开始时间
        /// </summary>
        public DateTime? ShowStartTime { get; set; }

        /// <summary>
        /// 展示期限结束时间
        /// </summary>
        public DateTime? ShowEndTime { get; set; }

        /// <summary>
        /// 排序权重，默认为0。
        /// </summary>
        public int SortNo { get; set; } = 0;

        /// <summary>
        /// 权益是否适用于非会员
        /// </summary>
        public bool SupportNormal { get; set; }

        /// <summary>
        /// 是否包含全部会员等级
        /// </summary>
        public bool IncludeAllCardConfig { get; set; }

        /// <summary>
        /// 会员卡级列表
        /// </summary>
        public List<MemberCardConfigBase> MemberCardConfigs { get; set; }

        /// <summary>
        /// 权益图标
        /// </summary>
        public string IconUrl { get; set; }

        /// <summary>
        /// 权益详情
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 第三方权益Id
        /// </summary>
        public string ThirdPrivilegeId { get; set; }

        /// <summary>
        /// 第三方权益名称
        /// </summary>
        public string ThirdPrivilegeName { get; set; }

        /// <summary>
        /// 第三方权益地址
        /// </summary>
        public string ThirdPrivilegeUrl { get; set; }

        /// <summary>
        /// 权益编号，为营销计划提供
        /// </summary>
        public long MemberPrivilegeNo { get; set; }

        /// <summary>
        /// 特权模板
        /// </summary>
        public PrivilegeTemplate PrivilegeTemplate { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
    }

    /// <summary>
    /// 会员等级精简字段类
    /// </summary>
    public class MemberCardConfigBase
    {
        /// <summary>
        /// 会员等级ID
        /// </summary>
        public long CardConfigId { get; set; }

        /// <summary>
        /// 会员等级名称
        /// </summary>
        public string Title { get; set; }
    }
}
