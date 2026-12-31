using Mc.ClientUser.Enum.OcrTemplate;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity.OCRTemplate
{
    /// <summary>
    /// 商户自动运维测试金额相关结果
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OcrAutomationTestAmountResult : IAutoIncr<long>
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

        /// <summary>
        /// 模板等级
        /// </summary>
        public int TemplateLevel { get; set; }

        /// <summary>
        /// 模板编号
        /// </summary>
        public string TemplateCode { get; set; }

        /// <summary>
        /// 待更替的金额最大值
        /// </summary>
        public decimal NewMax { get; set; }

        /// <summary>
        /// 待更替的金额最小值
        /// </summary>
        public decimal NewMin { get; set; }

        /// <summary>
        /// 样本统计金额最大值
        /// </summary>
        public decimal AmountMax { get; set; }

        /// <summary>
        /// 样本统计金额最小值
        /// </summary>
        public decimal AmountMin { get; set; }

        /// <summary>
        /// 金额类型
        /// </summary>
        public int AmountType { get; set; }

        /// <summary>
        /// 金额类型占比
        /// </summary>
        public double AmountTypeRate { get; set; }

        /// <summary>
        /// 金额前置词
        /// </summary>
        public string[] AmountPrefix { get; set; }

        /// <summary>
        /// 执行状态（更新商户模板）
        /// </summary>
        public QueueTaskStatus TaskStatus { get; set; }

        /// <summary>
        /// 任务处理错误信息
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
