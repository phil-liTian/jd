using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.ClientApp.General
{
    /// <summary>
    /// js日志上传 入参DTO
    /// </summary>
    public class JsLogAddRequest : BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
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
