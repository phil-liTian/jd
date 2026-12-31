using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 用户发票信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Invoice : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 发票抬头类型
        /// </summary>
        public InvoiceTitleType TitleType { get; set; }

        /// <summary>
        /// 发票抬头
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 开具方式
        /// </summary>
        public InvoiceIssuedType IssuedType { get; set; }

        #region other

        /// <summary>
        /// 状态
        /// </summary>
        public Mallcoo.Lib.Enum.Status Status { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新者ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 更新者姓名
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        #endregion
        
        /// <summary>
        /// 构造函数
        /// </summary>
        public Invoice()
        {
            TitleType = InvoiceTitleType.Person;
            IssuedType = InvoiceIssuedType.Ordinary;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Mallcoo.Lib.Enum.Status.Normal;
        }
    }
}
