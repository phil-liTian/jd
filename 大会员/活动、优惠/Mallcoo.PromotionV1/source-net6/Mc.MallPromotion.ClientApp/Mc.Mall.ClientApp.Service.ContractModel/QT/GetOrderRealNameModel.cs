using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    public class GetOrderRealNameResponse : ResponseModel<GetOrderRealNameModel> { }
    public class GetOrderRealNameModel
    {
        /// <summary>
        /// 真实姓名
        /// </summary>
        public string RealName { get; set; }
        /// <summary>
        /// 证号
        /// </summary>
        public string IDCard { get; set; }
    }
}
