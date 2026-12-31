using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 登记证书类型
    /// </summary>
    public enum BusinessCertType
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 统一社会信用代码
        /// </summary>
        [Description("统一社会信用代码")]
        CERTIFICATE_TYPE_2389 = 1,
        /// <summary>
        /// 社会团体法人登记证书
        /// </summary>
        [Description("社会团体法人登记证书")]
        CERTIFICATE_TYPE_2394 = 2,

        /// <summary>
        /// 民办非企业单位登记证书
        /// </summary>
        [Description("民办非企业单位登记证书")]
        CERTIFICATE_TYPE_2395 = 3,
        /// <summary>
        /// 基金会法人登记证书
        /// </summary>
        [Description("基金会法人登记证书")]
        CERTIFICATE_TYPE_2396 = 4,
        /// <summary>
        /// 宗教活动场所登记证
        /// </summary>
        [Description("宗教活动场所登记证")]
        CERTIFICATE_TYPE_2399 = 5,

        /// <summary>
        /// 政府部门下发的其他有效证明文件
        /// </summary>
        [Description("政府部门下发的其他有效证明文件")]
        CERTIFICATE_TYPE_2400 = 6,
        /// <summary>
        /// 执业许可证/执业证
        /// </summary>
        [Description("执业许可证/执业证")]
        CERTIFICATE_TYPE_2520 = 7,
        /// <summary>
        /// 基层群众性自治组织特别法人统一社会信用代码证
        /// </summary>
        [Description("基层群众性自治组织特别法人统一社会信用代码证")]
        CERTIFICATE_TYPE_2521 = 8,

        /// <summary>
        /// 农村集体经济组织登记证
        /// </summary>
        [Description("农村集体经济组织登记证")]
        CERTIFICATE_TYPE_2522 = 9,

        /// <summary>
        /// 事业单位法人证书
        /// </summary>
        [Description("事业单位法人证书")]
        CERTIFICATE_TYPE_2388 = 10,

    }
}
