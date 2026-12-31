using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    public class UserRegisterAndLoginCModel
    {
    }

    public class UserRegisterAndLoginRequest : RequestModel, ISearchKey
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
        /// WeChatOpenID
        /// </summary>
        public string WeChatOpenID { get; set; }
        /// <summary>
        /// WeChatMiniProgramOpenID
        /// </summary>
        public string WeChatMiniProgramOpenID { get; set; }
        /// <summary>
        /// 第三方平台类型
        /// </summary>
        public Mall.Enum.SNSType SNSType { get; set; }
        public string GetSearchKey()
        {
            return string.Format("mid:{0},mobile:{1},wxopenid:{2},wxminiopenid:{3}", MallID.ToString(), Mobile, WeChatOpenID, WeChatMiniProgramOpenID);
        }
    }
}
