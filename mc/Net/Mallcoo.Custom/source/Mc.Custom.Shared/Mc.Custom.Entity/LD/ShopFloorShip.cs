using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.LD
{
    /// <summary>
    /// 楼层映射
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ShopFloorShip : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// Crm 楼层id
        /// </summary>
        public string Crm_Floor_ID { get; set; }

        /// <summary>
        /// crm 楼层名称
        /// </summary>
        public string Crm_Floor_Name { get; set; }

        /// <summary>
        /// Mallcoo 楼层ID
        /// </summary>
        public string Mallcoo_Floor_ID { get; set; }

        /// <summary>
        /// Mallcoo 楼层名称
        /// </summary>
        public string Mallcoo_Floor_Name { get; set; }

        /// <summary>
        /// Mallcoo 街区ID
        /// </summary>
        public string Mallcoo_Block_ID { get; set; }

        /// <summary>
        /// Mallcoo 街区名称
        /// </summary>
        public string Mallcoo_Block_Name { get; set; }

        /// <summary>
        /// 新增时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }
    }
}
