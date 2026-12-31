using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Activity
{
    public class CFDYCMemberRequest : BusinessSourceModel
    {
        /// <summary>
        /// 会员卡字段
        /// </summary>
        public string McSetting { get; set; }
        public long MallID { get; set; }
        public string Mobile { get; set; }
        public string OauthID { get; set; }
    }
}
