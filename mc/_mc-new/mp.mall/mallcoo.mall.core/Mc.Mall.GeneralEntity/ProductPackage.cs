using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.GeneralEntity
{
    /// <summary>
    /// 产品包
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ProductPackage : IEntity<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 产品包名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        ///产品包代码
        /// </summary>
        public string Code { get; set; }
        /// <summary>
        /// 模块组合
        /// </summary>
        public List<ProductModule> ProductModuleList { get; set; }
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
        public ProductPackage()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }

    }
}
