using Mc.Mall.Enum;
using Mc.Mall.Enum.PQRCode;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 带参二维码-场景
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class PQRScene : IEntity<string>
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
        public PQRBusinessType BusinessType{ get; set; }


        /// <summary>
        /// 二维码使用场景（商场入口处；大厅；中庭等）
        /// </summary>
        public string Scene{ get; set; }

        /// <summary>
        /// 打开方式
        /// </summary>
        public OpenModeType OpenModeType { get; set; }

        /// <summary>
        ///  1部分成功 2发布成功
        /// </summary>
        public int QrCodeStatus { get; set; }
        /// <summary>
        /// 投放点（商场入口处；大厅；中庭等）  【废弃 使用PQRLocation】
        /// </summary>
        public List<string> LocationList{ get; set; }


        /// <summary>
        /// 回复类型（1：文本；2：图文；3：多图文）
        /// </summary>
        public ReplyType ReplyType{ get; set; }

        /// <summary>
        /// 回复内容（标题）
        /// </summary>
        public string ReplyTitle { get; set; }

        /// <summary>
        /// 回复内容（文本）
        /// </summary>
        public string ReplyContent { get; set; }

        /// <summary>
        /// 回复内容（图片）
        /// </summary>
        public string ReplyPhoto{ get; set; }


        /// <summary>
        /// 关联素材ID（图文）[之前是废弃的，现在又正式启用了，2017-11-17 ]
        /// </summary>
        public long? ArticleRefID{ get; set; }



        /// <summary>
        /// 活动类型（现有业务）
        /// </summary>
        public ActivityType? ActivityType{ get; set; }

        /// <summary>
        /// 活动ID（现有业务）
        /// </summary>
        public long? ActivityID{ get; set; }

        /// <summary>
        /// 活动名称（现有业务）
        /// </summary>
        public string ActivityName{ get; set; }

        /// <summary>
        /// 活动开始时间（现有业务）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ActivityStartTime{ get; set; }

        /// <summary>
        /// 活动结束（现有业务）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ActivityEndTime{ get; set; }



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
        public List<long> ShopIDList{ get; set; }



        /// <summary>
        /// 描述
        /// </summary>
        public string Desc{ get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status{ get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime{ get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID{ get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator{ get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateTime{ get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID{ get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }


        /// <summary>
        /// 跳转url
        /// </summary>
        public string URL { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }


        /// <summary>
        /// 带参二维码类型(1:普通带参二维码；2：小程序)
        /// </summary>
        public int PQRType { get; set; }

        /// <summary>
        /// 小程序消息类型,兼容老数据，PQRType=2时，若AppletMsgType=0 默认当作模板消息使用【1、模板消息；2、文本消息；3、小程序卡片】
        /// </summary>
        public int AppletMsgType { get; set; }

        /// <summary>
        /// 小程序类型：0|猫酷小程序，1|第三方小程序
        /// </summary>
        public int WeAppType { get; set; }

        /// <summary>
        /// 小程序ID
        /// </summary>
        public string WeAppID { get; set; }

        /// <summary>
        /// 小程序名称
        /// </summary>
        public string WeAppName { get; set; }

        /// <summary>
        /// 跳转链接id
        /// </summary>
        public long? SysfunctionResID { get; set; }

        /// <summary>
        /// 模板消息内容
        /// </summary>
        public PQRTemplateMessage TemplateMessage { get; set; }

        /// <summary>
        /// 消息内容【小程序卡片、文本消息内容】
        /// </summary>
        public PQRMessageContent MessageContent { get; set; }

    /// <summary>
    /// 构造
    /// </summary>
        public PQRScene()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            ShopIDList = new List<long>();
            PQRType = 1;
        }
    }
}
