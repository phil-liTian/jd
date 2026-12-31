using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Distribution
{
    /// <summary>
    /// 用于上线、下线、删除
    /// </summary>
    public class DisBaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        public long ID { get; set; }

      
    }

    /// <summary>
    /// 用于商品编辑
    /// </summary>
    public class DItemListRequest: DisBaseRequest
    {
        /// <summary>
        /// 新增的商品
        /// </summary>
        public string postDataList { get; set; }

        /// <summary>
        /// 佣金类型
        /// </summary>
        public CommissionType CommissionType { get; set; }

        /// <summary>
        /// 是否只读
        /// </summary>
        public bool ReadOnly { get; set; }
    }
}
