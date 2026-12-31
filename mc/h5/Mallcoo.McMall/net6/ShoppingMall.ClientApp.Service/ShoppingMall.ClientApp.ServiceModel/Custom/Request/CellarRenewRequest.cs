using Raven.Rpc.IContractModel;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 酒窖续费接口
    /// </summary>
    public class CellarRenewRequest : RequestModel
    {
        /// <summary>
        /// 酒窖ID
        /// </summary>
        public long CellarID { get; set; }

        /// <summary>
        /// 续费类型 1 一个月  12 一年
        /// </summary>
        public CellarRenewTypeEnum RenewType { get; set; }

        /// <summary>
        /// 构造
        /// </summary>
        public CellarRenewRequest()
        {
            RenewType = CellarRenewTypeEnum.OneYear;
        }
    }
}
