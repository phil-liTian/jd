using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Request
{
    /// <summary>
    /// 获取导入记录
    /// </summary>
    public class GetJDPOPHKRecordRequest:PageBase
    {
        /// <summary>
        /// skuID
        /// </summary>
        public  string SkuID { get; set; }

        /// <summary>
        /// 导入状态
        /// </summary>
        public ImportStatusEnum ImportStatus { get; set; }
    }
}
