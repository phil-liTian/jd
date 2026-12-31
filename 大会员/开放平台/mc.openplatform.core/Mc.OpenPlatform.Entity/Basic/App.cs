using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;

namespace Mc.OpenPlatform.Entity
{
    /// <summary>
    /// 应用表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class App : IEntity<string>
    {
        #region 常量

        /// <summary>
        /// 应用ID
        /// </summary>
        public const string AppID = "AppID";

        #endregion

        /// <summary>
        /// 应用ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }
        /// <summary>
        /// 应用logo
        /// </summary>
        public string Logo { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 集团ID
        /// </summary>
        public long? MallGroupID { get; set; }
        /// <summary>
        /// 集团名称
        /// </summary>
        public string MallGroupName { get; set; }
        /// <summary>
        /// 组织类型  1集团  2 商场   3 内部
        /// </summary>
        public int? OrgType { get; set; }
        /// <summary>
        /// 商场权限
        /// </summary>
        public List<long> MallIDList { get; set; }
        /// <summary>
        /// 开发者ID
        /// </summary>
        [BsonElement(DeveloperInfo.DevID)]
        public long DeveloperInfoID { get; set; }

        /// <summary>
        /// 应用名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 应用简介
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 应用密钥集合
        /// </summary>
        //public List<WebAPPKey> KeyList { get; set; }

        /// <summary>
        /// 是否永久有效
        /// </summary>
        public bool IsPerpetual { get; set; }

        /// <summary>
        /// 应用有效开始时间[IsPerpetual等于false时有效]
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime BeginTime { get; set; }

        /// <summary>
        /// 应用有效结束时间[IsPerpetual等于false时有效]
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 是否是基础应用类型
        /// </summary>
        public bool? IsBaseType { get; set; }

        /// <summary>
        /// 应用类型ID
        /// </summary>
        public long AppTypeID { get; set; }

        /// <summary>
        /// 作用域集合
        /// </summary>
        public List<string> ScopeList { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreateID { get; set; }

        /// <summary>
        /// 创建人名称
        /// </summary>
        public string CreateName { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后修改人ID
        /// </summary>
        public long UpdateID { get; set; }

        /// <summary>
        /// 最后修改人名称
        /// </summary>
        public string UpdateName { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Mc.Mall.Enum.Status? State { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public App()
        {
            State = null;
            CreateTime = DateTime.Now;
            ScopeList = new List<string>();
            //KeyList = new List<WebAPPKey>();
        }
    }

    /// <summary>
    /// 应用密钥
    /// </summary>
    //public class WebAPPKey
    //{
    //    /// <summary>
    //    /// 私钥
    //    /// </summary>
    //    public string PrivateKey { get; set; }

    //    /// <summary>
    //    /// 公钥
    //    /// </summary>
    //    public string PublicKey { get; set; }

    //    /// <summary>
    //    /// 是否为临时有效
    //    /// </summary>
    //    public bool IsTemporary { get; set; }

    //    /// <summary>
    //    /// 失效时间
    //    /// </summary>
    //    [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
    //    public DateTime EndTime { get; set; }

    //    /// <summary>
    //    /// 废除人ID
    //    /// </summary>
    //    public long AnnulID { get; set; }

    //    /// <summary>
    //    /// 废除人
    //    /// </summary>
    //    public string AnnulName { get; set; }

    //    /// <summary>
    //    /// 废除时间
    //    /// </summary>
    //    [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
    //    public DateTime AnnulTime { get; set; }
    //}
}
