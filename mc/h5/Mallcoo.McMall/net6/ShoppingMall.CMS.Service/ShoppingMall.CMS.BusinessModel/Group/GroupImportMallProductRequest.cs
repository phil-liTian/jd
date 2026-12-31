using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Group
{
    /// <summary>
    /// 集团导入项目商品
    /// </summary>
    public class GroupImportMallProductRequest
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 渠道ID
        /// </summary>
        public long ChannelID { get; set; }

        /// <summary>
        /// 分类
        /// </summary>
        public List<long> CategoryIdList { get; set; }

        /// <summary>
        /// 商品id集合
        /// </summary>
        public List<long> ProductIDList { get; set; }

    }
}
