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
        OnWay = 0,

        /// <summary>
        /// 揽件：货物已由快递公司揽收并且产生了第一条跟踪信息|1
        /// </summary>
        ExpressSign = 1,

        /// <summary>
        /// 疑难：货物寄送过程出了问题|2
        /// </summary>
        Difficult = 2,

        /// <summary>
        /// 签收：收件人已签收|3
        /// </summary>
        CustomerSign = 3,

        /// <summary>
        /// 退签：即货物由于用户拒签、超区等原因退回，而且发件人已经签收|4
        /// </summary>
        CustomerRefusal = 4,

        /// <summary>
        /// 派件：即快递正在进行同城派件|5
        /// </summary>
        SendPieces = 5,

        /// <summary>
        /// 退回：货物正处于退回发件人的途中|6
        /// </summary>
        Return = 6,

        /// <summary>
        /// 转单|7
        /// </summary>
        ChangeDelivery = 7
    }
}
