using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User
{
    /// <summary>
    /// [根据卡号获取会员接口]参数
    /// </summary>
    public class CheckIsDevTransParam : BaseParam
    {   /// <summary>
        /// 会员卡号（与手机号二选一）
        /// </summary>
        public string MallCardNo { get; set; }

        /// <summary>
        /// 手机号（与会员卡号二选一）
        /// </summary>
        public string Mobile { get; set; }
    }
}
