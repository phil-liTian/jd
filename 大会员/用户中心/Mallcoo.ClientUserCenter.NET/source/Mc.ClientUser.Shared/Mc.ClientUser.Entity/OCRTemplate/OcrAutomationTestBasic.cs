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
    /// 批量运维测试自研AI识别结果
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OcrAutomationTestBasic : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 自动化运维测试测试任务ID
        /// </summary>
        public long AutomationTestTaskID { get; set; }
        /// <summary>
        /// 流水号
        /// </summary>
        public string TraceID { get; set; }
        /// <summary>
        /// 图片地址
        /// </summary>
        public string ImageUrl { get; set; }
        /// <summary>
        /// 识别结果原数据
        /// </summary>
        public string OcrRecognize { get; set; }
        /// <summary>
        /// 识别结果原数据
        /// </summary>
        public object OcrEvaluationOrigin { get; set; }
        /// <summary>
        /// 识别返回结果
        /// </summary>
        public object OcrEvaluationResult { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreatedOn { get; set; }
        /// <summary>
        ///记录更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdatedOn { get; set; }
    }
}
