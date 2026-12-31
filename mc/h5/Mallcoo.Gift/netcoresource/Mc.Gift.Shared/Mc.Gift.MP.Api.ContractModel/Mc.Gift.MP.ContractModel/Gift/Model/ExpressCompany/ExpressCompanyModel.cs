using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Model.ExpressCompany
{
    public  class ExpressCompanyModel
    {
        public string ID { get; set; }

        /// <summary>
        /// 快递公司编号
        /// </summary>
        public string CompanyCode { get; set; }

        /// <summary>
        /// 快递公司名称
        /// </summary>
        public string CompanyName { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }
    }
}
