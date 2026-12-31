using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel
{
    /// <summary>
    /// 获取默认的通用码接口
    /// 要求：当前商场有小程序，当前商场只有一个小程序
    /// </summary>
    public class GetDefaultCommonCodeRequest : RequestModel, ISearchKey
    {
        public long MallId { get; set; }

        public string Url { get; set; }

        public string GetSearchKey()
        {
            return MallId.ToString();
        }
    }
}
