using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Service.ContractModel
{
    #region 微信关注

   
    public class WxSubRequest: RequestModel
    {
        /// <summary>
        /// 用户是否订阅该公众号标识，值为0时，代表此用户没有关注该公众号，拉取不到其余信息。
        /// </summary>
        public int Subscribe { get; set; }
        public string Openid { get; set; }
        public string NickName { get; set; }
        public GenderType Sex { get; set; }
        public string Language { get; set; }
        public string City { get; set; }
        public string Province { get; set; }
        public string Country { get; set; }
        public string Headimgurl { get; set; }
        public long Subscribe_time { get; set; }
        public string Unionid { get; set; }
        public string Remark { get; set; }
        public int Groupid { get; set; }
        public long MallID { get; set; }
    }
    #endregion

    #region 取消关注
    public class CancleWxSubRequest : RequestModel
    {
        public long MallID { get; set; }
        public string Openid { get; set; }
    }
    #endregion


    #region 查询微信用户信息
    public class WxUserInfoModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
       /// <summary>
       /// 是否关注
       /// </summary>

        public bool ISSubscribe { get; set; }
        /// <summary>
        /// OPenID
        /// </summary>
        public string Openid { get; set; }
        /// <summary>
        /// 微信昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 微信性别
        /// </summary>
        public GenderType Sex { get; set; }
        /// <summary>
        /// 订阅时间
        /// </summary>
        public DateTime? Subscribe_time { get; set; }
        /// <summary>
        /// 取消订阅时间
        /// </summary>
        public DateTime? CancleSubscribe_time { get; set; }
        /// <summary>
        /// 第三方托管平台唯一ID
        /// </summary>
        public string Unionid { get; set; }
    }
    public class GetWxUserInfoRequest:RequestModel
    {
        public long MallID { get; set; }
        public long UserID { get; set; }
        public string OpenID { get; set; }
    }

    public class GetWxUserInfoResponse : ResponseModel<WxUserInfoModel>
    { }

    #endregion

    #region GroupLoginWX
    public class GroupLoginWXRequest : RequestModel,ISearchKey
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// OauthID(OpenID)
        /// </summary>
        public string OauthID { get; set; }
        /// <summary>
        /// 关联用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 是否关注
        /// </summary>
        public bool IsSubscribe { get; set; }
        /// <summary>
        /// AppID
        /// </summary>
        public string AppID { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0},uid:{1}", MallID.ToString(), UserID.ToString());
        }
    }
    #endregion

    #region  UserSNSInfoCModel
    /// <summary>
    /// 
    /// </summary>
    public class UserSNSInfoCModel
    {
        /// <summary>
        ///所在商城ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户id
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// openID
        /// </summary>
        public string OpenID { get; set; }
        /// <summary>
        /// 微信小程序
        /// </summary>
        public String WxMiniOpenID { get; set; }

        /// <summary>
        /// 微信公众账号ID（含义和WeixinID一下，标准版使用）
        /// </summary>
        public string APPID { get; set; }

        /// <summary>
        /// SNS的类别
        /// </summary>
        public SNSType SNSEnum { get; set; }
        /// <summary>
        /// 微信小程序AppID
        /// </summary>
        public String WxMiniAppID { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class GetUserSNSInfoResponse : ResponseModel<UserSNSInfoCModel>
    {

    }

    /// <summary>
    /// 
    /// </summary>
    public class GetUserSNSInfoRequest : RequestModel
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
        public SNSType? SNSType { get; set; }
        /// <summary>
        /// openid
        /// </summary>
        public string OpenID { get; set; }
        /// <summary>
        /// 查询MiniOpenID是否倒序
        /// </summary>
        public bool IsSelDescMiniOpenID { get; set; }
    }
    /// <summary>
    /// 批量获取SNS用户信息
    /// </summary>
    public class GetBatchUserSNSInfoResponse : ResponseModel<List<UserSNSInfoCModel>>
    {

    }

    /// <summary>
    /// 批量获取SNS用户信息Request
    /// </summary>
    public class GetBatchUserSNSInfoRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID集合
        /// </summary>
        public List<long> UserIDList { get; set; }
        /// <summary>
        /// SNS网站类型
        /// </summary>
        public SNSType? SNSType { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status? Status { get; set; }
    }

    #endregion

    #region
    /// <summary>
    /// 查询用户多商场SNS用户信息
    /// </summary>
    public class GetUserSNSInfoByMallIDRequest :RequestModel{
        /// <summary>
        /// 商场ID
        /// </summary>
        public List<long> MallIDList { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// SNS网站类型
        /// </summary>
        public SNSType? SNSType { get; set; }
    }
    public class GetUserSNSInfoByMallIDResponse : ResponseModel<List<UserSNSInfoCModel>> {

    }
    #endregion
}
