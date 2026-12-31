using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Web.Script.Serialization;

namespace Mc.MPUserIdentity.Entity
{
    /// <summary>
    /// 菜单信息表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Menu : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 菜单节点名称
        /// </summary>
        public string MenuName { get; set; }

        /// <summary>
        ///AppID
        /// </summary>
        public int AppID { get; set; }

        /// <summary>
        ///SiteID
        /// </summary>
        public int SiteID { get; set; }

        /// <summary>
        ///MenuXml
        /// </summary>
        public string MenuXML { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新日期(数据同步依赖字段)
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 菜单构造函数
        /// </summary>
        public Menu()
        {

            UpdateTime = DateTime.Now;
            CreateTime = DateTime.Now;

        }
    }

   
}
