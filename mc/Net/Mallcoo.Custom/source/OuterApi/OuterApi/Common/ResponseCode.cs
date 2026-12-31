using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace OuterApi.Common
{
    public enum ResponseCode
    {
        [Description("失败")]
        Fail = 0,
        [Description("成功")]
        Success = 1,
        [Description("签名错误")]
        SignError = -1,
        [Description("参数错误")]
        ParamError = 2,
        [Description("配置错误")]
        ConfigError = 3, 
        [Description("不支持此功能")]
        NotSupport = 4,
        [Description("未开通此功能")]
        NotEnabled = 5,
        [Description("不支持此交易方式")]
        BizNotSupper =6,
    }
}