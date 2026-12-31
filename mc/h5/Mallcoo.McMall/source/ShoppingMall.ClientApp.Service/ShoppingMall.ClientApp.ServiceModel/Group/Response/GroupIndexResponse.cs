using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Group
{
    /// <summary>
    /// 拼团首页展示返回
    /// </summary>
    public class GroupIndexResponse
    {
        /// <summary>
        /// 是否首页展示拼团
        /// </summary>
        public bool IsDisplayIndex { get; set; }

        /// <summary>
        /// 首页标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 首页副标题
        /// </summary>
        public string SubTitle { get; set; }

        /// <summary>
        /// 拼团商品列表
        /// </summary>
        public List<GroupItemSModel> GroupItems { get; set; }
    }
}
