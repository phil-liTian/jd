using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Response
{
    /// <summary>
    /// 享库存订单 获取券码 接口出参
    /// </summary>
    public class GetXKCUNOrderVercodeDto
    {
        /// <summary>
        /// 券码
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 券码图片地址
        /// </summary>
        public string CodeUrl { get; set; }

        /// <summary> 
        /// 券码状态 0=未核销，1=已核销，2=已退款
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 核销开始时间
        /// </summary>
        public string StartTime { get; set; }

        /// <summary>
        /// 核销结束时间
        /// </summary>
        public string EndTime { get; set; }


        /// <summary>
        /// 券图片 暂为商品的默认图片
        /// </summary>
        public string Photo { get; set; }
    }
}
