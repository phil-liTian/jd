using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.BatchCustom.Request
{
    /// <summary>
    /// 获取导出数据预览图
    /// </summary>
   public  class GetImportPreDataRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 导入记录唯一码
        /// </summary>
        public string UniqueCode { get; set; }
    }
}
