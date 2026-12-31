using Mc.Custom.Enum.Parking;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Parking
{
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ParkingArea : IAutoIncr<long>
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
        /// 区域编号 - 双方约定唯一，可使用(车场编号-车场区域编号)形式拼接
        /// </summary>
        public string ParkAreaCode { get; set; }
        /// <summary>
        /// 第三方车场编号
        /// </summary>
        public string TrdParkId { get; set; }
        /// <summary>
        /// 第三方车场区域编号
        /// </summary>
        public string TrdAreaId { get; set; }

        /// <summary>
        /// 区域名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 会员卡类型
        /// </summary>
        public List<long> MallCardTypes { get; set; }

        /// <summary>
        /// 付费会员
        /// </summary>
        public bool IsGranted { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 是否第三方车位管理
        /// </summary>
        public bool IsTrdInventory { get; set; }

        /// <summary>
        /// 第三方车位管理系统
        /// </summary>
        public TrdParkingType TrdParkingType { get; set; }

        /// <summary>
        /// 空车位数
        /// </summary>
        public int Inventory { get; set; }

        /// <summary>
        /// 总投放车位数
        /// </summary>
        public int InventoryCount { get; set; }
        /// <summary>
        /// 总预约数量-预约成功/取消时更新
        /// </summary>
        public int ReservationCount { get; set; }

        /// <summary>
        /// 预约金额，正整数
        /// </summary>
        public int Amount { get; set; }

        /// <summary>
        /// 单人重复预约数 (不限为9999)
        /// </summary>
        public int ReservationLimit { get; set; } = 1;

        /// <summary>
        /// 预约时间设置
        /// </summary>
        public List<ReservationTimeConfigModel> ReservationTimeConfig { get; set; }

        /// <summary>
        /// 延长预约设置
        /// </summary>
        public ReservationTimeConfigModel RenewConfig { get; set; }

        /// <summary>
        /// 关闭取消订单入口-分钟
        /// </summary>
        public int ReservationTimeLimitNear { get; set; }

        /// <summary>
        /// 排序权重
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 区域图片
        /// </summary>
        public string Image { get; set; }

        /// <summary>
        /// 预约规则地址
        /// </summary>
        public string RuleLink { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }


        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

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
        public List<object> Logs { get; set; }
    }

    public class ReservationTimeConfigModel
    {
        /// <summary>
        /// 时长-分钟
        /// </summary>
        public int Minute { get; set; }
        /// <summary>
        /// 金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 积分
        /// </summary>
        public double Bonus { get; set; }
    }
}
