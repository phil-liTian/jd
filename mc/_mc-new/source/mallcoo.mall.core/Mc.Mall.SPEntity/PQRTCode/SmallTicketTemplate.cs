using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 小票模板表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SmallTicketTemplate : IAutoIncr<long>
    {
        #region 常量

        /// <summary>
        /// 小票模板ID
        /// </summary>
        public const string STTID = "STTID";

        #endregion

        /// <summary>
        /// 小票模板ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 纸张模版ID
        /// </summary>
        [BsonElement(PaperTemplate.PTID)]
        public long PaperTemplateID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 模板类型
        /// </summary>
        public PQRTTemplateType Type { get; set; }

        /// <summary>
        /// 模板名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 模板图片
        /// </summary>
        public string Img { get; set; }

        /// <summary>
        /// 模板key(模板固定，与之对应)
        /// </summary>
        public string TempKey { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public State State { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public SmallTicketTemplate()
        {
            CreateTime = DateTime.Now;
            State = State.Normal;
        }

    }
}
