using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Service.ContractModel
{
   
    #region  NewUserSNSInfoCModel
    /// <summary>
    /// 
    /// </summary>
    public class NewUserSNSInfoCModel
    {
        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 各个授权SNS的唯一标识(OpenID)
        /// </summary>
        public string OauthID { get; set; }
        /// <summary>
        /// 公众账号ID
        /// </summary>
        public string APPID { get; set; }
        /// <summary>
        /// SNS的类别
        /// </summary>
        public SNSType SNSEnum { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// UserSNSInfo子级关系集合
        /// </summary>
        public List<UserSNSInfoSubDataCModel> SubInfoList { get; set; }

    }

    /// <summary>
    /// UserSNSInfo子级关系
    /// </summary>
    public class UserSNSInfoSubDataCModel
    {
        /// <summary>
        /// OpenID
        /// </summary>
        public string OpenID { get; set; }
        /// <summary>
        /// 小程序openid
        /// </summary>
        public string MiniOpenID { get; set; }
        /// <summary>
        /// 商场MallID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// AppID
        /// </summary>
        public string AppID { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }

    #endregion

    #region GetNewUserSNSInfo
    public class GetNewUserSNSInfoRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// SNS网站类型
        /// </summary>
        public SNSType SNSType { get; set; }
    }

    public class GetNewUserSNSInfoResponse : ResponseModel<List<NewUserSNSInfoCModel>>
    {

    }
    #endregion

    #region 根据抖音openID查询抖音来客的用户信息
    public class GetDouyinLaikeUserInfoRequest : RequestModel
    {
        /// <summary>
        /// 品牌ID
        /// </summary>
        public string AccountID { get; set; }
        /// <summary>
        /// 抖音OpenID
        /// </summary>
        public string OpenID { get; set; }
    }

    public class GetDouyinLaikeUserInfoResponse : ResponseModel<DouyinLaikeUserInfo>
    {

    }

    public class DouyinLaikeUserInfo
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 用户会员业务池ID
        /// </summary>
        public long UserBusinessID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 配置类型 1表示集团层 2表示商场层
        /// </summary>
        public int ConfigType { get; set; }

    }
    #endregion

    #region unbind usersnsinfo
    public class UnBindUserSNSInfoRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// SNS网站类型
        /// </summary>
        public SNSType SNSType { get; set; }
    }

    #endregion
}
