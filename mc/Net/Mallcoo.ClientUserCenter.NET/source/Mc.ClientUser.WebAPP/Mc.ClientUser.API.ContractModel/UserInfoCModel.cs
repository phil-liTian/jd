using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    public class UserInfoCModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        ///手机（登录账号）
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 头像
        /// </summary>
        public string Avatar { get; set; }
        /// <summary>
        /// 猫酷账号
        /// </summary>
        public long MallcooNo { get; set; }
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 原始密码
        /// </summary>
        public string OldPwd { get; set; }
        /// <summary>
        ///新密码
        /// </summary>
        public string NewPwd { get; set; }
        #region 微信用户使用字段
        /// <summary>
        /// 用户OpenID
        /// </summary>
        public string OpenID { get; set; }
        #endregion

        /// <summary>
        /// 用户字段信息
        /// </summary>
        public string mcSetting { get; set; }

    }
    
    public class UserInfoPostRequest : RequestModel,ISearchKey
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        ///手机（登录账号）
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 头像
        /// </summary>
        public string Avatar { get; set; }
        /// <summary>
        /// 猫酷账号
        /// </summary>
        public long MallcooNo { get; set; }
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 原始密码
        /// </summary>
        public string OldPwd { get; set; }
        /// <summary>
        ///新密码
        /// </summary>
        public string NewPwd { get; set; }
        #region 第三那方平台（微信、支付宝）用户使用字段
        /// <summary>
        /// 用户OpenID
        /// </summary>
        public string OauthID { get; set; }
        /// <summary>
        /// 平台类型
        /// </summary>
        public SNSType SNSType { get; set; }
        #endregion

        /// <summary>
        /// 用户字段信息
        /// </summary>
        public string mcSetting { get; set; }

        /// <summary>
        /// 数据来源
        /// </summary>
        public DataSource DataSource { get; set; }
        public string GetSearchKey()
        {
            return string.Format("mid:{0},mobile:{1}", MallID.ToString(), Mobile);
        }
    }
}
