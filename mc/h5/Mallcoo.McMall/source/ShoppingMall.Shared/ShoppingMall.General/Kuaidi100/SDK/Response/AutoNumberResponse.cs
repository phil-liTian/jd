using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General.Kuaidi100.SDK.Response
{
    /// <summary>
    /// 单号智能识别 
    /// </summary>
    public class AutoNumberResponse: IResponse
    {

        /// <summary>
        /// 快递公司编号
        /// </summary>
        public string ComCode { get; set; }

        /// <summary>
        /// 快递公司名称
        /// </summary>
        public string Name { get; set; }
    }
}
