using ShoppingMall.CMS.BusinessModel.WxMiniExpress;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 获取订单线上发货信息
    /// </summary>
    public class GetOrderOnlieDeliveryModel
    {
        /// <summary>
        /// 是否可以线上发货
        /// </summary>
        public bool CanOnlineDelivery { get; set; }

        /// <summary>
        /// 线上发货信息
        /// </summary>
        public OrderOnlieDeliveryModel OrderOnlieDelivery { get; set; }

        /// <summary>
        /// 获取微信小程序物流公司
        /// </summary>
        public List<WxDeliveryCompanyModel> WxDeliveryCompanyList { get; set; }

        public GetOrderOnlieDeliveryModel()
        {
            WxDeliveryCompanyList = new List<WxDeliveryCompanyModel>();
        }
    }

    /// <summary>
    /// 订单线上发货信息
    /// </summary>
    public class OrderOnlieDeliveryModel {
        /// <summary>
        /// 运单ID，下单成功时返回
        /// </summary>
        public string WaybillID { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 发货公司
        /// </summary>
        public string DeliveryCompany { get; set; }

        /// <summary>
        /// 发货快递公司ID
        /// </summary>
        public string DeliveryID { get; set; }

        /// <summary>
        /// 服务类型
        /// </summary>
        public long ServiceType { get; set; }

        /// <summary>
        /// 服务类型
        /// </summary>
        public string ServiceName { get; set; }

        /// <summary>
        /// 商户发件地址
        /// </summary>
        public long ShopAddressID { get; set; }

        /// <summary>
        /// 发件人
        /// </summary>
        public string FromUser { get; set; }

        /// <summary>
        /// 发件人手机号
        /// </summary>
        public string FromMobile { get; set; }

        /// <summary>
        /// 所属省份
        /// </summary>
        public int ProvinceID { get; set; }

        /// <summary>
        /// 所属省份名称
        /// </summary>
        public string Province { get; set; }

        /// <summary>
        /// 所属城市
        /// </summary>
        public int CityID { get; set; }

        /// <summary>
        /// 所属城市名称
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 所属街区
        /// </summary>
        public int DistrictID { get; set; }

        /// <summary>
        /// 所属街区名称
        /// </summary>
        public string District { get; set; }

        /// <summary>
        /// 所属乡镇、街道
        /// </summary>
        public int TownID { get; set; }

        /// <summary>
        /// 所属乡镇、街道名称
        /// </summary>
        public string Town { get; set; }

        /// <summary>
        /// 详细地址
        /// </summary>
        public string Address { get; set; }


        /// <summary>
        /// 预约上门时间
        /// </summary>
        public DateTime PreTime { get; set; }

        /// <summary>
        /// 包裹数
        /// </summary>
        public int Pakages { get; set; }

        /// <summary>
        /// 重量
        /// </summary>
        public double Weight { get; set; }

        /// <summary>
        /// 长度
        /// </summary>
        public double Length { get; set; }

        /// <summary>
        /// 宽度
        /// </summary>
        public double Width { get; set; }

        /// <summary>
        /// 高度
        /// </summary>
        public double Height { get; set; }

        /// <summary>
        /// 是否保价
        /// </summary>
        public bool Insured { get; set; }

        /// <summary>
        /// 保价金额
        /// </summary>
        public double InsuredPrice { get; set; }

    }
}
