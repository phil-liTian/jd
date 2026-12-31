using Mc.ClientUser.Enum;
using Mc.Custom.ClientApp.Service.ContractModel.XH;
using Mc.MVip.Contract.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.YJHJ
{
    public class GetPromotionConfigResponse : ResponseModel<GetPromotionConfigModel>
    {

    }

    public class GetPromotionConfigModelResponse
    {
        public int bizCode { get; set; }
        public string msg { get; set; }
        public GetPromotionConfigModel data { get; set; }
    }


    public class GetPromotionConfigModel
    {
        /// <summary>
        ///  有效期类型
        ///   1：长期有效【长期优惠】
        ///    2：定期有效【定期优惠】
        ///     3：周期有效【周期优惠】
        /// </summary>
        public int? validityType { get; set; }

        /// <summary>
        /// 活动开始日期
        /// </summary>
        public DateTime? startDate { get; set; }


        /// <summary>
        /// 活动截止日期
        /// </summary>
        public DateTime? endDate { get; set; }

        /// <summary>
        /// 周期规则 - 周期优惠
        ///  1：工作日
        ///   2：节假日
        ///    3：指定星期
        /// </summary>
        public int? periodicRule { get; set; }

        /// <summary>
        /// 可用时段【周】周一:1.....周日:7
        /// </summary>
        public List<int> weekDays { get; set; }

        /// <summary>
        /// 优惠金额【单位元】【仅支持配置整数】
        /// </summary>
        public int? promotionAmount { get; set; }

    }
}
