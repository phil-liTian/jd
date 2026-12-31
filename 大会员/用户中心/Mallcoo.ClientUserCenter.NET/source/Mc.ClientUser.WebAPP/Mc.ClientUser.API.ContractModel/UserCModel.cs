using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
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
        /// Gender
        /// </summary>
        //public int Gender { get; set; }

        /// <summary>
        ///手机（登录账号）
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 数据来源
        /// </summary>
        public int Source { get; set; }

        /// <summary>
        /// 商场id
        /// </summary>
        public long? MallID { get; set; }

        /// <summary>
        /// 是否有密码
        /// </summary>
        public bool IsHadPwd { get; set; }

        /// <summary>
        /// 是否有密码
        /// </summary>
        public bool IsHasPwdUser { get; set; }

    }

    #region Get
    public class UserGetResponse : ResponseModel<UserCModel>
    {

    }
    #endregion

    public class UserPostRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 真实姓名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        [SanitizeHtml("昵称不能包含非法字符")]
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
        //public int Gender { get; set; }

        /// <summary>
        ///手机（登录账号）
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 短信验证码
        /// </summary>
        public string VCode { get; set; }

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
        /// 创建时间的微秒(用于统计)
        /// </summary>
        public long MillisecondsTime { get; set; }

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

        /// <summary>
        /// 是否可以设置密码
        /// </summary>
        public bool IsHavePwd { get; set; }

        #region 微信用户使用字段
        /// <summary>
        /// 用户OpenID
        /// </summary>
        public string OpenID { get; set; }
        /// <summary>
        /// AppID
        /// </summary>
        public string AppID { get; set; }
        /// <summary>
        /// SNSType
        /// </summary>
        public SNSType SNSType { get; set; }
        #endregion

        public DataSource DataSource { get; set; }

        #region 图形验证码
        /// <summary>
        /// 图形验 Keyword
        /// </summary>
        public string Keyword { get; set; }

        /// <summary>
        /// 登录、注册、完善手机等
        /// </summary>
        public MobileType Scene { get; set; }

        /// <summary>
        /// 类型，短信：1,图形：2
        /// </summary>
        public int GraphicType { get; set; }

        /// <summary>
        /// 图形验证码
        /// </summary>
        public string GraphicVCode { get; set; }
        #endregion

        #region 业务来源
        /// <summary>
        /// 业务来源ID{开放平台：1}
        /// </summary>
        public int BusinessSourceID { get; set; }
        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string BusinessSourceData { get; set; }
        #endregion

        public string GetSearchKey()
        {
            return string.Format("mid:{0},mobile:{1}", MallID.ToString(), Mobile);
        }
    }


    public class InfoCModel
    {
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
        ///手机（登录账号）
        /// </summary>
        public string Mobile { get; set; }
         
        /// <summary>
        /// 是否使用第三方会员卡
        /// </summary>
        public bool IsThirdCRM { get; set; }

        /// <summary>
        /// 微信是否默认生成用户
        /// </summary>
        public bool IsWXCreatUser { get; set; }

        /// <summary>
        /// 是否有登录密码
        /// </summary>
        public bool IsHasPwd { get; set; }

        /// <summary>
        /// 是否允许更换手机号
        /// </summary>
        public bool IsAllowChangeMobile { get; set; }

        /// <summary>
        /// 是否允许更换账号
        /// </summary>
        public bool IsChangeAccount { get; set; }
    }

    #region Get
    public class InfoGetResponse : ResponseModel<InfoCModel>
    {

    }
    #endregion
}
