using ShoppingMall.CMS.WebSite.Models;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// controller 公用逻辑
    /// </summary>
    public class CommonLogic
    {
        /// <summary>
        /// 处理商品服务标签开关
        /// </summary>
        /// <param name="viewMode"></param>
        public static void HandleLabelSwitch(ShopProducIndexModel viewMode, int isPCL)
        {
            if (viewMode.Labels == null || viewMode.Labels.Count == 0)
            {
                return;
            }

            //存在全场通用标签则要默认打开商品服务标签开关
            viewMode.LabelForceOn = viewMode.Labels.Exists(x => x.LabelScope == LabelScope.Universal);
            if (!viewMode.LabelForceOn)
            {
                //非公共层、且当前商户是商场自营商户，则看是否开启了自营商户通用
                if (isPCL != 1 && viewMode.ShopShowConfig != null && viewMode.ShopShowConfig.IsMallShop)
                {
                    viewMode.LabelForceOn = viewMode.Labels.Exists(x => x.LabelScope == LabelScope.MallSelfShopGeneral);
                }
            }
        }
    }
}