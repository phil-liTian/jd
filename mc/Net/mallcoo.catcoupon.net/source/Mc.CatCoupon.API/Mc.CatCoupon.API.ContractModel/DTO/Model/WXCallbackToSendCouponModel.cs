using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.API.ContractModel.DTO
{
    /// <summary>
    /// 微信回调发券接口返回值
    /// </summary>
    public class WXCallbackToSendCouponModel
    {
        /// <summary>
        /// 消息类型
        /// </summary>
        public string MsgType { get; set; }

        /// <summary>
        /// 多图文列表
        /// </summary>
        public List<ArticleCatManagerEntity> ArticleList { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public WXCallbackToSendCouponModel()
        {
            ArticleList = new List<ArticleCatManagerEntity>();
        }
    }
}
