using Mc.Mall.Enum;
using System;

namespace Mc.ClientUser.Service.ContractModel.Areas.UserAuth
{
    public class UserAuthRequest : RequestModel
    {
    }

    public class UserInfoResponse : ResponseModel<UserInfo> { }

    public class UserInfo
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
        public GenderType Gender { get; set; }

        /// <summary>
        ///手机（登录账号）
        /// </summary>
        public string Mobile
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_Mobile) && _Mobile.StartsWith("Phone"))
                {
                    return "";
                }

                return _Mobile;
            }

            set { _Mobile = value; }
        }
        /// <summary>
        ///手机号
        /// </summary>
        private string _Mobile { get; set; }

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
        public string Address { get; set; }

        ///// <summary>
        ///// 会员卡类型ID
        ///// </summary>
        public long? CardTypeID { get; set; }

        /// <summary>
        /// 卡号 （会员卡卡号）
        /// </summary>
        public string CardNo { get; set; }
    }
}