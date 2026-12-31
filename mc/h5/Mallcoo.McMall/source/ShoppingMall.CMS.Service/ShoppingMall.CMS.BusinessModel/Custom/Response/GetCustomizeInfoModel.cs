using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    /// <summary>
    /// 获取指定订单的定制信息接口 回参
    /// </summary>
    public class GetCustomizeInfoModel
    {
        /// <summary>
        /// 酒标
        /// </summary>
        public WineLabelAndBackModel WineLabel { get; set; }

        /// <summary>
        /// 酒标背景
        /// </summary>
        public WineLabelAndBackModel WineLabelBack { get; set; }

        /// <summary>
        /// 寄语配置
        /// </summary>
        public WishesModel Wishes { get; set; }

        /// <summary>
        /// 年份
        /// </summary>
        public string Year { get; set; }

        /// <summary>
        /// 寄语主题 合成图
        /// </summary>
        public string TitleImg { get; set; }

        /// <summary>
        /// 寄语内容 合成图
        /// </summary>
        public string ContentImg { get; set; }
    }
}
