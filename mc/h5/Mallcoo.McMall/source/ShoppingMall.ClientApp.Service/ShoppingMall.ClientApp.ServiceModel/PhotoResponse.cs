using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    public class PhotoResponse
    {
        public List<PhotoSModel> PhotoList { get; set; }
    }

    public class PhotoSModel
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 图片类型
        /// </summary>
        public PhotoType Type { get; set; }

        /// <summary>
        /// 关联ID
        /// </summary>
        public long RID { get; set; }

        /// <summary>
        /// 关联排序
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 是否默认图片(封面...)
        /// </summary>
        public bool IsDefault { get; set; }

        /// <summary>
        /// 图片相对路径
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 图片宽度
        /// </summary>
        public int Width { get; set; }

        /// <summary>
        /// 图片高度
        /// </summary>
        public int Height { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Mallcoo.Lib.Enum.Status Status { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
}
