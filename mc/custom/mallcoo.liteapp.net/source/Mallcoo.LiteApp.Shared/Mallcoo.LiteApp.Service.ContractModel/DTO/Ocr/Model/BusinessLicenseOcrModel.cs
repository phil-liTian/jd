using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO
{ 
    public class BusinessLicenseOcrModel
    {
        /// <summary>
        /// 注册号
        /// </summary>
        public string RegNum { get; set; }

        /// <summary>
        /// 编号
        /// </summary>
        public string Serial { get; set; }

        /// <summary>
        /// 法定代表人姓名
        /// </summary>
        public string LegalRepresentative { get; set; }

        /// <summary>
        /// 企业名称
        /// </summary>
        public string EnterpriseName { get; set; }

        /// <summary>
        /// 组成形式
        /// </summary>
        public string TypeOfOrganization { get; set; }

        /// <summary>
        /// 经营场所/企业住所
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 公司类型
        /// </summary>
        public string TypeOfEnterprise { get; set; }

        /// <summary>
        /// 经营范围
        /// </summary>
        public string BusinessScope { get; set; }

        /// <summary>
        /// 注册资本
        /// </summary>
        public string RegisteredCapital { get; set; }

        /// <summary>
        /// 实收资本
        /// </summary>
        public string PaidInCapital { get; set; }

        /// <summary>
        /// 营业期限
        /// </summary>
        public string ValidPeriod { get; set; }

        /// <summary>
        /// 注册日期/成立日期
        /// </summary>
        public string RegisteredDate { get; set; }
    }
}
