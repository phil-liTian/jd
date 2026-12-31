using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 享道出行  新老权益 配置表
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class XDCXRightConfig : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 新用户  权益名称
        /// </summary>
        public string NewUserName { get; set; }

        /// <summary>
        /// 新用户  权益详情
        /// </summary>
        public string NewUserDesc { get; set; }

        /// <summary>
        /// 新用户 权益标识
        /// </summary>
        public string NewUserRightsID { get; set; }

        /// <summary>
        /// 老用户  权益名称
        /// </summary>
        public string OldUserName { get; set; }

        /// <summary>
        /// 老用户  权益详情
        /// </summary>
        public string OldUserDesc { get; set; }

        /// <summary>
        /// 老用户 权益标识
        /// </summary>
        public string OldUserRightsID { get; set; }

        /// <summary>
        /// 跳转小程序  appid
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 跳转小程序  path
        /// </summary>
        public string Path { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreateID { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///  修改人
        /// </summary>
        public string UpdateName { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdateID { get; set; }
    }
}
