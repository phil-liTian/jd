using Mc.OpenPlatform.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User
{
    /// <summary>
    /// [根据手机号+验证码获取积分明细接口]参数
    /// </summary>
    public class GetScoreRecordByMobileParam : BaseParam
    {
        public string Mobile { get; set; }
        /// <summary>
        /// 是否需要验证码
        /// </summary>
        public bool CheckVCode { get; set; } = true;
        /// <summary>
        /// 验证码
        /// </summary>
        public string VCode { get; set; }
        ///// <summary>
        ///// 短信类型
        ///// </summary>
        //public SMSType SMSType { get; set; } = SMSType.CheckScoreRecord;

        public int PageIndex { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }
}
