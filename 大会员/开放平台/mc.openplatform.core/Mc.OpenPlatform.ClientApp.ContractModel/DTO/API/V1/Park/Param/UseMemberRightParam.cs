using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Park.Param
{
    public class UseMemberRightParam
    {
        /// <summary>
        /// 权益ID
        /// </summary>
        public string RightID { get; set; }

        /// <summary>
        /// 会员卡卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 会员手机号
        /// </summary>
        public string Mobile { get; set; }
    }

    public class UseDzMemberRightParam
    {
        /// <summary>
        /// 权益ID
        /// </summary>
        public string RightID { get; set; }

        /// <summary>
        /// 会员卡卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 会员手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 第三方车场编码
        /// </summary>
        public string ParkCode { get; set; }
    }
}
