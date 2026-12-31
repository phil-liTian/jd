using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 获取用户品鉴活动申请列表
    /// </summary>
    public class GetWineTasteActsRequest : RequestModel
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 页面
        /// </summary>
        public int PageIndex { get; set; }


        /// <summary>
        /// 每页数量
        /// </summary>
        public int PageSzie { get; set; }

        public GetWineTasteActsRequest()
        {
            PageIndex = 1;
            PageSzie = 10;
        }
    }
}
