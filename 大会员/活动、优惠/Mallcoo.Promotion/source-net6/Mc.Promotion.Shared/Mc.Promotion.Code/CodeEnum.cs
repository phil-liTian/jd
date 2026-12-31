using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Code
{
    public enum CodeEnum
    {
        /// <summary>
        /// 未知异常
        /// </summary>
        [Description("未知异常")]
        Error = -1,
        /// <summary>
        /// 失败
        /// </summary>
        [Description("失败")]
        Fail = 0,
        /// <summary>
        /// 成功
        /// </summary>
        [Description("成功")]
        Success = 1,
        /// <summary>
        /// 参数异常
        /// </summary>
        [Description("参数异常")]
        ParamsError = 2,
        /// <summary>
        /// 重复提交数据
        /// </summary>
        [Description("重复提交数据")]
        RepeatSubmit = 3,
        /// <summary>
        /// 请填写完整信息
        /// </summary>
        [Description("请填写完整信息")]
        MessageIsNotFull = 4,
        /// <summary>
        /// 配置错误
        /// </summary>
        [Description("配置错误")]
        ConfigIsError = 5,
        /// <summary>
        /// 暂无数据
        /// </summary>
        [Description("暂无数据")]
        DataIsNull = 6,
        /// <summary>
        /// 接口超时
        /// </summary>
        [Description("接口超时")]
        TimeOut = 7,

        #region 优惠活动异常（501 - 600）

        /// <summary>
        /// 优惠或活动不存在
        /// </summary>
        [Description("优惠或活动不存在")]
        PromtionAndActivityNotExist = 501,

        /// <summary>
        /// 该活动入场券已被核销
        /// </summary>
        [Description("该活动入场券已被核销")]
        ActivityConsumed = 502,
        /// <summary>
        /// 核销失败
        /// </summary>
        [Description("核销失败")]
        ActivityConsumeFail = 503,
        /// <summary>
        /// 无效入场券！用户未报名本活动！
        /// </summary>
        [Description("无效入场券！用户未报名本活动！")]
        ActivityNotsign = 504,

        /// <summary>
        /// 您已经报名过此活动
        /// </summary>
        [Description("您已经报名过此活动")]
        ActivityIsSign = 505,

        /// <summary>
        /// 当前不在活动的报名时间段内
        /// </summary>
        [Description("当前不在活动的报名时间段内")]
        ActivityNotSignTime = 506,

        /// <summary>
        /// 会员卡等级不符合该活动的报名要求
        /// </summary>
        [Description("对不起，您的会员卡等级不符合报名条件")]
        ActivityCardLevel = 507,

        /// <summary>
        /// 该活动的报名人数已经超过限制
        /// </summary>
        [Description("对不起，报名人数已达到上限")]
        ActivitySignOut = 508,

        #endregion
    }
}
