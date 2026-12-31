using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.YJHJ
{
    /// <summary>
    /// 配置信息查询
    /// </summary>
    public class GetPromotionConfigRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }


}
