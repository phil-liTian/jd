using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    /// <summary>
    /// 添加类目
    /// </summary>
    public class WxaAddCategoryRequest : BaseRequest
    {
        /// <summary>
        /// 类目信息列表
        /// </summary>
        public List<WxaAddCategoryEntity> categories { get; set; }

    }

    public class WxaAddCategoryEntity
    {
        /// <summary>
        /// 一级类目 ID
        /// </summary>
        public int first { get; set; }
        /// <summary>
        /// 二级类目 ID
        /// </summary>
        public int second { get; set; }
    }
}
