using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    ///自提明细自提状态
    /// </summary>
    public enum PickUpStatusEnum
    {
         
        /// <summary>
        /// 未提货
        /// </summary>
        UnUse=1,
        /// <summary>
        /// 超时自动完成
        /// </summary>
        ExpireComplete = 2,
        /// <summary>
        /// 超时自动退款
        /// </summary>
        ExpireRefound = 3,
        
        /// <summary>
        /// 已提货
        /// </summary>
        Used = 4,
        /// <summary>
        /// 正在自动完成中
        /// </summary>
        ExpireCompleting =5,
        /// <summary>
        /// 正在退款中
        /// </summary>
        ExpireRefounding = 6,

        /// <summary>
        /// 不可用 
        /// </summary>
        NoUse=7,

        /// <summary>
        /// 部分提货
        /// </summary>
        PartUsed=8,
        /// <summary>
        /// 超时部分自动退款
        /// </summary>
        ExpirePartRefound = 9,

        /// <summary>
        /// 超时部分自动完成
        /// </summary>
        ExpirePartComplete = 10,

    }
}
