using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI
{
    /// <summary>
    /// [获取券模板与对应投放库存信息接口]参数
    /// </summary>
    public class GetPutInCouponRuleManageParam : BaseParam
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 投放ID集合
        /// </summary>
        public List<string> PicmIDList { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public GetPutInCouponRuleManageParam()
        {
            PicmIDList = new List<string>();
        }
    }
}
