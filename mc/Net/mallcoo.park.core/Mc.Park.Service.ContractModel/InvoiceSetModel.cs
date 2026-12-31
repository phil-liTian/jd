using Mc.Park.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class InvoiceSetModel
    {
        public InvoiceType InvoiceType { get; set; }

        public long IsParkInvoice { get; set; }
    }

    public class GetInvoiceSetRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}";
        }
    }

    public class GetInvoiceSetResponse : ResponseModel<InvoiceSetModel>
    {

    }
}
