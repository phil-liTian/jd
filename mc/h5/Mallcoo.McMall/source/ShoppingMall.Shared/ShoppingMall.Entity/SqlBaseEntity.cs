using Mallcoo.Lib.Enum;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// mysql 实体基类
    /// </summary>
    public class SqlBaseEntity
    {
        /// <summary>
        /// 状态
        /// </summary>
        [Column("status")]
        public Status Status { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Column("create_time")]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [Column("update_time")]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        [Column("creator_id")]
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        [Column("creator")]
        public string Creator { get; set; }
        /// <summary>
        /// 更新者ID
        /// </summary>
        [Column("updator_id")]
        public long UpdatorID { get; set; }

        /// <summary>
        /// 更新者姓名
        /// </summary>
        [Column("updator")]
        public string Updator { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public SqlBaseEntity()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }
}
