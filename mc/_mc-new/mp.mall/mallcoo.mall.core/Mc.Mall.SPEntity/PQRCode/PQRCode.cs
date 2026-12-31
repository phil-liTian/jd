using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 带参二维码-码
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class PQRCode : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }


        /// <summary>
        /// 二维码使用场景ID（商场入口处；大厅；中庭等）
        /// </summary>
        public string SceneID{ get; set; }

        /// <summary>
        /// 系统自动生成（唯一，以PQR为前缀13位），用于获取微信Ticket  PQR+GUID
        /// </summary>
        public string PQRID{ get; set; }

        /// <summary>
        /// 投放点、商家名称（商场入口处；大厅；中庭等）
        /// </summary>
        public string Location{ get; set; }

        /// <summary>
        /// 投放点ID
        /// </summary>
        public long LocationID { get; set; }



        /// <summary>
        /// 二维码 Ticket[暂时弃用]
        /// </summary>
        public string Ticket{ get; set; }

        /// <summary>
        /// 二维码地址（扫码后请求微信的地址）
        /// </summary>
        public string Url{ get; set; }

        /// <summary>
        /// 二维码状态（0 已经生成二维码 1已经添加规则 2已经发布规则）
        /// </summary>
        public int CodeStatus { get; set; }

        /// <summary>
        /// 错误原因
        /// </summary>
        public string CodeMessage{ get; set; }
        /// <summary>
        /// 二维码尺寸
        /// </summary>
        public int Width{ get; set; }

        /// <summary>
        /// 二维码尺寸
        /// </summary>
        public int Height{ get; set; }


        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID{ get; set; }

        /// <summary>
        ///商场
        /// </summary>
        public string MallName{ get; set; }

        /// <summary>
        /// 投放商家
        /// </summary>
        public long? ShopID{ get; set; }

        /// <summary>
        /// 二维码的批次号
        /// </summary>
        public long BatchNumber { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime{ get; set; }

        /// <summary>
        /// 版本 1|老版 2|新版
        /// </summary>
        public int Version { get; set; }

        /// <summary>
        /// 构造
        /// </summary>
        public PQRCode()
        {
            CreateTime = DateTime.Now;
        }

    }
}
