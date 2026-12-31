using Raven.Rpc.IContractModel;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 订单列表获取 交易曲线图数据
    /// </summary>
   public  class GetCurveDataByOrderRequest: RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 定制单ID
        /// </summary>
        public long COrderID { get; set; }

        /// <summary>
        /// 定制单明细ID
        /// </summary>
        public long COrderDetailID { get; set; }

        /// <summary>
        /// 批次号
        /// </summary>
        public string Batch { get; set; }


        /// <summary>
        /// 搜索时间类型
        /// </summary>
        public  CurveDateType DataType { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public GetCurveDataByOrderRequest() {
            DataType = CurveDateType.OneMouth;
        }
    }
}
