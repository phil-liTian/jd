using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.BI.Param
{
    /// <summary>
    /// 
    /// </summary>
    public class ShopDataImportParam : BaseParam
    {
        /// <summary>
        /// 事件数据（Json结构数据）
        /// </summary>
        public string ShopData { get; set; }

    }
}
