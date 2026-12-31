using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 订单自提明细
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OrderDetailPickUp : Repository.IEntity.IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }

        public long MallID { get; set; }

        public long ShopID { get; set; }

        public long OrderID { get; set; }

        public long OrderDetailID { get; set; }

        public long ProductID { get; set; }

        public string PropertyValueIds { get; set; }

        public long StorePickUpConfigID { get; set; }

        /// <summary>
        /// 自提开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime PickUpStartDate { get; set; }
        /// <summary>
        /// 自提过期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? PickUpExpire { get; set; }
        /// <summary>
        /// 自提时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? PickUpEndDate { get; set; }

        /// <summary>
        /// 自提完成时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? PickUpCompleteDate { get; set; }

        /// <summary>
        /// 天数或者小时 
        /// </summary>
        public int Time { get; set; }

        /// <summary>
        /// 逾期时间类型 (小时或天)
        /// </summary>
        public PickUpTimeType TimeType { get; set; }

        /// <summary>
        /// 逾期处理类型 (自动退款或完成交易)
        /// </summary>
        public PickUpOverDueType OverDueType { get; set; }
        /// <summary>
        /// 提货券表ID
        /// </summary>
        public long DeliveryCouponID { get; set; }
        /// <summary>
        /// 原自提数量
        /// </summary>
        public int Quantity { get; set; }
        /// <summary>
        /// 已自提数量
        /// </summary>
        public int PickUpQuantity { get; set; }

        /// <summary>
        /// 自提状态
        /// </summary>
        public PickUpStatusEnum PickUpStatus { get; set; }

        public List<PickUpRecord> PickUpRecords { get; set; }

        /// <summary>
        /// 预约提货时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? PrePickUpDate { get; set; }

        /// <summary>
        /// 预约提货时段，起始值
        /// </summary>
        public TimeSpan? PrePickUpStart { get; set; }

        /// <summary>
        /// 预约提货时段,结束值
        /// </summary>
        public TimeSpan? PrePickUpEnd { get; set; }

        /// <summary>
        /// 省份Id
        /// </summary>
        public long ProvinceID { get; set; }


        /// <summary>
        /// 省份
        /// </summary>
        public string ProvinceName { get; set; }

        /// <summary>
        /// 城市Id
        /// </summary>
        public long CityID { get; set; }

        /// <summary>
        /// 城市
        /// </summary>
        public string CityName { get; set; }

        /// <summary>
        /// 区/县 id
        /// </summary>
        public long DistrictID { get; set; }

        /// <summary>
        /// 区/县
        /// </summary>
        public string DistrictName { get; set; }

        /// <summary>
        /// 乡/镇 id
        /// </summary>
        public long TownID { get; set; }

        /// <summary>
        /// 乡/镇
        /// </summary>
        public string TownName { get; set; }

        /// <summary>
        /// 详细地址
        /// </summary>
        public string Address { get; set; }


        #region others
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        public long UpdatorID { get; set; }

        public string Updator { get; set; }

        #endregion

        public OrderDetailPickUp() {
            PickUpRecords = new List<PickUpRecord>();
        }

    }

    public class PickUpRecord {
        /// <summary>
        /// 核销数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 自提地点
        /// </summary>
        public string PickUpAddress { get; set; }
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }
    }
}
