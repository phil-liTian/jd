using Mc.Custom.Code;
using MongoDB.Bson.Serialization.Attributes;
using System;
using Mc.Mall.Enum;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.QRNavigator
{
    /// <summary>
    /// 二维码导航
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class QRNavigatorInfo : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        public long MallID { get; set; }

        /// <summary>
        /// 楼层名称
        /// </summary>
        public string FloorName { get; set; }

        /// <summary>
        /// 铺位号
        /// </summary>
        public string DoorNo { get; set; }
        
        /// <summary>
        /// 楼层ID
        /// </summary>
        public int? FloorID { get; set; }
        /// <summary>
        /// 商户1/车位2类型
        /// </summary>
        public int? BizType { get; set; }
        /// <summary>
        /// 商户/车位ID
        /// </summary>
        public string BizID { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; } = Status.Normal;

        /// <summary>
        /// 是否删除
        /// </summary>
        public bool IsDel { get; set; } = false;

        /// <summary>
        ///记录创建时间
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

    public class FloorInfo
    {
        public int ID { get; set; }
        public string Name { get; set; }
    }
}
