using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 快递单当前的状态
    /// 0：在途，即货物处于运输过程中；
    /// 1：揽件，货物已由快递公司揽收并且产生了第一条跟踪信息；
    /// 2：疑难，货物寄送过程出了问题；
    /// 3：签收，收件人已签收；
    /// 4：退签，即货物由于用户拒签、超区等原因退回，而且发件人已经签收；
    /// 5：派件，即快递正在进行同城派件；
    /// 6：退回，货物正处于退回发件人的途中；
    /// </summary>
    public enum ExpressCurrentStatus
    {
        /// <summary>
        /// 在途：即货物处于运输过程中|0
        /// </summary>
        [Description("在途")]
        OnWay = 0,

        /// <summary>
        /// 揽件：货物已由快递公司揽收并且产生了第一条跟踪信息|1
        /// </summary>
        [Description("已揽件")]
        ExpressSign = 1,

        /// <summary>
        /// 疑难：货物寄送过程出了问题|2
        /// </summary>
        Difficult = 2,

        /// <summary>
        /// 签收：收件人已签收|3
        /// </summary>
        [Description("已签收")]
        CustomerSign = 3,

        /// <summary>
        /// 退签：即货物由于用户拒签、超区等原因退回，而且发件人已经签收|4
        /// </summary>
        [Description("退签")]
        CustomerRefusal = 4,

        /// <summary>
        /// 派件：即快递正在进行同城派件|5
        /// </summary>
        [Description("派件中")]
        SendPieces = 5,

        /// <summary>
        /// 退回：货物正处于退回发件人的途中|6
        /// </summary>
        [Description("退回")]
        Return = 6,

        /// <summary>
        /// 转单|7
        /// </summary>
        [Description("转单")]
        ChangeDelivery = 7
    }
}
