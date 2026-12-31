using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Park
{
    /// <summary>
    /// 检查用户绑定的车牌
    /// </summary>
    public class CheckUserBindCarModel
    {
        /// <summary>
        /// 是否绑定
        /// </summary>
        public bool IsBind { get; set; }
    }
}
