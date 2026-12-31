using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.ContractModel
{
    /// <summary>
    /// 
    /// </summary>
    public class CheckUserByMobileCModel
    {
        /// <summary>
        /// 是否已存在手机号
        /// </summary>
        public bool IsMobileHas { get; set; }
        /// <summary>
        /// 手机号是否已绑定过微信
        /// </summary>
        public bool IsBindISV { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class CheckUserByMobileCModelRequest : RequestModel,ISearchKey
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        #region 第三方平台用户ID
        /// <summary>
        /// OauthID(OpenID)
        /// </summary>
        public string OauthID { get; set; }
        /// <summary>
        /// 平台类型
        /// </summary>
        public SNSType SNSType { get; set; }
        #endregion
        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }

    public class CheckUserByMobileCModelResponse : ResponseModel<CheckUserByMobileCModel>
    {

    }
}
