
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ContractModel
{
    /// <summary>
    /// 用户
    /// </summary>
    public class UserCModel
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 真实姓名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 头像
        /// </summary>
        public string Avatar { get; set; }

        /// <summary>
        /// 证件号
        /// </summary>
        public string IDNum { get; set; }

        /// <summary>
        /// Gender
        /// </summary>
        public int Gender { get; set; }

        /// <summary>
        ///手机（登录账号）
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 猫酷账号
        /// </summary>
        public long MallcooNo { get; set; }

        /// <summary>
        /// 生日
        /// </summary>
        public DateTime? Birthday { get; set; }

        /// <summary>
        /// 通讯地址
        /// </summary>
        public string Adress { get; set; }

        /// <summary>
        ///注册时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 数据来源
        /// </summary>
        public int Source { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// 用户类型
        /// </summary>
        public int UserType { get; set; }

        /// <summary>
        /// 创建时间的微秒(用于统计)
        /// </summary>
        public long MillisecondsTime { get; set; }

        /// <summary>
        /// 商场id
        /// </summary>
        public long? MallID { get; set; }
        /// <summary>
        /// Token
        /// </summary>
        public string Token { get; set; }
        public string Pwd { get; set; }
    }
}
