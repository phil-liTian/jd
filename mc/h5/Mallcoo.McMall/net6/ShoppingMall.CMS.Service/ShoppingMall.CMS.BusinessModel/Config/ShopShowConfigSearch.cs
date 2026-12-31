using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Config
{
    /// <summary>
    /// 商户展示列表查询DTO
    /// </summary>
    public class ShopShowConfigSearch
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 展示状态【0：全部，1：启用，2：禁用】
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 是否开启用户消费积分【0：全部，1：是，2：否】
        /// </summary>
        public int IsConsume { get; set; }

        /// <summary>
        /// 是否开启商场审核退款【0：全部，1：是，2：否】
        /// </summary>
        public int CanApproveReturn { get; set; }

        
        /// <summary>
        /// 楼层
        /// </summary>
        public string Floor { get; set; }

        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public ShopShowConfigSearch()
        {
            this.PageIndex = 1;
            this.PageSize = 10;
        }
    }
}
