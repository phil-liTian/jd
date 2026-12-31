using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.ClientApp.Service.ContractModel
{
    public class TaxCompanyListRequest : RequestModel {
        /// <summary>
        /// 纳税公司名称
        /// </summary>
        public string TName { get; set; }
    }

    public class TaxCompanyListResponse : ResponseModel<List<TaxCompanyModel>>
    {

    }

    public class TaxCompanyModel {
        /// <summary>
        /// id唯一标识
        /// </summary>
        public string KeyNo { get; set; }

        /// <summary>
        /// 公司名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 纳税人识别号
        /// </summary>
        public string CreditCode { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 电话
        /// </summary>
        public string ContactNumber { get; set; }
    }


}
