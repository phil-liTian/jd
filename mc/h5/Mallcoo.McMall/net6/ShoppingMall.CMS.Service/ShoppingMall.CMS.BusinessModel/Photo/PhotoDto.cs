using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class PhotoDto
    {
        public long ID { get; set; }

        /// <summary>
        ///关联ID
        /// </summary>
        public long RID { get; set; }

        /// <summary>
        /// 公共默认的
        /// </summary>
        public bool IsDefault { get; set; }

        /// <summary>
        ///图片相对路径
        /// </summary>
        public string Url { get; set; }
    }
}
