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
    /// 集团商场
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MallGroup : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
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

        /// <summary>
        /// 项目类型 1|单项目  2|集团项目
        /// </summary>
        public int ProjectType { get; set; }
        /// <summary>
        /// 集团CRM类型
        /// </summary>
        public CRMType CRMType { get; set; }
        /// <summary>
        /// 私有化CRM集团id
        /// </summary>
        public long PrivateCRMGroupID { get; set; }
        /// <summary>
        /// 集团会员积分模式
        /// </summary>
        public GroupBonusType GroupBonusType { get; set; }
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


        public MallGroup()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }
}
