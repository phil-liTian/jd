using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.CatCoupon.Entity
{
    /// <summary>
    /// 小程序卡片发送消息
    /// </summary>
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

        /// <summary>
        /// 用户openid
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 用户openid
        /// </summary>
        public string OpenID { get; set; }

        /// <summary>
        /// 小程序序appid
        /// </summary>
        public string MiniProgrameAppId { get; set; }

        /// <summary>
        /// 小程序路径
        /// </summary>
        public string MiniProgramePagePath { get; set; }

        /// <summary>
        /// 小程序消息title
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 图片地址
        /// </summary>
        public string PicUrl { get; set; }

        /// <summary>
        /// 图片素材id
        /// </summary>
        public string ThumbMediaId { get; set; }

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
        /// 构造函数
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