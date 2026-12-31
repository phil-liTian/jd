using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public enum CodeEnum
    {
        /// <summary>
        /// 没有权限
        /// </summary>        
        PermissionDenied = -199,

        /// <summary>
        /// 异常
        /// </summary>
        Error = -1,

        /// <summary>
        /// 成功
        /// </summary>
        Success = 1,

        /// <summary>
        /// 参数错误 | 3
        /// </summary>
        ParamError = 3,

        /// <summary>
        /// 数据异常，请联系开发人员 | 8
        /// </summary>
        DataError = 8,


        /// <summary>
        /// 没有登录(猫管家 未登录拦截code为320或321)
        /// </summary>
        NotLogin = 320,


        #region 酉无忌 5000 - 5200
        /// <summary>
        /// 订单已取消，不能修改物流地址 | 5000
        /// </summary>
        CanNotUpdateAddress_OrderClose = 5000,

        /// <summary>
        /// 订单已发货，不能修改物流地址 | 5001
        /// </summary>
        CanNotUpdateAddress_OrderSend = 5001,

        /// <summary>
        /// 未加入企微
        /// </summary>
        NoCorpCustomer=5002,

        /// <summary>
        /// 品鉴会活动重叠校验
        /// </summary>
        TastingActHadOverlay = 5003,
        #endregion

        /// <summary>
        /// 前端不需要提醒
        /// </summary>
        NoTips =9000
    }
}
