using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User
{
    public class ChangeUserRiskParam
    {
        /// <summary>
        ///  第三方CRM关联ID
        /// </summary>
        public string RefID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 风险类型 1：黑名单，2：白名单
        /// </summary>
        public int RiskType { get; set; }
    }
}
