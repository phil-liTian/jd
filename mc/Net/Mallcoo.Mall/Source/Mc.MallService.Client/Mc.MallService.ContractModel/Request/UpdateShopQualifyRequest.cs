using Mc.MallService.ContractModel.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.ContractModel.Request
{
    /// <summary>
    /// 更新商场信息请求参数
    /// </summary>
    [DataContract]
    public class UpdateShopQualifyRequest : BaseRequest
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        [DataMember(Name = "mallId")]
        public long MallID { get; set; }

        /// <summary>
        /// 商家ID
        /// </summary>
        [DataMember(Name = "shopId")]
        public long ShopId { get; set; }

        /// <summary>
        /// 企业信息
        /// </summary>
        [DataMember(Name = "companyInfomation")]
        public ShopQualifyDTO CompanyInfomation { get; set; }

        /// <summary>
        /// 企业信息
        /// </summary>
        [DataMember(Name = "bankInformation")]
        public ShopBankDTO BankInformation { get; set; }

        /// <summary>
        /// 商场地址
        /// </summary>
        [DataMember(Name = "address")]
        public string Address { get; set; }

    }
}
