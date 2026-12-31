using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.MySQL
{
    public class BaseMySQLEntity<TKey>
    {
        /// <summary>
        /// 自增Id
        /// </summary>
        [Key]
        [Column("id")]
        public TKey Id { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [Column("create_time")]
        public DateTime CreateTime { get; set; } = DateTime.Now;
        /// <summary>
        /// 是否删除 0否 1是
        /// </summary>
        [Column("is_delete")]
        public bool IsDelete { get; set; }
        /// <summary>
        /// MySQL时间戳
        /// </summary>
        [ReadOnly]
        [Column("latest_time")]
        public DateTime LatestTime { get; set; }
        ///// <summary>
        ///// MySQL时间戳-转换后
        ///// </summary>
        //[ReadOnly]
        //[NotMapped]
        //public DateTime LatestTime
        //{
        //    get
        //    {
        //        DateTime result = new DateTime();
        //        if (!string.IsNullOrWhiteSpace(latest_time))
        //        {
        //            DateTime.TryParseExact(latest_time, "yyyyMMddHHmmss", null, System.Globalization.DateTimeStyles.None, out result);
        //        }
        //        return result;
        //    }
        //}
    }

    public class BaseMySQLEntity : BaseMySQLEntity<uint>
    {

    }
}
