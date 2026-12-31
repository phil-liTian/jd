using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mc.Custom.Enum
{
    public enum BusinessLogType
    {
        /// <summary>
        /// 绿地组织同步
        /// </summary>
        [Description("绿地组织同步")]
        LDOrgSync = 0,

        /// <summary>
        /// 新天地商户同步
        /// </summary>
        [Description("新天地商户同步")]
        XTDShopSync = 1,

        /// <summary>
        /// 定制Mp后台
        /// </summary>
        [Description("定制Mp后台")]
        CustomMP = 2,

        /// <summary>
        /// OuterAPI异常
        /// </summary>
        [Description("OuterAPI异常")]
        OuterAPI = 3,
        /// <summary>
        /// 业务日志
        /// </summary>
        [Description("业务日志")]
        BusinessLog = 4,
        /// <summary>
        /// 朝阳大悦城日志
        /// </summary>
        [Description("朝阳大悦城日志")]
        CYDYC = 5,
        /// <summary>
        /// 兴业太古汇车场报表日志
        /// </summary>
        [Description("兴业太古汇车场报表日志")]
        XYTGHParkingReport = 6,
        /// <summary>
        /// 科拓车场出入场数据同步异常
        /// </summary>
        [Description("科拓车场出入场数据同步异常")]
        KeytopGetCarInoutInfoException = 7,

        /// <summary>
        /// 物品租借异常信息
        /// </summary>
        [Description("物品租借异常信息")]
        LeaseException = 8,
    }
}
