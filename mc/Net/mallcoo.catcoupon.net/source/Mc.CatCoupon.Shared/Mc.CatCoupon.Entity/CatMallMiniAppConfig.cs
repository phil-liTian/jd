using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.CatCoupon.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.CatCoupon.Entity
{
    /// <summary>
    /// 小程序发送消息配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CatMallMiniAppConfig : IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 微信模板消息原始地址
        /// </summary>
        public string FileUrl { get; set; }

        /// <summary>
        /// 小程序卡片图片原生地址
        /// </summary>
        public string MiniFileUrl { get; set; }

        /// <summary>
        /// 图片素材id
        /// </summary>
        public string ThumbMediaId { get; set; }

        /// <summary>
        /// 小程序appid
        /// </summary>
        public string MiniProgrameAppId { get; set; }

        /// <summary>
        /// 消息通知方式
        /// </summary>
        public MsgNotifyType NotifyType { get; set; }

        /// <summary>
        /// 消息标题
        /// </summary>
        public string MsgTitle { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 数据更新时间
        /// 此数据已经放弃
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        [Obsolete]
        public DateTime AppIdUpdateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdateUserID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 版本号
        /// </summary>
        public int Version { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public CatMallMiniAppConfig()
        {
            CreateTime = DateTime.Now;
        }
    }
}
