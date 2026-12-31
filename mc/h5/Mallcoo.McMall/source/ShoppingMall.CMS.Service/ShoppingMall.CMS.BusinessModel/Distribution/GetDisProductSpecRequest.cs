using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Distribution
{
    /// <summary>
    /// 分销查询商品请求
    /// </summary>
    public class GetDisProductSpecRequest 
    {
        /// <summary>
        /// 查询关键字
        /// </summary>
        public string Keyword { get; set; }

        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 商场
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 分销活动类型
        /// </summary>
        public DisActivityType DisActivityType { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime STime { get; set; }

        /// <summary>
        /// 截止时间
        /// </summary>
        public DateTime ETime { get; set; }

        public string jsFunc { get; set; }

        /// <summary>
        /// 是否初始显示
        /// </summary>
        public bool IsInit { get; set; }
    }

    /// <summary>
    /// 分销查询商品返回DTO
    /// </summary>
    public class GetDisProductSpecDomain
    {
        /// <summary>
        /// 商品总数量
        /// </summary>
        public long ProductCount { get; set; }

        public List<DItemModel> DItemModelList { get; set; }
        
        public GetDisProductSpecDomain()
        {
            DItemModelList = new List<DItemModel>();
        }
    }
}
