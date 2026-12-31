using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.TGL
{
    /// <summary>
    /// 冰激凌博物馆配置
    /// </summary>
    public class IceCreamMuseumConfigModel {
        /// <summary>
        /// 首页图片
        /// </summary>
        public string Picture { get; set; }
        /// <summary>
        /// 首页按钮
        /// </summary>
        public string Button { get; set; }
        /// <summary>
        /// 简介
        /// </summary>
        public string BriefIntroduction { get; set; }
        /// <summary>
        /// 活动
        /// </summary>
        public string ActivityCategoryID { get; set; }
        /// <summary>
        /// 活动分类名称
        /// </summary>
        public string ActivityCategoryName { get; set; }
        /// <summary>
        /// banner图片
        /// </summary>
        public string BannerPicture { get; set; }
        /// <summary>
        /// banner链接
        /// </summary>
        public string BannerLink { get; set; }
        /// <summary>
        /// 介绍
        /// </summary>
        public string Introduce { get; set; }

    }
}
