using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.API.ClientCode
{
    /// <summary>
    /// 接口客户端代码
    /// </summary>
    [Description("接口客户端代码")]
    public enum ClientCode_OpenAPI : int
    {
        #region 公用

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
        ParameterError = 2,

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
        /// 数据异常，请联系开发人员
        /// </summary>
        [Description("数据异常，请联系开发人员")]
        DataError = 7,

        /// <summary>
        /// 数据太多，超出限制数量
        /// </summary>
        [Description("数据太多，超出限制数量")]
        DataOverflow = 8,

        #endregion

        /// <summary>
        /// 券未领取，无法核销
        /// </summary>
        [Description("券未领取，无法核销")]
        NotReceive = 615,

        /// <summary>
        /// 券已经被核销过，无法再次核销
        /// </summary>
        [Description("券已经被核销过，无法再次核销")]
        Used = 616,

        /// <summary>
        /// 已过期
        /// </summary>
        [Description("已过期")]
        Expire = 617,

        /// <summary>
        /// 不在使用时间范围内
        /// </summary>
        [Description("不在使用时间范围内")]
        TimeIsYetToCome = 626,

        /// <summary>
        /// 已经领取过
        /// </summary>
        [Description("已经领取过")]
        CouponReceive = 638,

        /// <summary>
        /// 核销商户错误
        /// </summary>
        [Description("核销商户错误")]
        VerificationShopError = 641,

        /// <summary>
        /// 没有发券的权限
        /// </summary>
        [Description("没有发券的权限")]
        NotSendCouponPower = 648,

        /// <summary>
        /// 追踪ID不能为空
        /// </summary>
        [Description("追踪ID不能为空")]
        TraceIDNotEmpty = 654,

        /// <summary>
        /// 商户编号错误
        /// </summary>
        [Description("商户编号错误")]
        ShopCodeError = 661,

        /// <summary>
        /// 核销商户不能为空，此券为商户券如果需要核销则必须传入商户ID
        /// </summary>
        [Description("核销商户不能为空，此券为商户券如果需要核销则必须传入商户ID")]
        VerificationShopNotEmpty = 662,

        /// <summary>
        /// 券码错误
        /// </summary>
        [Description("券码错误")]
        VCodeError = 664,

        /// <summary>
        /// 券状态异常无法核销
        /// </summary>
        [Description("券状态异常无法核销")]
        NotVerification = 665,

        /// <summary>
        /// 不支持的业务核销渠道 | 678
        /// </summary>
        [Description("不支持的业务核销渠道")]
        UseChangeChannelError = 678,
    }
}
