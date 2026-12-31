using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Content.ClientApp.Service.ContractModel.Ads
{
    public class AdsBuoyModel
    {
        /// <summary>
        /// 图片
        /// </summary>
        public string Img { get; set; } = "";
        /// <summary>
        /// 地址
        /// </summary>
        public string Url { get; set; } = "";
        /// <summary>
        /// 展示位置
        /// </summary>
        public List<int> ShowLocation { get; set; } = new List<int>();
    }

    public class AdsBuoyRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 展示环境【1、微信；2、H5；4、支付宝】
        /// </summary>
        public int ShowEnvironment { get; set; }
        /// <summary>
        /// 展示位置【1、首页；2、团购、3、优惠；4、活动；5、商户；6、个人中心；7、停车场；8、公共设施】
        /// </summary>
        public int ShowLocation { get; set; }
    }

    public class AdsBuoyResponse: ResponseModel<AdsBuoyModel>
    {

    }
}
