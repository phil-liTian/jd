using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 充值账号类型
    /// </summary>
    public enum RechargeAccountType
    {
        /// <summary>
        /// 手机号
        /// </summary>
        Mobile=1,

        /// <summary>
        /// 微信号
        /// </summary>
        WeChat=2,

        /// <summary>
        /// QQ号
        /// </summary>
        QQ=3,

        /// <summary>
        /// 酷狗ID
        /// </summary>
        KuGouID = 4,

        /// <summary>
        /// 新浪微博用户昵称
        /// </summary>
        SinaUserName = 5,

    }
}
