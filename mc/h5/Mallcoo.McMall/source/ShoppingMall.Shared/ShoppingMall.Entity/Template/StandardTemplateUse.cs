using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// App模板
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class StandardTemplateUse : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string TemplateName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string Tag { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string Html { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID{ get; set; }

        /// <summary>
        ///商场名字
        /// </summary>
        public string MallName{ get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID{ get; set; }

        /// <summary>
        /// 商户名字
        /// </summary>
        public string ShopName{ get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime{ get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime{ get; set; }

        /// <summary>
        /// 默认构造
        /// </summary>
        public StandardTemplateUse()
        {
            this.CreateTime = DateTime.Now;
            this.UpdateTime = DateTime.Now;
            this.Tag = Guid.NewGuid().ToString();
        }
    }
}
