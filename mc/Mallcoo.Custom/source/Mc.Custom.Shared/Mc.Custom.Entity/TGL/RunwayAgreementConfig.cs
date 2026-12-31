using Mc.Custom.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.TGL
{
    /// <summary>
    /// 跑道协议
    /// </summary>
    [BsonIgnoreExtraElements]
    public class RunwayAgreementConfig : LBaseMPEntity
    {
        /// <summary>
        /// 协议自定义No
        /// </summary>

        public string AgreementNo { get; set; }
        /// <summary>
        /// 协议版本名称
        /// </summary>
        public string AgreementVersionName { get; set; }
        /// <summary>
        ///状态（冻结/解冻状态）
        /// </summary>
        public BasicStatus Status { get; set; }
        /// <summary>
        /// 跑道介绍
        /// </summary>
        public string RunwayDesc { get; set; }
        /// <summary>
        /// 跑道图片
        /// </summary>

        public string RunwayPicture { get; set; }
        /// <summary>
        ///是否每次均要授权
        /// </summary>
        public bool IsRealTimeAuth { get; set; } = false;
        /// <summary>
        /// 协议
        /// </summary>
        public List<AgreementConfig> Agreements { get; set; }
        /// <summary>
        ///跑道协议下面一段
        /// </summary>
        public string RunwayDescV2 { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public class AgreementConfig 
    {
        /// <summary>
        /// 主键
        /// </summary>
        public string  ID { get; set; }
        /// <summary>
        /// 协议名称
        /// </summary>
        public string  Name { get; set; }

        /// <summary>
        /// 协议内容
        /// </summary>
        public string Content { get; set; }
    }
}
