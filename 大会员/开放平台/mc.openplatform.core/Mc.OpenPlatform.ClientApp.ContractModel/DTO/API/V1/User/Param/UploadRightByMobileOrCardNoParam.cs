using Mc.MemberPro.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User.Param
{
    /// <summary>
    /// 通过手机号或会员卡号付费会员权益发放记录接口入参
    /// </summary>
    public class UploadRightByMobileOrCardNoParam : BaseParam
    {
        /// <summary>
        /// 事物ID【必填】
        /// </summary>
        public string TransID { get; set; }
        
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string MallCardNo { get; set; }

        /// <summary>
        /// 权益ID【必填】
        /// </summary>
        public long PrivilegeID { get; set; }

        /// <summary>
        /// 发放渠道【必填】
        /// </summary>
        public PrivilegeGrantChannel GrantChannel { get; set; }

        /// <summary>
        /// 权益发放类型【必填】
        /// </summary>
        public PrivilegeGrantType GrantType { get; set; }

        /// <summary>
        /// 权益发放详情描述【选填】
        /// </summary>
        public string GrantContent { get; set; }

        /// <summary>
        /// 本次发放权益对应优惠价值【选填】
        /// </summary>
        public double Cost { get; set; }

        /// <summary>
        /// 权益发放时间【必填】
        /// </summary>
        public DateTime GrantTime { get; set; }

    }

}
