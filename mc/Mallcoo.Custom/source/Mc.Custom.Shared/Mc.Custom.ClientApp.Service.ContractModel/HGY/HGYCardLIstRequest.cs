using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HGY
{
    /// <summary>
    /// 花果园会员卡类别请求参数模型
    /// </summary>
    public class HGYCardLIstRequest: BaseRequest
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long mallId { get; set; }
        public override string verify()
        {
            if (mallId <= 0)
            {
                return "商场id不能为空";
            }
            return base.verify();
        }
    }
}
