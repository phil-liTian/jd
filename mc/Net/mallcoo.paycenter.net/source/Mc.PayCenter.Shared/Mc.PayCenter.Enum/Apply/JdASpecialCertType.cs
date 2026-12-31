using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 特殊证书类型
    /// </summary>
    public enum JdASpecialCertType
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,
        /// <summary>
        /// 事业单位法人证书
        /// </summary>
        [Description("事业单位法人证书")]
        CERTIFICATE_TYPE_2388 = 1,
        /// <summary>
        /// 统一社会信用代码证书
        /// </summary>
        [Description("统一社会信用代码证书")]
        CERTIFICATE_TYPE_2389 = 2,
        /// <summary>
        /// 有偿服务许可证（军队医院适用）
        /// </summary>
        [Description("有偿服务许可证（军队医院适用）")]
        CERTIFICATE_TYPE_2390 = 3,
        /// <summary>
        /// 医疗机构执业许可证（军队医院适用）
        /// </summary>
        [Description("医疗机构执业许可证（军队医院适用）")]
        CERTIFICATE_TYPE_2391 = 4,

        /// <summary>
        /// 企业营业执照（挂靠企业的党组织适用）
        /// </summary>
        [Description("企业营业执照（挂靠企业的党组织适用）")]
        CERTIFICATE_TYPE_2392 = 5,
        /// <summary>
        /// 组织机构代码证（政府机关适用）
        /// </summary>
        [Description("组织机构代码证（政府机关适用）")]
        CERTIFICATE_TYPE_2393 = 6,
        /// <summary>
        /// 社会团体法人登记证书
        /// </summary>
        [Description("社会团体法人登记证书")]
        CERTIFICATE_TYPE_2394 = 7,
        /// <summary>
        /// 民办非企业单位登记证书
        /// </summary>
        [Description("民办非企业单位登记证书")]
        CERTIFICATE_TYPE_2395 = 8,
        /// <summary>
        /// 基金会法人登记证书
        /// </summary>
        [Description("基金会法人登记证书")]
        CERTIFICATE_TYPE_2396 = 9,
        /// <summary>
        /// 慈善组织公开募捐资格证书
        /// </summary>
        [Description("慈善组织公开募捐资格证书")]
        CERTIFICATE_TYPE_2397 = 10,
        /// <summary>
        /// 农民专业合作社法人营业执照
        /// </summary>
        [Description("农民专业合作社法人营业执照")]
        CERTIFICATE_TYPE_2398 = 11,
        /// <summary>
        /// 宗教活动场所登记证
        /// </summary>
        [Description("宗教活动场所登记证")]
        CERTIFICATE_TYPE_2399 = 12,
        /// <summary>
        /// 其他证书/批文/证明
        /// </summary>
        [Description("其他证书/批文/证明")]
        CERTIFICATE_TYPE_2400 = 13,
    }
}
