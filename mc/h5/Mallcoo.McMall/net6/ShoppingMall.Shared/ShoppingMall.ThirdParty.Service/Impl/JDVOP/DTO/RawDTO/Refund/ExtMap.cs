using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class ExtMap
    {
       
        /// <summary>
        ///  售后申请/售后记录列表页面展示数据范围，传入code值即可，eg: 
        ///  1 DATA_RANGE_CLIENT_ID, 即展示本合同下所有订单
        ///  2 DATA_RANGE_B_PIN, 即展示本合同+Bpin下所有订单
        ///  3 AFS_PRODUCT_C_PIN，即展示本合同+Cpin下所有订单
        ///  4 AFS_PRODUCT_ORDER_SKU_ID, 即展示 本合同号+ 某子订单+某商品编码，列表页仅展示某一个商品
        /// </summary>
        public string dataRange { get; set; }

        /// <summary>
        /// 首次(访问组件)跳转URL，可配置默认值，传入code值即可，eg
        /// 1. AFS_ORDER_PAGE 售后申请列表页
        /// 2. AFS_SERVICE_PAGE 售后记录列表页
        /// 3. AFS_PRODUCT_APPLY 申请售后详情页
        /// </summary>
        public string firstUrlId { get; set; }

        /// <summary>
        /// C客户标识 【注】：下单需传入C客户标识，  dataRange=3 时必传
        /// </summary>
        public string lotteryContacts { get; set; }

        /// <summary>
        /// 京东订单号， dataRange=4时必传
        /// </summary>
        public string jdOrderId { get; set; }

        /// <summary>
        /// 京东商品编号，  dataRange=4时必传
        /// </summary>
        public string skuId { get; set; }

        /// <summary>
        /// 京东售后服务单
        /// </summary>
        public string afsServiceId { get; set; }

        /// <summary>
        /// 售后组件页面过期后跳转地址(客户自定义)， 优先取客户传入的地址，其次取京东运营后台配置的地址
        /// </summary>
        public string expiredUrl { get; set; }

        /// <summary>
        /// 提交售后成功后返回的页面地址(客户自定义), 不传默认返回JD售后组件的申请列表页
        /// </summary>
        public string successUrl { get; set; }


    }
}
