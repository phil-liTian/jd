using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mc.Custom.MP.Models.Lease
{
    /// <summary>
    /// 
    /// </summary>
    public class PayLeaseItemInfoModel
    {
        public ServiceCharge ServiceCharge { get; set; }
        public decimal OverMoney { get; set; }
        public decimal UseMoney { get; set; }
        public decimal AvailableMoney { get; set; }
        public double AvailableBonus { get; set; }
        public bool IsOpenBonusExchange { get; set; }
        public int BonusExchange { get; set; }
        public int Status { get; set; }
        /// <summary>
        /// 使用时间
        /// </summary>
        public decimal UseTime { get; set; }
        /// <summary>
        /// 超时时间
        /// </summary>
        public decimal OverTime { get; set; }
        public double TotleBonus { get; set; }
        public DateTime UseStartTime { get; set; }

        public DateTime UseEndTime { get; set; }
        public long LID { get; set; }
        public double Amount { get; set; }
        public int Num { get; set; }

        public decimal TotalMoney { get; set; }

    }



    //public enum ServiceChargeEnum
    //{
    //    [Description("按次")]
    //    Count = 0,
    //    [Description("按时长")]
    //    Time = 1

    //}

    /// <summary>
    /// 服务费
    /// </summary>
    public class ServiceCharge
    {
        /// <summary>
        /// 0 按次 元 
        /// 1 按时长 元/半小时
        /// </summary>
        public int ServiceType { get; set; }
        public decimal Money { get; set; }
        /// <summary>
        /// 不同卡级服务费
        /// </summary>
        public List<CardLevelMoney> CardLevelMoneyList { get; set; }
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
        public int CardLevel { get; set; }

        public long CardID { get; set; }
        public double Money { get; set; }


    }
}
