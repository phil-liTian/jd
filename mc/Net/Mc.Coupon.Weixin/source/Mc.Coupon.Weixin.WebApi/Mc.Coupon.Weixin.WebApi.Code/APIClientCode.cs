using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.WebApi.Code
{
    /// <summary>
    /// 接口客户端代码
    /// </summary>
    [Description("接口客户端代码")]
    public enum APIClientCode : int
    {
        #region 基础Code

        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 未知
        /// </summary>
        [Description("未知")]
        Unknown = -1,

        /// <summary>
        /// 成功
        /// </summary>
        [Description("成功")]
        Success = 1,

        /// <summary>
        /// 失败
        /// </summary>
        [Description("失败")]
        Failure = 2,

        /// <summary>
        /// 参数错误
        /// </summary>
        [Description("参数错误")]
        ParamError = 3,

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
        /// 证书解析失败
        /// </summary>
        [Description("证书解析失败")]
        CertError = 8,
        /// <summary>
        /// 查询用户中心失败
        /// </summary>
        [Description("用户身份验证失败")]
        ClientUserError = 9,
        #endregion
        /// <summary>
        /// 获取微信券信息失败
        /// </summary>
        [Description("获取微信券信息失败")]
        CouponNull = 10,
        /// <summary>
        /// 获取微信券批次信息失败
        /// </summary>
        [Description("获取微信券批次信息失败")]
        StockNull = 11,

        /// <summary>
        /// 库存不够
        /// </summary>
        [Description("库存不够")]
        StockNotEnough = 625,
        /// <summary>
        /// 已达到当日领取上限
        /// </summary>
        [Description("已达到当日领取上限")]
        EDGetInventoryShortage = 636,
        /// <summary>
        /// 已达到该用户领取上限
        /// </summary>
        [Description("已达到该用户领取上限")]
        UserGetInventoryShortage = 637,
        /// <summary>
        /// 更新券当日领取库存失败
        /// </summary>
        [Description("更新券当日领取库存失败")]
        UpdateEDGetFailure = 670,
        /// <summary>
        /// 更新券每人领取库存失败
        /// </summary>
        [Description("更新券每人领取库存失败")]
        UpdateEPGetFailure = 671,
        /// <summary>
        /// 更新券每人每日领取库存失败
        /// </summary>
        [Description("更新券每人每日领取库存失败")]
        UpdateEPEDGetFailure = 675,
        /// <summary>
        /// 已达到该用户在当日的领取上限
        /// </summary>
        [Description("已达到该用户在当日的领取上限")]
        UserEDGetInventoryShortage = 676,

        /// <summary>
        /// 微信发券失败 | 7011
        /// </summary>
        [Description("微信发券失败")]
        PlatformSendFail = 7011,
    }
}
