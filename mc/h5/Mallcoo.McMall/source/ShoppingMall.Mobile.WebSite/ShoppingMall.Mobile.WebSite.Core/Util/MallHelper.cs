using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Mobile.WebSite.Core.Util
{
    /// <summary>
    /// 商场相关判断辅助类
    /// </summary>
    public class MallHelper
    {
        /// <summary>
        /// 判断当前商场是否为良食局商场
        /// </summary>
        /// <param name="et">当前的环境类型（web.Config中的EnvironmentType）</param>
        /// <param name="mid">当前的MallID</param>
        /// <returns>True：当前是良食局进来的</returns>
        public static bool IsLSJ(string et, long mid)
        {
            bool isLSJ = false;
            switch (et)
            {
                case "0":     //测试
                case "10":    //本地
                    if (mid == 10034)
                    {
                        isLSJ = true;
                    }
                    break;
                case "1":     //预发布
                case "2":     //正式
                    if (mid == 10050)
                    {
                        isLSJ = true;
                    }
                    break;
            }
            return isLSJ;
        }
    }
}
