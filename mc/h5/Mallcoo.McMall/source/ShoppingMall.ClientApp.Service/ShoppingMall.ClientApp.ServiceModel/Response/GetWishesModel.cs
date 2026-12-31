using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Response
{
    /// <summary>
    /// 获取寄语返回结果
    /// </summary>
    public class GetWishesModel
    {
        /// <summary>
        /// 请求唯一标识
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 是否结束
        /// </summary>
        public bool Finish { get; set; }

        /// <summary>
        /// 返回内容
        /// </summary>
        public string Content { get; set; }
    }
}
