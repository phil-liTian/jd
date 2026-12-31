using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 主体类型
    /// </summary>
    public enum OrganizationType
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 小微商户，指无营业执照的商户
        /// </summary>
        [Description("小微商户")]
        SmallBusiness = 10,

        /// <summary>
        /// 个人卖家
        /// </summary>
        [Description("个人卖家")]
        PersonalSeller =15,

        /// <summary>
        /// 个体工商户，营业执照上的主体类型一般为个体户、个体工商户、个体经营
        /// </summary>
        [Description("个体工商户")]
        IndividualBusiness = 20,
        /// <summary>
        /// 企业，营业执照上的主体类型一般为有限公司、有限责任公司
        /// </summary>
        [Description("企业")]
        Enterprise = 30,

        /// <summary>
        /// 事业单位
        /// </summary>
        [Description("事业单位")]
        Institutions =35,
        /// <summary>
        /// 政府机关，包括各级、各类政府机关，如机关党委、税务、民政、人社、工商、商务、市监等。
        /// </summary>
        [Description("政府机关")]
        GovernmentOrg = 40,
        /// <summary>
        /// 社会组织，不属于企业、政府/事业单位的组织机构（如社会团体、民办非企业、基金会），要求机构已办理组织机构代码证
        /// </summary>
        [Description("社会组织")]
        OtherOrg = 50,
    }
}
