using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
   /// <summary>
   /// 京东售后单服务单环节
   /// </summary>
    public enum AfsServiceStep
    {
        /// <summary>
        /// 申请阶段
        /// </summary>
        [Description("申请阶段")]
        Request =10,

        /// <summary>
        /// 审核不通过
        /// </summary>
        [Description("审核不通过")]
        Reject =20,

        /// <summary>
        /// 客服审核
        /// </summary>
        [Description("客服审核")]
        KFApprove =21,

        /// <summary>
        /// 商家审核
        /// </summary>
        [Description("商家审核")]
        StoreApprove =22,


        /// <summary>
        /// 京东收货
        /// </summary>
        [Description("京东收货")]
        JDReceive =31,

        /// <summary>
        /// 商家收货
        /// </summary>
        [Description("商家收货")]
        StoreReceive =32,

        /// <summary>
        /// 京东处理
        /// </summary>
        [Description("京东处理")]
        JDDispose =33,

        /// <summary>
        /// 商家处理
        /// </summary>
        [Description("商家处理")]
        StoreDispose =34,

        /// <summary>
        /// 用户确认
        /// </summary>
        [Description("用户确认")]
        UserConfirm =40,

        /// <summary>
        /// 完成
        /// </summary>
        [Description("完成")]
        Completed = 50,

        /// <summary>
        /// 取消
        /// </summary>
        [Description("取消")]
        Canceled =60
    }
}
