using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Entity
{
    /// <summary>
    /// 数据权限控制
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class DataPermission : IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 归属类型  1：个人  2：岗位
        /// </summary>
        public int RefType { get; set; }

        /// <summary>
        /// 归属ID
        /// </summary>
        public long RefID { get; set; }
        
        /// <summary>
        /// 是否开启数据权限控制
        /// </summary>
        public bool IsDataControl { get; set; }
        
        /// <summary>
        /// 开启控制的系统功能点
        /// </summary>
        public List<int> DataControlList { get; set; }

        /// <summary>
        /// 是否控制数据查看
        /// </summary>
        public bool IsControlQuery { get; set; }

        /// <summary>
        /// 是否控制数据导出
        /// </summary>
        public bool IsControlExport { get; set; }

        /// <summary>
        /// 多少月内不受控制
        /// </summary>
        public int? DataControlByMonth { get; set; }

        /// <summary>
        /// 是否开启隐私字段控制
        /// </summary>
        public bool IsSensitiveFieldControl { get; set; }

        /// <summary>
        /// 需要隐私的字段
        /// </summary>
        public List<int> SensitiveFieldList { get; set; }

        /// <summary>
        /// 是否列表查看脱敏
        /// </summary>
        public bool IsSensitiveFieldQuery { get; set; }

        /// <summary>
        /// 是否数据导出脱敏
        /// </summary>
        public bool IsSensitiveFieldExport { get; set; }

        #region 通用字段
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }
        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        ///创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime Createtime { get; set; }
        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }
        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateTime { get; set; }
        /// <summary>
        /// 数据状态
        /// </summary>
        public Enum.Status Status { get; set; }
        /// <summary>
        /// 删除状态
        /// </summary>
        public bool IsDelete { get; set; }
        #endregion
        public DataPermission()
        {
            Status = Enum.Status.Normal;
            IsDelete = false;
                 
        }
    }
}
