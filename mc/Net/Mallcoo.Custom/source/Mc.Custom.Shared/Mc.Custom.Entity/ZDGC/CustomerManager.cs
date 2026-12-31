using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.ZDGC
{
    /// <summary>
    /// 客户经理
    /// </summary>
    public class CustomerManager : LIDEntity
    {
        /// <summary>
        /// 客户经理ID
        /// </summary>
        public string CustomerID { get; set; }

        /// <summary>
        /// 客户经理姓名
        /// </summary>
        public string CustomerName { get; set; }

        /// <summary>
        ///创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
    }
}
