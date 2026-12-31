using Mc.Custom.Enum;
using Mc.Custom.Enum.InnerAuth;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.InnerAuth
{
    /// <summary>
    /// 吾悦组织信息
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class WYOrganization : LBaseMPEntity
    {
        /// <summary>
        /// 关联的集团或者商场ID
        /// </summary>
        public long RelatedID { get; set; } = 0;

        /// <summary>
        /// 外部组织编号
        /// </summary>
        public string OrgID { get; set; }

        /// <summary>
        /// 外部组织编名称
        /// </summary>
        public string OrgName { get; set; }

        /// <summary>
        /// 组织层级
        /// </summary>
        public OrgLevel OrgLevel { get; set; } = OrgLevel.Unknow;

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; } = Mc.Mall.Enum.Status.Normal;

        /// <summary>
        /// 组织层级
        /// </summary>
        public string DeptLevel { get; set; }
        /// <summary>
        /// 父级ID
        /// </summary>
        public string SuperiorHid { get; set; }
        /// <summary>
        /// 组织类型
        /// </summary>
        public string DeptType { get; set; }

        public int DisplayNumber { get; set; }
        /// <summary>
        /// 是否下属组织
        /// </summary>
        [BsonIgnore]
        public int IsSync { get; set; }

        /// <summary>
        /// 商场List
        /// </summary>
        public List<SimpleMallModel> MallList { get; set; }
        /// <summary>
        /// 用于反查
        /// </summary>
        public List<long> QueryMallIDList { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public virtual DateTime LastUpdateTime { get; set; }

        /// <summary>
        /// 完整组织
        /// </summary>
        public string FullOrg { get; set; }

    }
}
