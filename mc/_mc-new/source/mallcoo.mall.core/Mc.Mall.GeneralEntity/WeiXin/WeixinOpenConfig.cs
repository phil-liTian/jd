using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.GeneralEntity
{
    [BsonIgnoreExtraElements]
    public class WeixinOpenConfig : IAutoIncr<long>
    {
        #region 项目版标准版区分字段
        /// <summary>
        /// 产品版本（1：标准版；2项目版）
        /// </summary>
        public int Product_Ver { get; set; }
        #endregion

        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 公众号第三方平台的AppID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 公众号第三方平台的AppSecret
        /// </summary>
        public string AppSecret { get; set; }

        /// <summary>
        /// 公众号第三方平台接收消息的校验token
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// 公众号第三方平台接收消息的加密symmetric_key
        /// </summary>
        public string EncodingAESKey { get; set; }

        /// <summary>
        /// 微信每隔10分钟推送的ticket
        /// </summary>
        public string ComponentVerifyTicket { get; set; }

        /// <summary>
        /// 微信ComponentAccessToken
        /// </summary>
        public string ComponentAccessToken { get; set; }

        /// <summary>
        /// 微信回调信息（1：推送Ticket，2：取消授权，3：其他）
        /// </summary>
        public string CallBackMsg { get; set; }

        #region Mallcoo保留字段
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 状态
        /// </summary>		
        public Status Status { get; set; }
        #endregion

        /// <summary>
        /// 
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ComponentAccessTokenUpdateTime;

        /// <summary>
        /// 构造函数
        /// </summary>
        public WeixinOpenConfig()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            ComponentVerifyTicket = "";
            ComponentAccessToken = "";
            Product_Ver = 1;
        }
    }
}
