using Mallcoo.Lib.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 最新sql 实体基类
    /// </summary>
    public class SqlBasicEntity : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 无参构造
        /// </summary>
        public SqlBasicEntity()
        {
        }


        /// <summary>
        /// 主键ID
        /// </summary>
        [Column("id")]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        [Column("mall_id")]
        public long MallID { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        [Column("biz_status")]
        public Status Status { get; set; }=Status.Normal;

        /// <summary>
        /// 是否删除
        /// </summary>
        [Column("is_delete")]
        public bool IsDeleted { get; set; }= false;

        /// <summary>
        /// 创建时间
        /// </summary>
        [Column("create_time")]
        public DateTime CreateTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 更新时间
        /// </summary>
        [Column("update_time")]
        public DateTime UpdateTime { get; set; } = DateTime.Now;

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

    }
}
