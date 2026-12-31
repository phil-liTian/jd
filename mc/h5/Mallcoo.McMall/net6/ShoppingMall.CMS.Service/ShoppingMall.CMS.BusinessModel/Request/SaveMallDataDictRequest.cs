using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 保存商场数据字典
    /// </summary>
    public class SaveMallDataDictRequest
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 字典类型
        /// </summary>
        public MallDataDictType DictType { get; set; }


        /// <summary>
        /// 内容
        /// </summary>
        public string Content { get; set; }
    }
}
