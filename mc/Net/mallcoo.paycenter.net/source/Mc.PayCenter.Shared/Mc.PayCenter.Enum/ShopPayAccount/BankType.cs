using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum.ShopPayAccount
{
    public enum BankType
    {
        /// <summary>
        /// 空
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 工商银行
        /// </summary>
        [Description("工商银行")]
        ICBC = 1,
        /// <summary>
        /// 交通银行
        /// </summary>
        [Description("交通银行")]
        BCM = 2,
        /// <summary>
        /// 招商银行
        /// </summary>
        [Description("招商银行")]
        CMB = 3,
        /// <summary>
        /// 民生银行
        /// </summary>
        [Description("民生银行")]
        CMBC = 4,
        /// <summary>
        /// 中信银行
        /// </summary>
        [Description("中信银行")]
        ChinaCITICBank = 5,
        /// <summary>
        /// 浦发银行
        /// </summary>
        [Description("浦发银行")]
        PDB = 6,
        /// <summary>
        /// 兴业银行
        /// </summary>
        [Description("兴业银行")]
        XingYeBank = 7,
        /// <summary>
        /// 光大银行
        /// </summary>
        [Description("光大银行")]
        GuangDaBank = 8,
        /// <summary>
        /// 广发银行
        /// </summary>
        [Description("广发银行")]
        GuangFaBank = 9,
        /// <summary>
        /// 平安银行
        /// </summary>
        [Description("平安银行")]
        PingAnBank = 10,
        /// <summary>
        /// 北京银行
        /// </summary>
        [Description("北京银行")]
        BeiJingBank = 11,
        /// <summary>
        /// 华夏银行
        /// </summary>
        [Description("华夏银行")]
        HuaXiaBank = 12,
        /// <summary>
        /// 农业银行
        /// </summary>
        [Description("农业银行")]
        NongYeBank = 13,
        /// <summary>
        /// 建设银行
        /// </summary>
        [Description("建设银行")]
        JianSheBank = 14,
        /// <summary>
        /// 邮政储蓄银行
        /// </summary>
        [Description("邮政储蓄银行")]
        PSBC = 15,
        /// <summary>
        /// 中国银行
        /// </summary>
        [Description("中国银行")]
        BOC = 16,
        /// <summary>
        /// 宁波银行
        /// </summary>
        [Description("宁波银行")]
        NingBoBank = 17,
        /// <summary>
        /// 其他银行
        /// </summary>
        [Description("其他银行")]
        OtherBank = 18,


    }
}
