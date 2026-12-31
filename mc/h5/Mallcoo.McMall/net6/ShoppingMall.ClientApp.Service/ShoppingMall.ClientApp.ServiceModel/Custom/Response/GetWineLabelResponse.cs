using ShoppingMall.ClientApp.BusinessModel.Custom;
using ShoppingMall.ClientApp.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel.Request
{
    /// <summary>
    /// 获取酒标及背景图
    /// </summary>
    public class GetWineLabelResponse
    {
        /// <summary>
        ///CustomActivity ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 酒标集合
        /// </summary>
        public List<WineLabelAndBackSModel> WineLabelList { get; set; }

        /// <summary>
        /// 酒标背景集合
        /// </summary>
        public List<WineLabelAndBackSModel> WineLabelBackList { get; set; }
    }

    
}
