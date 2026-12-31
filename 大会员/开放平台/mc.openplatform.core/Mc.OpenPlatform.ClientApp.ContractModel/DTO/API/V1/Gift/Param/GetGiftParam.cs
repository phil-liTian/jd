using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Gift
{
    /// <summary>
    /// [获取礼品详情接口]参数
    /// </summary>
    public class GetGiftParam : BaseParam
    {
        public long GiftID { get; set; }
    }
}
