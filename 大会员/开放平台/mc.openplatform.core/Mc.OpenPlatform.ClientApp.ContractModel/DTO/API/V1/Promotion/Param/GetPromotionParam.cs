using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Promotion
{
    /// <summary>
    /// [获取活动优惠详情接口]参数
    /// </summary>
    public class GetPromotionParam : BaseParam
    {
        public long PromotionID { get; set; }

        //public long MallID { get; set; }
    }
}
