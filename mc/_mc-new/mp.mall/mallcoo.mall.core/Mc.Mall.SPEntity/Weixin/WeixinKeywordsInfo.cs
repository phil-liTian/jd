using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 微信 菜单设置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WeixinKeywordsInfo : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID{get;set;}

        /// <summary>
        /// 微信消息类型（响应类型）
        /// </summary>
        public WeixinMessageType WeixinMessageType{get;set;}

        /// <summary>
        /// 按钮类型：url:跳转URL|text：返回文本|article：返回图文列表|custom：自定义
        /// </summary>
        public string CmsType{get;set;}

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID{get;set;}

        /// <summary>
        ///商户
        /// </summary>
        public long? ShopID{get;set;}


        /// <summary>
        /// 相应条件（关键字,多个关键字用“,”分隔)
        /// </summary>
        public string Keywords{get;set;}

        /// <summary>
        /// 关键字
        /// </summary>
        public List<string> KeyWordsSplit{get;set;}


        /// <summary>
        /// 回复的存文本
        /// </summary>
        public string Text{get;set;}

        /// <summary>
        /// 关联内容的ID
        /// </summary>
        public long? RefID{get;set;}

        /// <summary>
        /// 摘要(单图文使用)
        /// </summary>
        public string SiglePhotoText{get;set;}

        /// <summary>
        /// 状态，（1：上线(显示)，0：下线(不显示)）
        /// </summary>
        public Status Status{get;set;}

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime{get;set;}

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID{get;set;}

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator{get;set;}

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime{get;set;}

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID{get;set;}

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator{get;set;}


        public WeixinKeywordsInfo()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
            WeixinMessageType = WeixinMessageType.Text;//文本
            KeyWordsSplit = new List<string>();
        }
    }

}
