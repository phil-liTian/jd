using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Service.ContractModel
{
    /// <summary>
    /// 云闪付会员卡Model
    /// </summary>
    public class YunShanFuCardCModel
    {
        
    }

    #region LoginAliPayMini
    /// <summary>
    /// 云闪付小程序用户登录
    /// </summary>
    public class YunShanFuMiniUserLoginCModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 登陆Token
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        ///项目类型
        /// </summary>
        public long ProjectType { get; set; }

        /// <summary>
        /// 手机号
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

    }
    public class LoginYunShanFuMiniRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 小程序OpenID
        /// </summary>
        public string MiniOpenID { get; set; }
        /// <summary>
        /// 授权的令牌
        /// </summary>
        public string AccessToken { get; set; }
        /// <summary>
        ///轻UID
        /// </summary>
        public string LightUID { get; set; }
        /// <summary>
        /// IP地址
        /// </summary>
        public string IP { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0},miniopenid:{1},accesstoken:{2}", MallID.ToString(), MiniOpenID,AccessToken);
        }
    }

    public class LoginYunShanFuMiniResponse : ResponseModel<YunShanFuMiniUserLoginCModel>
    { 
        
    }
    #endregion

    #region YunShanFuCardNotify
    public class YunShanFuCardNotifyRequest : RequestModel, ISearchKey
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
        /// 动作：1，新增；2修改;3 删除
        /// </summary>
        public int Act { get; set; }
        /// <summary>
        /// 用户授权token
        /// </summary>
        public string AuthToken { get; set; }
        /// <summary>
        /// 第三方平台用户ID
        /// </summary>
        public string OpenID { get; set; }
        /// <summary>
        /// 第三方平台用户ID-(删除会员卡操作时需要，不可以删除这个OpenID关联的卡)
        /// </summary>
        public string NotDelOpenID { get; set; }
        /// <summary>
        /// 平台类型
        /// </summary>
        public SNSType SNSType { get; set; }
        /// <summary>
        /// 变更积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 外部单号
        /// </summary>
        public string RefID { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }
    #endregion


    /// <summary>
    /// 支付宝用户取消授权通知
    /// </summary>
    public class YunshanfuUserAuthCancelNotifyRequest : RequestModel
    {
        /// <summary>
        /// 猫酷商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场云闪付应用ID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 云闪付用户ID
        /// </summary>
        public string OpenID { get; set; }

        /// <summary>
        /// 云闪付通知ID
        /// </summary>
        public string NotifyID { get; set; }

        /// <summary>
        /// 云闪付通知时间
        /// </summary>
        public DateTime NotifyTime { get; set; }

        /// <summary>
        /// 云闪付用户取消授权时间
        /// </summary>
        public DateTime CancelTime { get; set; }
    }
    
}
