using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.Logs
{
    public enum QRBonusErrorType
    {
        /// <summary>
        /// 签名错误
        /// </summary>
        SignError = 0,
        /// <summary>
        /// 找不到商户信息
        /// </summary>
        ShopNotFound=1,
        /// <summary>
        /// 商户外部ID不存在
        /// </summary>
        DevShopIdNotFound=2,
        /// <summary>
        /// 已过期
        /// </summary>
        Expired = 3,
        /// <summary>
        /// 参数错误
        /// </summary>
        ParamsError = 4,
        /// <summary>
        /// 配置错误
        /// </summary>
        ConfigError = 5,
        /// <summary>
        /// 配置不存在
        /// </summary>
        ConfigNotFound = 6,
        /// <summary>
        /// 未配置对应的开放平台应用
        /// </summary>
        ConfigAppNotFound = 6,
    }
}
