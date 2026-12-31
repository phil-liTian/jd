using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.YTG.Response
{
    /// <summary>
    /// 根据商户ID集合获取商户信息
    /// </summary>
    public class YtgGetShopListModel
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 商户logo
        /// </summary>
        public string Logo { get; set; }

        /// <summary>
        /// 在售数量
        /// </summary>
        public long OnSaleCount { get; set; }

        /// <summary>
        /// 楼层
        /// </summary>
        public List<FloorModel> FloorList { get; set; }

        /// <summary>
        /// 业态
        /// </summary>
        public string BusinessDesc { get; set; }

        /// <summary>
        ///是否含有优惠活动
        /// </summary>
        public bool HavePromotion { get; set; }
    }

    /// <summary>
    /// 楼层信息
    /// </summary>
    public class FloorModel {

        /// <summary>
        /// 所在楼层
        /// </summary>
        public string FloorName { get; set; }

        /// <summary>
        /// 户号
        /// </summary>
        public string DoorNo { get; set; }

    }
}
