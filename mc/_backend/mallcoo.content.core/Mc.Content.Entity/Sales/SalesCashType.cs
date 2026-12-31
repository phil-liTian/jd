using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.Entity.Sales
{
    /// <summary>
    /// 销售-收银类型
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class SalesCashType : IAutoIncr<long>
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 是否是默认
        /// </summary>
        public bool IsDefault { get; set; }

        /// <summary>
        /// 是否必填
        /// </summary>
        public bool IsRequire { get; set; }


        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }


        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 创建人ID（上传者）
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人（上传者）
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///  修改人ID 
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }


        public SalesCashType()
        {
            CreateTime = UpdateTime = DateTime.Now;
            Status = Status.Normal;
            IsRequire = true;
        }

    }

}
