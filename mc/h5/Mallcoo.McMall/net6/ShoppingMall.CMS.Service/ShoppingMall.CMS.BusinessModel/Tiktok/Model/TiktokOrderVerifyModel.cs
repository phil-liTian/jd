using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Tiktok.Model
{
    /// <summary>
    /// 抖音码核销
    /// </summary>
    public class TiktokOrderVerifyModel: TiktokOrderVerifyBaseModel
    {
        /// <summary>
        /// 成功核销数
        /// </summary>
        public int SuccessCount { get; set; }
        /// <summary>
        /// 失败核销数
        /// </summary>
        public int FailCount { get; set; }
    }
}
