using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.YOD
{
    /// <summary>
    /// 分销用户
    /// </summary>
    [Table("drp_user")]
    public class DrpUser : DrpEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [Column("id")]
        public long ID { get; set; }

        /// <summary>
        /// 项目ID
        /// </summary>
        [Column("project_id")]
        public long ProjectID { get; set; }

        /// <summary>
        /// 分销用户ID
        /// </summary>
        [Column("user_id")]
        public long UID { get; set; }

        [Column("pid")]
        public long PID { get; set; }

        /// <summary>
        /// 用户编号（邀请码）
        /// </summary>
        [Column("code")]
        public string Code { get; set; }

        /// <summary>
        /// 用户类型: 1-普通注册用户 | 2-分销员用户 | 3-经销商用户 | 4-厂商用户 | 5-平台用户
        /// </summary>
        [Column("type")]
        public DrpUserType Type { get; set; }

        /// <summary>
        /// 用户二级类型  1-普通注册用户 | 2-分销员用户 | 3-经销商用户 | 4-厂商用户 | 5-平台用户 | 6-服务商 | 7-员工 | 8-私定官
        /// </summary>
        [Column("sec_type")]
        public DrpUserType SecType { get; set; }

        /// <summary>
        /// 用户等级：0-无 | 1-一级 | 2-二级
        /// </summary>
        [Column("level")]
        public int Level { get;set; }

        /// <summary>
        /// 用户真实信息
        /// </summary>
        [Column("real_name")]
        public string RealName { get; set; }

        /// <summary>
        /// 用户昵称
        /// </summary>
        [Column("name")]
        public string Name { get; set; }

        /// <summary>
        /// 用户身份证
        /// </summary>
        [Column("id_nbr")]
        public string IdNbr { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        [Column("mobile")]
        public string Mobile { get; set; }

        /// <summary>
        /// 状态 1 正常
        /// </summary>
        [Column("status")]
        public int Status { get; set; }

        /// <summary>
        /// 0 无意义 1 员工分享官
        /// </summary>
        [Column("exprot_type")]
        public int ExportType { get; set; }

    }
}
