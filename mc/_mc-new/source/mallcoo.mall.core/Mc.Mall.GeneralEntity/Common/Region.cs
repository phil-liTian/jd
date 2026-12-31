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
    /// 城市
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Region : IEntity<int>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public int ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 父ID
        /// </summary>
        public int ParentID { get; set; }

        /// <summary>
        /// 级|省=1，市=2，区=3
        /// </summary>
        public int Depth { get; set; }
        /// <summary>
        /// 状态 1：正常;0:冻结;-1:删除;
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 邮编
        /// </summary>
        public string ZipCode { get; set; }

        public Region()
        {
        }
    }
}
