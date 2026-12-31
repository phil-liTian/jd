using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.TGL
{
   public  class CheckSurveyRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        public long SAID { get; set; }
        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID},said:{SAID}";
        }
    }


    public class SendRewardRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public string OpenID { get; set; }
        /// <summary>
        /// 第三方问卷ID
        /// </summary>
        public string SurveyID { get; set; }
        /// <summary>
        /// 返回状态
        /// </summary>
        public string ResultCode { get; set; }
        /// <summary>
        /// 签名
        /// </summary>
        public string Signature { get; set; }
        /// <summary>
        /// 提交时间
        /// </summary>
        public string Timestamp { get; set; }
        public string GetSearchKey()
        {
            return $"mid:{MallID},openid:{OpenID},surveyid:{SurveyID}";
        }
    }
}
