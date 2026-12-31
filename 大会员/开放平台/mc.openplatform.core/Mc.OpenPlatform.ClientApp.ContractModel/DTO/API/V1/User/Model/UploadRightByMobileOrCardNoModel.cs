using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User.Model
{
    /// <summary>
    /// 通过手机号或会员卡号发放记录返回
    /// </summary>
    public class UploadRightByMobileOrCardNoModel
    {
        /// <summary>
        /// 是否处理成功【True:处理成功，False:处理失败】
        /// </summary>
        public bool IsDispose { get; set; }

        /// <summary>
        /// 描述【处理失败原因】
        /// </summary>
        public string Msg { get; set; }
    }
}
