using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Park
{
    /// <summary>
    /// 获取用户绑定的车牌列表
    /// </summary>
    public class GetUserBindCarListParam : BaseParam, ISearchKey
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 猫酷卡号
        /// </summary>
        public string MallCardNo { get; set; }

        ///// <summary>
        ///// 车牌号
        ///// </summary>
        //public string PlateNo { get; set; }

        public string GetSearchKey()
        {
            return $"GetUserBindCarListParam_{Mobile ?? MallCardNo}";
        }
    }
}
