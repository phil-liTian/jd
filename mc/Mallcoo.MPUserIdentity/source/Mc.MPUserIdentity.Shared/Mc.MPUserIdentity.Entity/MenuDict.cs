using Mc.Mall.Enum;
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
    /// 菜单Dict表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MenuDict : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 字典描述
        /// </summary>
        public string MenuDictDesc { get; set; }

        /// <summary>
        ///TypeID
        /// </summary>
        public int TypeID { get; set; }

        /// <summary>
        ///TypeValue
        /// </summary>
        public string TypeValue { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新日期(数据同步依赖字段)
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 字典构造函数
        /// </summary>
        public MenuDict()
        {
            
            UpdateTime = DateTime.Now;
            CreateTime = DateTime.Now;
          
        }
    }
}
