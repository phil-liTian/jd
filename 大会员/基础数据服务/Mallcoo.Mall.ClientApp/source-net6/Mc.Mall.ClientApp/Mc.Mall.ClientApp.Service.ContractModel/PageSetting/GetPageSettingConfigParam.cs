using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel.PageSetting
{
    /// <summary>
    /// 获取h5页面配置接口入参DTO
    /// </summary>
    public class GetPageSettingConfigParam : RequestModel
    {
        /// <summary>
        /// 业务标识（传了则返回该业务的配置，不传则返回所有业务的配置）【选填】
        /// </summary>
        public string AppID { get; set; }
    }
}
