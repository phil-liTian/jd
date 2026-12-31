using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp.Log
{
    public class SaveParam : LappBaseParam
    {
        /// <summary>
        /// 错误信息
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 错误页面的完整地址
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 错误行数
        /// </summary>
        public int LineNumber { get; set; }

        /// <summary>
        /// 错误列数
        /// </summary>
        public int ColumnNumber { get; set; }
    }
}
