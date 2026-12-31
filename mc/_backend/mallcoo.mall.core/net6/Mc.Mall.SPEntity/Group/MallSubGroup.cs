using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 子集团商场
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MallSubGroup : IAutoIncr<long>
    { /// <summary>
      ///自增主键
      /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }
        /// <summary>
        /// 集团名称
        /// </summary>
        public string GroupName { get; set; }
        /// <summary>
        /// 组织名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///英文名称
        /// </summary>
        public string ENName { get; set; }

        /// <summary>
        ///地址
        /// </summary>
        public string Address { get; set; }
        /// <summary>
        ///所在城市
        /// </summary>
        public string City { get; set; }
        /// <summary>
        /// 所在区县
        /// </summary>
        public string District { get; set; }

        /// <summary>
        ///联系电话
        /// </summary>
        public string Telphone { get; set; }

        /// <summary>
        ///LOGO
        /// </summary>
        public string Logo { get; set; }

        /// <summary>
        /// 简介  
        /// </summary>
        public string Desc { get; set; }
        #region 通用字段
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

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
        #endregion

        /// <summary>
        /// 集团商场（商场集团关系表）信息ID
        /// </summary>
        public long ProjectConfigID { get; set; }
        /// <summary>
        /// 对应的业务池ID
        /// </summary>
        public long BusinessPoolID { get; set; }
        public MallSubGroup()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }
}
