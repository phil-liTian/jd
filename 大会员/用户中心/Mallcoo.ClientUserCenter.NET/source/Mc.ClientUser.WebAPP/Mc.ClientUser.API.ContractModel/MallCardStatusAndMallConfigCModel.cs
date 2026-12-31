using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    public class MallCardStatusAndMallConfigCModel
    {
        /// <summary>
        /// 会员卡状态
        /// </summary>
        public bool IsMember { get; set; }
        /// <summary>
        /// 是否曾经存在联名会员卡
        /// </summary>
        public bool OnceExistISVMember { get; set; }
        /// <summary>
        /// 联名会员卡状态是否正常
        /// </summary>
        public bool IsISVMemberNormal { get; set; }
        /// <summary>
        /// CRM支持的平台方
        /// </summary>
        public List<SNSType> CRMSNSTypeList { get; set; }
    }


    public class GetMallConfigAndMallCardStatusResponse : ResponseModel<MallCardStatusAndMallConfigCModel>
    {
    }
}
