using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 标准模板
    /// </summary>
    [BsonIgnoreExtraElements]
    public class StandardTemplate : IEntity<long>, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }        

        /// <summary>
        /// 模板名称
        /// </summary>
        public string Name { get; set; }

        ///// <summary>
        ///// 
        ///// </summary>
        //public long MallID { get; set; }

        ///// <summary>
        ///// 
        ///// </summary>
        //public long ShopID { get; set; }

        ///// <summary>
        ///// 
        ///// </summary>
        //public string MallName { get; set; }

        ///// <summary>
        ///// 
        ///// </summary>
        //public string ShopName { get; set; }

        /// <summary>
        /// 模板缩略图
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 模板Html源码
        /// </summary>
        public string HtmlCode { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public StandardTemplate()
        {
            this.CreateTime = DateTime.Now;
            this.UpdateTime = DateTime.Now;
        }
    }
}
