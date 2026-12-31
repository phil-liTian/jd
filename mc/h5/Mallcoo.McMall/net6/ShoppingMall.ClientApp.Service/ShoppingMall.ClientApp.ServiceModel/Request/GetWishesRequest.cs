using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Request
{
    /// <summary>
    /// 获取寄语内容
    /// </summary>
    public class GetWishesRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 文体
        /// </summary>
        public int Literrary { get; set; }

        /// <summary>
        /// 风格
        /// </summary>
        public int Style { get; set; }

        /// <summary>
        /// 用户输入内容
        /// </summary>
        public string Content { get; set; }

    }
}
