using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Model.Orders
{
    /// <summary>
    /// 订单地址相关信息Model
    /// </summary>
    public class OrderAddressModel
    {
        #region 下单用户基本信息
        /// <summary>
        ///下单人ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 下单人
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 下单人手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 下单人会员卡卡号
        /// </summary>
        public string CardNo { get; set; }
        #endregion

        #region 收货信息
        /// <summary>
        /// 收货人
        /// </summary>
        public string Receiver { get; set; }

        /// <summary>
        /// 收货人电话
        /// </summary>
        public string ReceiverPhone { get; set; }

        /// <summary>
        /// 收货地址
        /// </summary>
        public string ReceiveAddress { get; set; }
        #endregion


        #region 所属区域信息
        /// <summary>
        /// 所属省id
        /// </summary>
        public int ProvinceID { get; set; }

        /// <summary>
        /// 所属省份名称
        /// </summary>
        public string Province { get; set; }

        /// <summary>
        /// 所属城市ID
        /// </summary>
        public int CityID { get; set; }

        /// <summary>
        /// 所属城市名称
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 所属街区ID
        /// </summary>
        public int DistrictID { get; set; }

        /// <summary>
        /// 所属街区名称
        /// </summary>
        public string District { get; set; }

        /// <summary>
        /// 乡镇、街道ID
        /// </summary>
        public int TownID { get; set; }

        /// <summary>
        /// 乡镇、街道名称
        /// </summary>
        public string Town { get; set; }
        #endregion
    }
}
