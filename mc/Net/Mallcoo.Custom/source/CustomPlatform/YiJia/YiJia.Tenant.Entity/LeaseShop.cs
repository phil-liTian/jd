using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YiJia.Tenant.Enum;

namespace YiJia.Tenant.Entity
{
    [Serializable]
    [BsonIgnoreExtraElements]
    public class LeaseShop : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 店铺名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 楼层
        /// </summary>
        public string FloorName { get; set; }

        /// <summary>
        /// 铺位号
        /// </summary>
        public string DoorNo { get; set; }

        /// <summary>
        /// 单元号
        /// </summary>
        public string HouseNo { get; set; }

        /// <summary>
        /// 一级业态
        /// </summary>
        public string FirstCategory { get; set; }
        /// <summary>
        /// 二级业态
        /// </summary>
        public string SecondCategory { get; set; }
        /// <summary>
        /// 三级业态
        /// </summary>
        public string ThirdCategory { get; set; }

        /// <summary>
        /// 启用日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? EfftiveDate { get; set; }

        /// <summary>
        /// 到期日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ExpiredDate { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public ShopStatus Status { get; set; } = ShopStatus.Normal;

        /// <summary>
        /// 最后一次同步时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SyncTime { get; set; }

        /// <summary>
        /// 同步人ID
        /// </summary>
        public long SyncID { get; set; }

        /// <summary>
        /// 同步人
        /// </summary>
        public string Syncor { get; set; }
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
