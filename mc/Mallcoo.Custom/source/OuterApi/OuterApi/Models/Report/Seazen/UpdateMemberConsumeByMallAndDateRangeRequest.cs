using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using OuterApi.Models;

namespace OuterApi.Models.Report.Seazen
{
    public class UpdateMemberConsumeByMallAndDateRangeRequest : RequestModelWithSign
    {
        /// <summary>
        /// 新城商场Id
        /// </summary>
        public string MallID { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public string StartDate { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public string EndDate { get; set; }
        /// <summary>
        /// 新城报表Id
        /// </summary>
        public string ReportId { get; set; }

        public override bool ParamValid()
        {
            if (base.ParamValid())
            {
                if (string.IsNullOrWhiteSpace(MallID) || string.IsNullOrWhiteSpace(ReportId))
                {
                    return false;
                }
                DateTime startDate;
                DateTime endDate;
                if (DateTime.TryParse(StartDate, out startDate) == false)
                {
                    return false;
                }
                if (DateTime.TryParse(EndDate, out endDate) == false)
                {
                    return false;
                }
                if (startDate > endDate)
                {
                    return false;
                }

                return true;
            }
            return false;
        }
    }
}