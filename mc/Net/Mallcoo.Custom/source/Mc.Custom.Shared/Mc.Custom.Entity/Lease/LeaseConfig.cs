using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Lease
{
    /// <summary>
    /// 物品租借全局配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class LeaseConfig : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 仅预约
        /// </summary>
        public bool IsOnlyReservation { get; set; }

        /// <summary>
        /// 单人租借物品总数 (不限为9999)
        /// </summary>
        public int LeaseCountLimit { get; set; }

        /// <summary>
        /// 提货期限(小时)
        /// </summary>
        public double DeliveryDeadline { get; set; }

        /// <summary>
        /// 租借物品库存提醒
        /// </summary>
        public bool IsInventoryReminder { get; set; }

        /// <summary>
        /// 低库存数
        /// </summary>
        public int InventoryLowNum { get; set; }

        /// <summary>
        /// 提醒联系人
        /// </summary>
        public string ReminderMobiles { get; set; }

        /// <summary>
        /// 提醒时段
        /// </summary>
        public int ReminderBegin { get; set; }
        /// <summary>
        /// 提醒时段
        /// </summary>
        public int ReminderEnd { get; set; }

        /// <summary>
        /// 领取地点
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 租借须知
        /// </summary>
        public string Info { get; set; }

        /// <summary>
        /// 逾期提示信息
        /// </summary>
        public string OverdueInfo { get; set; }

        /// <summary>
        /// 预约成功提醒文案
        /// </summary>
        public string SuccessfullyBooked {  get; set; }

        /// <summary>
        ///创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? CreateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateTime { get; set; }
        /// <summary>
        ///创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        #region
        //2.0 新增
        /// <summary>
        /// 是否开启必读
        /// </summary>
        public bool IsOpenProtocol { get; set; }
        /// <summary>
        /// 物品租借协议
        /// </summary>
        public string LeaseProtocol { get; set; }
        /// <summary>
        /// 租借物品领取地点
        /// </summary>
        public List<StockAddress> AddressList { get; set; }

        /// <summary>
        /// 积分兑换现金比例 1元=100积分默认
        /// </summary>
        public int BonusExchange { get; set; }
        /// <summary>
        /// 归还和领取是否同一点  
        /// </summary>
        public bool IsSameAddress { get; set; }
        #endregion



    }
    //租借物品领取地点
    [BsonIgnoreExtraElements]
    public class StockAddress
    {
        public string AddressId { get; set; } = Guid.NewGuid().ToString("N");
        public string Address { get; set; }
        public int Count { get; set; }
        public int IsDefault { get; set; }
    }
}
