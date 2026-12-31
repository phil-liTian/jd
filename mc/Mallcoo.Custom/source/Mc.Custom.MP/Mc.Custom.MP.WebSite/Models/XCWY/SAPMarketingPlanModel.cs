using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Custom.MP.WebSite.Models.XCWY
{
    public class SAPMarketingPlanModel
    {
        public string MSGTY { get; set; }
        public string MESSAGE { get; set; }
        public List<ITEM> ITEM { get; set; }
    }

    public class ITEM
    {
        public string ZPROJID { get; set; }
        public string ZHDPRNUM { get; set; }
        public string ZHDNUM { get; set; }
        public string ZHDPRNAM { get; set; }
        
    }

    public class SAPMarketingScheduleModel
    {
        public string MSGTY { get; set; }
        public string MESSAGE { get; set; }
        public List<ScheduleITEM> ITEM { get; set; }
    }

    public class ScheduleITEM
    {
        public string ZPROJID { get; set; }
        public string ZYEAR { get; set; }
        public string ZMONTH { get; set; }
        public string ZHDPLNUM { get; set; }
        public string ZHDPLNAM { get; set; }

        public string ZOTKKSRQ1 { get; set; }
        public string ZOTKJSRQ1 { get; set; }
        public string ZOTKKSRQ2 { get; set; }
        public string ZOTKJSRQ2 { get; set; }
        public string ZOTKKSRQ3 { get; set; }
        public string ZOTKJSRQ3 { get; set; }
        public string ZOTKKSRQ4 { get; set; }
        public string ZOTKJSRQ4 { get; set; }
        public string ZOTKKSRQ5 { get; set; }
        public string ZOTKJSRQ5 { get; set; }
        /// <summary>
        /// 爆发期
        /// </summary>
        public List<string> PeriodList
        {
            get
            {
                var ret = new List<string>();
                if (ZOTKKSRQ1 != "00000000" && ZOTKJSRQ1 != "00000000")
                {
                    ret.Add($"{ZOTKKSRQ1}-{ZOTKJSRQ1}");
                }
                if (ZOTKKSRQ2 != "00000000" && ZOTKJSRQ2 != "00000000")
                {
                    ret.Add($"{ZOTKKSRQ2}-{ZOTKJSRQ2}");
                }
                if (ZOTKKSRQ3 != "00000000" && ZOTKJSRQ3 != "00000000")
                {
                    ret.Add($"{ZOTKKSRQ3}-{ZOTKJSRQ3}");
                }
                if (ZOTKKSRQ4 != "00000000" && ZOTKJSRQ4 != "00000000")
                {
                    ret.Add($"{ZOTKKSRQ4}-{ZOTKJSRQ4}");
                }
                if (ZOTKKSRQ5 != "00000000" && ZOTKJSRQ5 != "00000000")
                {
                    ret.Add($"{ZOTKKSRQ5}-{ZOTKJSRQ5}");
                }
                return ret;
            }
        }
    }
}