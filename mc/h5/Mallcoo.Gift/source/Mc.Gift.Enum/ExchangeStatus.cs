using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Enum
{
    /// <summary>
    /// 兑换状态
    /// </summary>
    public enum ExchangeStatus
    {
        /// <summary>
        /// 已过期
        /// </summary>
        OUT = -1,
        /// <summary>
        /// 正常
        /// </summary>
        Normal = 1,
        /// <summary>
        /// 已兑换
        /// </summary>
        Exchangeed = 2,
        /// <summary>
        /// 已领取
        /// </summary>
        Recieved = 3,
    }

    /// <summary>
    /// 礼品类型
    /// </summary>
    public enum GiftType
    {
        /// <summary>
        /// 非CRM礼品
        /// </summary>
        MallCooGift = 1,
        /// <summary>
        /// CRM礼品
        /// </summary>
        CRMGift = 2,
        /// <summary>
        /// 同步礼品
        /// </summary>
        SyncGift = 3,
    }

    /// <summary>
    /// 礼品状态
    /// </summary>
    public enum GiftStatus
    {
        /// <summary>
        /// 删除|-1
        /// </summary>
        Deleted = -1,

        /// <summary>
        /// 冻结或禁用|0
        /// </summary>
        [Description("已冻结")]
        Freezed = 0,

        /// <summary>
        /// 正常或启用|1
        /// </summary>
        [Description("已启用")]
        Normal = 1,

        /// <summary>
        /// 过期|-2
        /// </summary>
        Expired = 2
    }

    /// <summary>
    /// 积分类型
    /// </summary>
    public enum BonusType
    {
        /// <summary>
        /// CRM积分
        /// </summary>
        CrmBonus = 1,
        /// <summary>
        /// 用户积分
        /// </summary>
        UserBonus = 2,
    }

    /// <summary>
    /// 货币类型
    /// </summary>

    public enum CurrencyType
    {
        /// <summary>
        /// 积分
        /// </summary>
        Bonus = 1,
    }


    /// <summary>
    /// 操作类型
    /// </summary>
    public enum OperType
    {
        /// <summary>
        /// 新增
        /// </summary>
        Add = 1,

        /// <summary>
        /// 更新
        /// </summary>
        Update = 2,

        /// <summary>
        /// 定时程序
        /// </summary>
        Procedure=3,
    }

    /// <summary>
    /// 当前礼品状态
    /// </summary>
    public enum GiftDetailStatus
    {
        /// <summary>
        /// 可兑换
        /// </summary>
        CanExchange = 1 ,     
        
        /// <summary>
        /// 暂未开始
        /// </summary>
        NotBegin = 2,
        
        /// <summary>
        /// 已售罄
        /// </summary>
        NotStock = 3,

        /// <summary>
        /// 次数不足
        /// </summary>
        TimesNotEnough = 4,

        /// <summary>
        /// 未通知
        /// </summary>
        NotNotice = 5,

        /// <summary>
        /// 已结束
        /// </summary>
        IsOver = 6,
    }
}
