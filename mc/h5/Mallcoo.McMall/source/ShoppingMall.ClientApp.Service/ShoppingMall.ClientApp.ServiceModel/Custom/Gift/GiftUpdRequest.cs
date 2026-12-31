using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Gift
{
    /// <summary>
    /// 转赠更新信息接口
    /// </summary>
    public class GiftUpdRequest: RequestModel
    {

        /// <summary>
        /// 转赠记录ID
        /// </summary>
        public long GiftID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }


        /// <summary>
        /// 主标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }
    }
}
