using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 商户积分类型
    /// </summary>
    public enum ShopBonusType : int
    {
        /// <summary>
        /// I-自动积分
        /// </summary>
        [Description("I-自动积分")]
        AutoBonus = 1,
        /// <summary>
        /// II-人工审核积分
        /// </summary>
        [Description("II-人工审核积分")]
        ArtificialAuditBonus = 2,
        /// <summary>
        /// III-指派商场积分
        /// </summary>
        [Description("III-指派商场积分")]
        AssignMallBonus = 3,
        /// <summary>
        /// IV-需服务台积分
        /// </summary>
        [Description("IV-需服务台积分")]
        ReceptionBonus = 4,
        /// <summary>
        /// V-需扫码积分
        /// </summary>
        [Description("V-需扫码积分")]
        ScanCodeBonus = 5,
        /// <summary>
        /// VI-不可积分
        /// </summary>
        [Description("VI-不可积分")]
        NotBonus = 6,
        /// <summary>
        /// VII-其他渠道积分
        /// </summary>
        [Description("VII-其他渠道积分")]
        OtherChannelBonus = 7,
    }
}
