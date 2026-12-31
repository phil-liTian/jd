using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Dto
{
    /// <summary>
    /// 产线配置
    /// </summary>
    public class GetLineConfigListDto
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
        /// 打印中心名称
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

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 状态[1、正常；0、冻结；-1、删除]
        /// </summary>
        public long Status { get; set; }
    }
}
