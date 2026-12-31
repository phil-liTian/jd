using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 获取商品预览信息接口
    /// </summary>
    public class GetPreDataRequest: RequestModel
    {
        /// <summary>
        /// 缓存key 值
        /// </summary>
        public string UniqueCode { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 是否是修改 修改不做校验(前端无法调整)
        /// </summary>
        public bool IsEdit { get; set; }
    }
}
