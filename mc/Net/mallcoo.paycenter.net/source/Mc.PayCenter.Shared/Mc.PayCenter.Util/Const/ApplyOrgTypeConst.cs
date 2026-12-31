using System.Collections.Generic;

namespace Mc.PayCenter.Util
{
    /// <summary>
    /// 
    /// </summary>
    public class ApplyOrgTypeConst
    {
        public static Dictionary<int, ApplyOrgTypEntityConst> applyOrgTypDict = null;

        static ApplyOrgTypeConst()
        {
            applyOrgTypDict = new Dictionary<int, ApplyOrgTypEntityConst>();
            applyOrgTypDict.Add(10, new ApplyOrgTypEntityConst()
            {
                Name = "小微商户",
                Desc = "指无营业执照的商户"
            });

            applyOrgTypDict.Add(15, new ApplyOrgTypEntityConst()
            {
                Name = "个人卖家",
                Desc = "指无营业执照，已持续从事电子商务经营活动满6个月，且期间经营收入累计超过20万元"
            });

            applyOrgTypDict.Add(20, new ApplyOrgTypEntityConst()
            {
                Name = "个体工商户",
                Desc = "营业执照上的主体类型一般为个体户、个体工商户、个体经营"
            });

            applyOrgTypDict.Add(30, new ApplyOrgTypEntityConst()
            {
                Name = "企业",
                Desc = "营业执照上的主体类型一般为有限公司、有限责任公司"
            });

            applyOrgTypDict.Add(35, new ApplyOrgTypEntityConst()
            {
                Name = "事业单位",
                Desc = "包括国内各类事业单位，如：医疗、教育、学校等单位。"
            });

            applyOrgTypDict.Add(40, new ApplyOrgTypEntityConst()
            {
                Name = "政府机关",
                Desc = "包括各级、各类政府机关，如机关党委、税务、民政、人社、工商、商务、市监等"
            });

            applyOrgTypDict.Add(50, new ApplyOrgTypEntityConst()
            {
                Name = "社会组织",
                Desc = "包括社会团体、民办非企业、基金会、基层群众性自治组织、农村集体经济组织等组织。"
            });



        }
    }
    /// <summary>
    /// 进件主体说明
    /// </summary>
    public class ApplyOrgTypEntityConst
    {
        /// <summary>
        /// 应用名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }
    }
}
