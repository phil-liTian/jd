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
    /// 
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OcrShopAliasStatistics : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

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
        public double RecognitionRate { get; set; }
        public double RecognitionNumerator { get; set; }
        public double RecognitionDenominator { get; set; }
        public double UnrecognizedRate { get; set; }
        public double UnrecognizedNumerator { get; set; }
        public double UnrecognizedDenominator { get; set; }
        public double FalseRecognitionRate { get; set; }
        public double FalseRecognitionNumerator { get; set; }
        public double FalseRecognitionDenominator { get; set; }
        public double AIRecognitionRate { get; set; }
        public double AIRecognitionNumerator { get; set; }
        public double AIRecognitionDenominator { get; set; }
        public double AIUnrecognizedRate { get; set; }
        public double AIUnrecognizedNumerator { get; set; }
        public double AIUnrecognizedDenominator { get; set; }
        public double AIFalseRecognitionRate { get; set; }
        public double AIFalseRecognitionNumerator { get; set; }
        public double AIFalseRecognitionDenominator { get; set; }
    }
}
