using Mc.Custom.Code;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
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
    public class QRNavigatorConfig : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        public long MallID { get; set; }

        /// <summary>
        /// 找车
        /// </summary>
        public bool IsShowPark { get; set; } 
        /// <summary>
        /// 找店
        /// </summary>
        public bool IsShowShop { get; set; } 
        /// <summary>
        /// 地图导航
        /// </summary>
        public bool IsShowNav { get; set; }
        /// <summary>
        /// 停车缴费
        /// </summary>
        public bool IsShowParkPay { get; set; }
        /// <summary>
        /// 停车缴费地址
        /// </summary>
        public string ParkPayURL { get; set; }
        /// <summary>
        /// 记录缓存时间
        /// </summary>
        public string CacheDay { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Describe { get; set; }
        /// <summary>
        /// 描述标题
        /// </summary>
        public string DesTitle { get; set; }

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
}
