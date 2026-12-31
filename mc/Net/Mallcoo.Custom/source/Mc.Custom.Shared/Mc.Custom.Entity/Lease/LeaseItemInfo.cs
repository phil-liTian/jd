using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.Enum.Lease;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Lease
{
    [Serializable]
    [BsonIgnoreExtraElements]
    public class LeaseItemInfo : IAutoIncr<long>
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
        /// 物品名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 库存
        /// </summary>
        public int Inventory { get; set; }

        /// <summary>
        /// 总投放库存
        /// </summary>
        public int InventoryCount { get; set; }
        /// <summary>
        /// 总预约数量-预约成功/取消时更新
        /// </summary>
        public int ReservationCount { get; set; }

        /// <summary>
        /// 是否在列表显示
        /// </summary>
        public bool IsShow { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public LeaseItemStatus Status { get; set; }

        /// <summary>
        /// 押金金额
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        /// 不同卡级押金金额
        /// </summary>
        public List<CardLevelMoney> CardLevelAmountList { get; set; } = new List<CardLevelMoney>();


        /// <summary>
        /// 单人重复租借数 (不限为9999)
        /// </summary>
        public int LeaseLimit { get; set; }

        /// <summary>
        /// 租借期限-天
        /// </summary>
        public LeaseDateLimit LeaseDateLimit { get; set; } = LeaseDateLimit.none;
        /// <summary>
        /// 租借期限-时间
        /// </summary>
        public TimeSpan LeaseTimeLimit { get; set; }
        /// <summary>
        /// 提前关闭预约入口-分钟
        /// </summary>
        public int LeaseTimeLimitNear { get; set; }

        /// <summary>
        /// 排序权重
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 图片
        /// </summary>
        public string Image { get; set; }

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

        #region 2021-01-13 增加物品租借期限
        /// <summary>
        /// 物品租借期限
        /// </summary>
        public LeaseDateLimitType DateLimitType { get; set; } = LeaseDateLimitType.FixedTimeInterval;
        /// <summary>
        /// 有效期的小时数
        /// </summary>
        [BsonIgnore]
        public double? LeaseTimeLimitEF { get; set; }
        #endregion
        #region 2.0新功能 2021.5.31
        /// <summary>
        /// 库存分配
        /// </summary>
        public List<StockAddress> StockAddressList { get; set; } = new List<StockAddress>();
        /// <summary>
        /// 积分抵扣现金是否开启
        /// </summary>
        public bool IsOpenBonusExchange { get; set; }
        public ServiceCharge ServiceCharge { get; set; }
        /// <summary>
        /// 元/半小时， 不足半小时不收费
        /// </summary>
        public decimal OverTimeMoney { get; set; }

        /// <summary>
        /// 20241210 超时费上限
        /// </summary>
        public decimal? OverTimeMoneyLimit { get; set; }

        /// <summary>
        /// 是否开启会员专享
        /// </summary>

        public bool IsOpenMemberCardConfig { get; set; }
        /// <summary>
        /// 会员专享
        /// </summary>
        public List<MemberCardConfig> MemberCardConfigList { get; set; } = new List<MemberCardConfig>();
        /// <summary>
        /// 租借物品说明
        /// </summary>
        public string ItemRemark { get; set; }

        /// <summary>
        /// 引导升级页地址
        /// </summary>
        public string UpgradeUrl { get; set; }
        #endregion

        /// <summary>
        /// 物品报失退货租借机会
        /// </summary>
        public bool IsLossReturned { get; set; }
    }
    public class MemberCardConfig
    {
        //
        // 摘要:
        //     主键
        public long ID { get; set; }
        //
        // 摘要:
        //     会员卡名称
        public string Title { get; set; }
        //
        // 摘要:
        //     会员卡等级 [0~10 数字越大等级越高]
        public CardLevel CardLevel { get; set; }
        //
        // 摘要:
        //     第三方卡关联代码
        public string Code { get; set; }
        public string Photo { get; set; }
        //
        // 摘要:
        //     设为新会员等级
        public bool IsDefault { get; set; }
    }

    public enum ServiceChargeEnum
    {
        [Description("按次")]
        Count = 0,
        [Description("按时长")]
        Time = 1

    }

    /// <summary>
    /// 服务费
    /// </summary>
    public class ServiceCharge
    {
        /// <summary>
        /// 0 按次 元 
        /// 1 按时长 元/半小时
        /// </summary>
        public ServiceChargeEnum ServiceType { get; set; }
        public decimal Money { get; set; }
        /// <summary>
        /// 不同卡级服务费
        /// </summary>
        public List<CardLevelMoney> CardLevelMoneyList { get; set; } = new List<CardLevelMoney>();
    }

    /// <summary>
    /// 不同卡级金额
    /// </summary>
    public class CardLevelMoney
    {

        //摘要:
        //     会员卡名称
        public string Title { get; set; }

        //摘要:
        //     会员卡等级[0~10 数字越大等级越高]
        public CardLevel CardLevel { get; set; }

        public long CardID { get; set; }
        public double Money { get; set; }


    }
}
