using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    public class LoginForThirdCModel
    {
    }

    public class LoginForThirdRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 手机号码
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// OpenID
        /// </summary>
        public string OpenID { get; set; }
        /// <summary>
        /// UserID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 第三方平台类型
        /// </summary>
        public Mall.Enum.SNSType SNSType { get; set; }
        /// <summary>
        /// 短信验证码
        /// </summary>
        public string VCode { get; set; }
        /// <summary>
        /// 短信验证码类型
        /// </summary>
        public ClientUser.Enum.SMSType SMSType { get; set; }

        #region 图形验证码
        /// <summary>
        /// 图形验 Keyword
        /// </summary>
        public string Keyword { get; set; }

        /// <summary>
        /// 登录、注册、完善手机等
        /// </summary>
        public Mall.Enum.MobileType Scene { get; set; }

        /// <summary>
        /// 类型，短信：1,图形：2
        /// </summary>
        public int GraphicType { get; set; }

        /// <summary>
        /// 图形验证码
        /// </summary>
        public string GraphicVCode { get; set; }

        #endregion

        public string GetSearchKey()
        {
            return string.Format("mid:{0},mobile:{1},wxopenid:{2},userid:{3}", MallID.ToString(), Mobile, OpenID,UserID.ToString());
        }
    }
}
