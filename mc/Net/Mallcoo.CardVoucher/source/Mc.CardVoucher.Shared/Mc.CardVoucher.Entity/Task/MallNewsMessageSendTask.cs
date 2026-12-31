using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.CardVoucher.Entity
{
    [BsonIgnoreExtraElements]
    public class MallNewsMessageSendTask : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 微信带参二维码唯一ID【必传】
        /// </summary>
        public string QrID { get; set; }

        public long UserID { get; set; }

        public string OpenID { get; set; }

        public string MiniProgrameAppId { get; set; }

        public string MiniProgramePagePath { get; set; }

        public string Title { get; set; }

        public string PicUrl { get; set; }

        /// <summary>
        /// 是否已处理（true：已处理）
        /// </summary>
        public bool IsProcess { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int ExecuteCount { get; set; }

        /// <summary>
        /// 请求描述
        /// </summary>
        public string Request { get; set; }

        /// <summary>
        /// 响应描述
        /// </summary>
        public string Response { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public MallNewsMessageSendTask()
        {
            var nowTime = DateTime.Now;
            CreateTime = nowTime;
            UpdateTime = nowTime;
            IsProcess = false;
        }
    }
}