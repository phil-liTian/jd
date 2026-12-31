using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Config
{
    /// <summary>
    /// 首页展示商户信息DTO
    /// </summary>
    public class GetShowShopCareModel
    {
        /// <summary>
        /// 是否在C端首页展示商户模块（true：展示，false：不展示）
        /// </summary>
        public bool IsShowShopList { get; set; }

        /// <summary>
        /// C端展示商户模块的标题
        /// </summary>
        public string ShowShopTitle { get; set; }

        /// <summary>
        /// 商户展示集合
        /// </summary>
        public List<ShowShopConfigModel> ShowShopConfigModelList { get; set; }

        /// <summary>
        /// 展示商户总数量
        /// </summary>
        public long ShowShopCount { get; set; }

 
    }

    /// <summary>
    /// 商户展示配置DTO
    /// </summary>
    public class ShowShopConfigModel
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 商户Logo
        /// </summary>
        public string ShopLogo { get; set; }

        /// <summary>
        /// C端商户列表中显示该商户的排序号
        /// </summary>
        public int ShowOnShopListSortNum { get; set; }

        /// <summary>
        /// 0 默认电商商户页面  1 跳转餐饮页面
        /// </summary>
        public int LinkType { get; set; }
    }
}
