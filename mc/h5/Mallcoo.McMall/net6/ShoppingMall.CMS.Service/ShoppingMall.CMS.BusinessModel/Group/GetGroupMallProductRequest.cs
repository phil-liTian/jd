using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Group
{
    /// <summary>
    /// 获取集团下商场商品
    /// </summary>
    public class GetGroupMallProductRequest:PageBase
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }
        
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 商品编码
        /// </summary>
        public string Code {  get; set; }

        /// <summary>
        /// 导入记录
        /// </summary>
        public long ImportRecordID { get; set; }
    }
}
