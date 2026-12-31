using Mallcoo.Lib.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    /// <summary>
    /// 用户
    /// </summary>
    public class UserResponse
    {
        /// <summary>
        /// 获取用户信息
        /// </summary>
        public UserSModel GetUser { get; set; }

        /// <summary>
        /// 会员积分
        /// </summary>
        public decimal Bonus { get; set; }

        /// <summary>
        /// 会员返回信息
        /// </summary>
        public string MallCardMessage { get; set; }
    }

    public class UserSModel
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///姓名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        ///头像
        /// </summary>
        public string Avatar { get; set; }

        /// <summary>
        ///身份证号
        /// </summary>
        public string IDNum { get; set; }
        
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status;
    }
}
