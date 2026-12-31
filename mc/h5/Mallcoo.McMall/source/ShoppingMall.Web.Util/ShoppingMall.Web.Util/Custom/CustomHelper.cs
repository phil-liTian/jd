using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Web.Util.Custom
{
    /// <summary>
    /// 定制相关
    /// </summary>
    public static class CustomHelper
    {
       /// <summary>
       /// 获取字体大小
       /// </summary>
       /// <param name="size"></param>
       /// <returns></returns>
        public static string GetContentSize(string size)
        {
            switch (size)
            {
                case "22":
                    return "小";
                case "26":
                    return "标准";
                case "30":
                    return "大";
                case "34":
                    return "特大";
                default:
                    return "小";
            }
        }

        /// <summary>
        /// 判断是否为定制单
        /// </summary>
        /// <param name="orderType"></param>
        /// <returns></returns>
        public static bool IsCustomOrder(OrderType orderType) { 
        return orderType == OrderType.Custom || orderType == OrderType.CustomCreation 
                || orderType == OrderType.CustomTastWineBox || orderType==OrderType.CustomTastWineBoxDeposit 
                || orderType==OrderType.CustomTasteWine;
        }
    }
}
