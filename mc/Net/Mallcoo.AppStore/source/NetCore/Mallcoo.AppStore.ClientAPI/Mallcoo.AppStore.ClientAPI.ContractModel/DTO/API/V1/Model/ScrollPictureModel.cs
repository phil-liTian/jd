using System;
using System.Collections.Generic;
using System.Text;

namespace Mallcoo.AppStore.ClientAPI.ContractModel.DTO.API.V1.Model
{
    /// <summary>
    /// 轮播图
    /// </summary>
    public class ScrollPictureModel
    {
        /// <summary>
        /// 轮播图ID
        /// </summary>
        public string ID { get; set; }
        /// <summary>
        /// 移动端轮播图片
        /// </summary>
        public string Picture1 { get; set; }
        /// <summary>
        /// PC端轮播图片
        /// </summary>
        public string Picture { get; set; }
        /// <summary>
        /// 图片标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 图片跳转链接
        /// </summary>
        public string OutLink { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public int Sort { get; set; }
    }
}
