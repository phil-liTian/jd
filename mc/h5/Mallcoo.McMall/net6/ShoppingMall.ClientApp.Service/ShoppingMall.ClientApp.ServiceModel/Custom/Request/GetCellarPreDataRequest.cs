using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 获取酒窖单预览数据
    /// </summary>
    public class GetCellarPreDataRequest : RequestModel
    {
        /// <summary>
        /// 酒窖单ID
        /// </summary>
        public long CellarID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 保存redis缓存key值
        /// </summary>
        public string UniqueCode { get; set; }
    }
}
