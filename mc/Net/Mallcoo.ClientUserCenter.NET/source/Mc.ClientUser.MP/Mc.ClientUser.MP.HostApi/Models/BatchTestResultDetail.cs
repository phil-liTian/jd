using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.ClientUser.MP.HostApi.Models
{
    public class BatchTestResultDetail
    {
        /// <summary>
        /// 样本总数
        /// </summary>
        public int SampleCount { get; set; }
        /// <summary>
        /// 执行数
        /// </summary>
        public int ExecutionCount { get; set; }
        /// <summary>
        /// 四项正确率
        /// </summary>
        public decimal FourAccuracy { get; set; }
        /// <summary>
        /// 商户正确率
        /// </summary>
        public decimal ShopAccuracy { get; set; }
        /// <summary>
        /// 金额正确率
        /// </summary>
        public decimal AmountAccuracy { get; set; }
        /// <summary>
        /// 时间日期正确率
        /// </summary>
        public decimal DatetimeAccuracy { get; set; }
        /// <summary>
        /// 流水号正确率
        /// </summary>
        public decimal SerialNoAccuracy { get; set; }
        /// <summary>
        /// 样本范围
        /// </summary>
        public int SampleRangeType { get; set; }
        public string SampleRangeTypeStr { get; set; }
        public string SampleFileName { get; set; }
        public string SampleFilePath { get; set; }
        public int TemplateType { get; set; }
        public string TemplateTypeStr { get; set; }
        public string TemplateFileName { get; set; }
        public string TemplateFilePath { get; set; }
    }
}