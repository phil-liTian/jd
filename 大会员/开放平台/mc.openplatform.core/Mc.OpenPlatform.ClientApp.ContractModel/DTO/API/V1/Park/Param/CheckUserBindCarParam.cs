using Raven.Rpc.IContractModel;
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
    public class CheckUserBindCarParam : BaseParam, ISearchKey
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }

        public string GetSearchKey()
        {
            return $"CheckUserBindCarParam_{Mobile}_{PlateNo}";
        }
    }
}
