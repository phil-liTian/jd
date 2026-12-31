using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HL
{

    #region 恒隆会员 生日信息
    /// <summary>
    /// 
    /// </summary>
    public class GetMemberBirthdayResponse : ResponseModel<GetMemberBirthdayModel> { 


    }
    /// <summary>
    /// </summary>
    public class GetMemberBirthdayModel
    {
        public string MessageTitle { get; set; }
        public string MessageContent { get; set; }
        public string ConfirmText { get; set; }
    }
    
    #endregion



}