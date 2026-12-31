using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 全局配置
    /// </summary>
    public  class MallGiftConfigModel
    {
        #region 图片大小配置
        /// <summary>
        /// 缩略图尺寸
        /// </summary>
        public PhotoSizeModel ThumbnailSize { get; set; }

        /// <summary>
        /// 头图尺寸
        /// </summary>
        public PhotoSizeModel PhotoSize { get; set; }
        #endregion
    }

    /// <summary>
    /// 
    /// </summary>
    public class PhotoSizeModel
    {
        /// <summary>
        /// 宽
        /// </summary>
        public double Width { get; set; }
        /// <summary>
        /// 高
        /// </summary>
        public double Height { get; set; }

    }
}
