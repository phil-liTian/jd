using System;
using System.Collections.Generic; 
using System.Linq;
using System.Text;

using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
    /// <summary>
    /// 礼品
    /// </summary>
    public class GiftConfigModel
    {
        /// <summary>
        /// 图标
        /// </summary>
        public List<ContentModel> IconList { get; set; }
        /// <summary>
        /// 推荐位
        /// </summary>
        public List<ContentModel> FocusPhotoList { get; set; }
    }
    /// <summary>
    /// 内容
    /// </summary>
    public class ContentModel
    {
        /// <summary>
        /// 推荐位图片
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 推荐位图片
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 推荐位URL
        /// </summary>
        public string Url { get; set; }

    }
}
