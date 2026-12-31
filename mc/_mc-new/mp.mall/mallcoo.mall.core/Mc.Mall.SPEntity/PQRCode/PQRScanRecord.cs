using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 带参二维码-扫码记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class PQRScanRecord : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 业务类型
        /// </summary>
        public PQRBusinessType BusinessType { get; set; }


        /// <summary>
        /// 二维码使用场景ID（商场入口处；大厅；中庭等）
        /// </summary>
        public string SceneID { get; set; }

        /// <summary>
        /// 二维码使用场景（商场入口处；大厅；中庭等）
        /// </summary>
        public string Scene { get; set; }


        /// <summary>
        /// 系统自动生成（唯一，以PQR为前缀13位），用于获取微信Ticket  PQR+GUID
        /// </summary>
        public string PQRID { get; set; }

        /// <summary>
        /// 投放点、商家名称（商场入口处；大厅；中庭等）
        /// </summary>
        public string Location { get; set; }

        /// <summary>
        /// 投放点ID
        /// </summary>
        public long LocationID { get; set; }


        /// <summary>
        /// 活动类型（现有业务）
        /// </summary>
        public ActivityType? ActivityType { get; set; }

        /// <summary>
        /// 活动ID（现有业务）
        /// </summary>
        public long? ActivityID { get; set; }

        /// <summary>
        /// 活动名称（现有业务）
        /// </summary>
        public string ActivityName { get; set; }

        /// <summary>
        /// 活动内容（现有业务）
        /// </summary>
        public string ActivityContent { get; set; }

        /// <summary>
        /// 活动开始时间（现有业务）
        /// </summary>
        public DateTime? ActivityStartTime { get; set; }

        /// <summary>
        /// 活动结束（现有业务）
        /// </summary>
        public DateTime? ActivityEndTime { get; set; }


        /// <summary>
        ///用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        ///微信OpenID
        /// </summary>
        public string OpenID { get; set; }

        /// <summary>
        ///小程序OpenID
        /// </summary>
        public string MiniProgramOpenID { get; set; }

        /// <summary>
        /// 是否是第一次关注
        /// </summary>
        public bool IsFirstTime { get; set; }


        /// <summary>
        ///关联MallCard表
        /// </summary>
        public long? MallCardID { get; set; }

        /// <summary>
        ///卡ID
        /// </summary>
        public string CardID { get; set; }

        /// <summary>
        ///卡No
        /// </summary>
        public string CardNo { get; set; }



        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///商场
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 投放商家
        /// </summary>
        public long? ShopID { get; set; }

        /// <summary>
        ///统计类型(1:链接，2:扫码)
        /// </summary>
        public int StatisticType { get; set; }


        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }


        /// <summary>
        /// 构造
        /// </summary>
        public PQRScanRecord()
        {
            CreateTime = DateTime.Now;
            StatisticType = 2;
        }
    }
}
