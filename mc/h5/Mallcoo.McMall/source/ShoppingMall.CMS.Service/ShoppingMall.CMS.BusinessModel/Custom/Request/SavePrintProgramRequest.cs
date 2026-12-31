using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 保存产线配置
    /// </summary>
    public class SavePrintProgramRequest
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 本地打印中心编号
        /// </summary>
        public string No { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 产线名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 区域编号
        /// </summary>
        public string AreaNo { get; set; }

        /// <summary>
        /// 生产车间
        /// </summary>
        public WorkShopEnum WorkShopType { get; set; }
    }
}
