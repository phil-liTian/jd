using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response
{
    /// <summary>
    /// 物流信息列表 返回Model
    /// </summary>
    public class DeliveryInfoQueryOpenModel
    {
        /// <summary>
        /// 	第三方订单号
        /// </summary>
        public string thirdOrderId { get; set; }

        /// <summary>
        /// 京东订单号
        /// </summary>
        public long jdOrderId { get; set; }

        /// <summary>
        /// 物流信息列表
        /// </summary>
        public List<LogisticInfoOrderOpenModel> logisticInfoList { get; set; }

        /// <summary>
        /// 路由信息列表
        /// </summary>
        public List<TrackInfoOrderOpenModel> trackInfoList { get; set; }
    }
}
