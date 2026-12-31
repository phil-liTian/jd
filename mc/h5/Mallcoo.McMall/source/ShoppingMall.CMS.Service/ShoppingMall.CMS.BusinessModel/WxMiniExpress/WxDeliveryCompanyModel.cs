using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.WxMiniExpress
{
    /// <summary>
    /// 获取物流公司信息
    /// </summary>
    public class WxDeliveryCompanyModel
    {
        public WxDeliveryCompanyModel()
        {
            ServiceTypeList = new List<ServiceTypeInfo>();
        }

        /// <summary>
        /// 快递公司 ID
        /// </summary>
        public string DeliveryId { get; set; }

        /// <summary>
        /// 快递公司名称
        /// </summary>
        public string DeliveryName { get; set; }

        /// <summary>
        /// 服务类型
        /// </summary>
        public List<ServiceTypeInfo> ServiceTypeList { get; set; }


    }


    public class ServiceTypeInfo
    {
        /// <summary>
        /// 服务类型
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 服务名称
        /// </summary>
        public string Name { get; set; }
    }
}
