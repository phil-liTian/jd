using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.OpenPlatform.Entity.Log
{
    /// <summary>
    /// 开放平台接口调用量，按应用、接口、小时汇总。只统计请求次数。
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OpenAPICallStat : IEntity<string>
    {
        /// <summary>
        /// StatHour + AppID + APIName
        /// </summary>
        [BsonId]
        public string ID { get; set; } = string.Empty;

        /// <summary>
        /// 应用ID。请求头为空时记空字符串。
        /// </summary>
        public string AppID { get; set; } = string.Empty;

        /// <summary>
        /// 请求路径，与 ES 请求日志的 APIName 一致。
        /// </summary>
        public string APIName { get; set; } = string.Empty;

        /// <summary>
        /// 统计小时，北京时间，格式 yyyyMMddHH。
        /// </summary>
        public string StatHour { get; set; } = string.Empty;

        /// <summary>
        /// 统计日期，北京时间，格式 yyyyMMdd。
        /// </summary>
        public string StatDate { get; set; } = string.Empty;

        /// <summary>
        /// 该小时请求次数。
        /// </summary>
        public long CallCount { get; set; }

        /// <summary>
        /// 本行最后一次覆盖写入时间。
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
