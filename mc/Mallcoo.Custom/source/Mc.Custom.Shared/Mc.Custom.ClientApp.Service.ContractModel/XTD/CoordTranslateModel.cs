using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
   /// <summary>
   /// 坐标转化
   /// </summary>
    public  class CoordTranslateModel
    {
        /// <summary>
        /// 状态
        /// </summary>
        public long status { get; set; }
        /// <summary>
        /// 返回内容
        /// </summary>
        public string message { get; set; }
        public List<locationsItem> locations { get; set; }
    }
    /// <summary>
    /// item
    /// </summary>
    public class locationsItem {
        public double lng { get; set; }
        public double lat { get; set; }

    }
}
