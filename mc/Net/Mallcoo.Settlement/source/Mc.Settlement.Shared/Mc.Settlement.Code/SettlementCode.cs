using System;
using System.ComponentModel;

namespace Mc.Settlement.Code
{
    public enum SettlementCode
    {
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
        /// 商场资金池不足
        /// </summary>
        [Description("商场资金池不足")]
        CashPoolingEmpty = 3,
        /// <summary>
        /// 商场资金池占用资金不足
        /// </summary>
        [Description(" 商场资金池占用资金不足")]
        CashPoolingOccupyMoneyEmpty = 4,
        /// <summary>
        /// 商场服务商资金池账户不存在
        /// </summary>
        [Description("商场服务商资金池账户不存在")]
        CashPoolingNotExsit =5,
        /// <summary>
        /// 商场资金池使用资金不足
        /// </summary>
        [Description("商场资金池使用资金不足")]
        CashPoolingUseMoneyEmpty = 6,
        /// <summary>
        /// 业务资金使用明细不存在
        /// </summary>
        [Description("业务资金使用明细不存在")]
        BusinessUseDetailNotExsit = 7,
        /// <summary>
        /// 销控产品资金池配置不存在
        /// </summary>
        [Description("销控产品资金池配置不存在")]
        SaleManageProductNotExsit = 8,

        /// <summary>
        /// 销控系数配置错误
        /// </summary>
        [Description("销控系数配置错误")]
        SaleManageScoreConfigFailed = 9,
        /// <summary>
        /// 资源忙碌
        /// </summary>
        [Description("资源忙碌")]
        ResourceBusy = 99,
        /// <summary>
        /// 重复提交
        /// </summary>
        [Description("重复提交")]
        RepeatSubmit =100,
        /// <summary>
        /// 远程调用超时
        /// </summary>
        [Description("远程调用超时")]
        TimeOut = 101,
    }
}
