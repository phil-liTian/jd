using Raven.Rpc.IContractModel;
using System.Collections.Generic;

namespace Mc.Custom.ClientApp.Service.ContractModel.TGL
{
    /// <summary>
    /// 前滩太古里 j积分规则
    /// </summary>
    public class TGLBonusConfigRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }

    }

    /// <summary>
    /// 
    /// </summary>
    public class TGLBonusConfigModel
    {

        /// <summary>
        /// 扫码积分协议
        /// </summary>
        public string ScanBonus { get; set; }

        /// <summary>
        /// 拍照积分协议
        /// </summary>
        public string PhotoBonus { get; set; }
    }


}
