using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Mp.Console.ActivityConsole
{

    /// <summary>
    /// 要导出数据
    /// </summary>
    public class ExportActivityModel
    {
        /// <summary>
        /// 商场
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 券ID
        /// </summary>
        public long CVID { get; set; }
        /// <summary>
        /// 活动ID
        /// </summary>
        public long ThirdPartyID { get; set; }

        
    }
}
