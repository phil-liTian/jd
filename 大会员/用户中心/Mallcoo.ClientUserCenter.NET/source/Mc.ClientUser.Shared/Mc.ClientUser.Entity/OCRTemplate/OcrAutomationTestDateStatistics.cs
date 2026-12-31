using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity.OCRTemplate
{
    [BsonIgnoreExtraElements]
    public class OcrAutomationTestDateStatistics : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 自动化运维测试任务id
        /// </summary>
        public long AutomationTestTaskID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 统计日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StatisticDate { get; set; }

        /// <summary>
        /// 商场任务ID
        /// <see cref="OcrMallTask"/>
        /// </summary>
        public long MallTaskID { get; set; }
        public bool IsSelected { get; set; }
        public bool AIIsSelected { get; set; }
        public long Count { get; set; }
        public object DateModesRate { get; set; }
        public double AccuracyRate { get; set; }
        public double AccuracyNumerator { get; set; }
        public double AccuracyDenominator { get; set; }
        public double AIAccuracyRate { get; set; }
        public double AIAccuracyNumerator { get; set; }
        public double AIAccuracyDenominator { get; set; }
        public double ErrorRate { get; set; }
        public double ErrorNumerator { get; set; }
        public double ErrorDenominator { get; set; }
        public double AIErrorRate { get; set; }
        public double AIErrorNumerator { get; set; }
        public double AIErrorDenominator { get; set; }
    }
}
