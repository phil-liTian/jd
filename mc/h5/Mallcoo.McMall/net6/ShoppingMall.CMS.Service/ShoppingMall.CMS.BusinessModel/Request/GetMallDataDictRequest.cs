using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Request
{
    /// <summary>
    /// 获取数据字典接口入参
    /// </summary>
    public class GetMallDataDictRequest:PageBase
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 字典类型
        /// </summary>
        public MallDataDictType DictType { get; set; }

        public GetMallDataDictRequest()
        {
            DictType = MallDataDictType.Product_Reject;
        }
    }
}
