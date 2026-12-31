using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.ERP
{
    /// <summary>
    /// 下单时 商户 所有寄存配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CustomOrderDepositConfig :  Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }


        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 定制单ID
        /// </summary>
        public long COrderID { get; set; }

        /// <summary>
        /// 寄存配置ID
        /// </summary>
        public long DepositConfigID { get; set; }

        /// <summary>
        /// 寄存方式
        /// </summary>
        public List<DepositItem> Items { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }


        /// <summary>
        /// 
        /// </summary>
        public CustomOrderDepositConfig() {
            CreateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }
}
