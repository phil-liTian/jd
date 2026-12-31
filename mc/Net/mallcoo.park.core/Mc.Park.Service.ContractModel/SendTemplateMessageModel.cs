using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class SendTemplateMessageModel
    {

    }

    public class SendTemplateMessageRequest : RequestModel,ISearchKey
    {
        public long mid { get; set; }

        public long uid { get; set; }

        public string parkFeeInfo { get; set; }

        public string GetSearchKey()
        {
            return $"{mid}";
        }
    }

    public class SendTemplateMessageResponse : ResponseModel
    {

    }
}
