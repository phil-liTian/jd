using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel
{
    /// <summary>
    /// 微信回调发券接口返回值
    /// </summary>
    public class WXCallbackToSendCouponModel
    {
        /// <summary>
        /// 多图文列表
        /// </summary>
        public List<Article> ArticleList { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public WXCallbackToSendCouponModel()
        {
            ArticleList = new List<Article>();
        }
    }

    #region 与微信的Article一致

    /// <summary>
    /// 与微信的Article一致
    /// </summary>
    public class Article
    {
        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 图片地址
        /// </summary>
        public string PicUrl { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 跳转到url
        /// </summary>
        public string Url { get; set; }
    }

    #endregion
}
