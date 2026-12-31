using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User.Model
{
    /// <summary>
    /// 通过开放平台用户ID
    /// </summary>
    public class UploadRightByOpenUserIDModel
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
