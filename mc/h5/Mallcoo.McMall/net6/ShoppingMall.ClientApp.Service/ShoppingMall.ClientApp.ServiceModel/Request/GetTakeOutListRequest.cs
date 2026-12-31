using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Request
{
    /// <summary>
    /// 获取餐饮商户列表
    /// </summary>
    public class GetTakeOutListRequest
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
        /// 业态ID 一级
        /// </summary>        
        public int CommercialTypeId { get; set; }

        /// <summary>
        /// 楼层
        /// </summary>
        public int? Floor { get; set; }

        /// <summary>
        /// 街区ID
        /// </summary>
        public long BlockID { get; set; }

        /// <summary>
        /// 排序 0 综合排序  1 评分  2 月销量
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 服务区ID
        /// </summary>
        public int ServiceId { get; set; }

        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页获取数量
        /// </summary>
        public int PageSize { get; set; }
    }
}
