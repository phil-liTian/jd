using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Models
{
    public class UserMergeCModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// Mobile
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 登陆Token
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        ///项目类型
        /// </summary>
        public long ProjectType { get; set; }

        /// <summary>
        /// 注册成功返回的积分
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 合并的用户是否有会员卡
        /// </summary>
        public bool MergeUserHasMallCard { get; set; }
    }

    public class UserMergeResponse : ResponseModel<UserMergeCModel>
    {

    }


    public class UserMergeRequest : Mc.ClientUser.Service.ContractModel.RequestModel, ISearchKey
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// UserID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// Mobile
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// WeChatOpenID
        /// </summary>
        public string WeChatOpenID { get; set; }
        /// <summary>
        /// WeChatMiniProgramOpenID
        /// </summary>
        public string WeChatMiniProgramOpenID { get; set; }
        /// <summary>
        /// SNS网站类别
        /// </summary>
        public Mc.Mall.Enum.SNSType SNSType { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0},mobile:{1}", MallID.ToString(), Mobile);
        }
    }
}