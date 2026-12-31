using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingERP.Request
{
    /// <summary>
    /// 顺丰预下单接口
    /// </summary>
    public class SfOrderPreRequest : ERPRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 拖寄物信息
        /// </summary>
        public string CargoName { get; set; }

        /// <summary>
        /// 酒数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 活动类型
        /// </summary>
        public int ActType { get;set; }

        /// <summary>
        /// 物流类型
        /// </summary>
        public int LogisticyType { get; set; }

        /// <summary>
        /// 收寄双方信息
        /// </summary>
        public List<SfContactInfoModel> ContactInfos { get; set; }
    }

    /// <summary>
    /// 收寄双方信息
    /// </summary>
    public class SfContactInfoModel
    {

        /// <summary>
        /// 地址类型： 1，寄件方信息 2，到件方信息
        /// </summary>
        public int ContactType { get; set; }

        /// <summary>
        /// 联系人
        /// </summary>
        public string Contact { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 所在省级行政区名称
        /// </summary>
        public string Province { get; set; }

        /// <summary>
        /// 所在地级行政区名称
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 所在县/区级行政区名称
        /// </summary>
        public string County { get; set; }

        /// <summary>
        /// 详细地址
        /// </summary>
        public string Address { get; set; }

    }
}
