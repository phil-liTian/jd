using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.Service.ContractModel.Advers.Model
{
    /// <summary>
    /// 遮罩广告
    /// </summary>
    public class MaskDataModel
    {
        /// <summary>
        /// 遮罩广告ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 展示位置ID
        /// </summary>
        public long RefPageID { get; set; }
        /// <summary>
        /// 页面名称
        /// </summary>
        public string PageName { get; set; }
        /// <summary>
        /// 页面地址
        /// </summary>
        public string Url { get; set; }
        /// <summary>
        /// 展示设置
        /// </summary>
        public int DisPlayType { get; set; }
        /// <summary>
        /// 适用人群
        /// </summary>
        public int UserGroup { get; set; }
        /// <summary>
        /// 触发条件
        /// </summary>
        public int Trigger { get; set; }
        /// <summary>
        /// 配置的跳转地址
        /// </summary>
        public List<ScrollImage> ScrollPicList { get; set; }

    }
    /// <summary>
    /// 轮播图片
    /// </summary>
    public class ScrollImage
    {

        /// <summary>
        /// 图片
        /// </summary>
        public string Picture { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 跳转链接ID
        /// </summary>
        public long SysfunctionResID { get; set; }

        /// <summary>
        /// 跳转链接
        /// </summary>
        public string ResUrl { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string ResDesc { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int Sort { get; set; }
    }
}
