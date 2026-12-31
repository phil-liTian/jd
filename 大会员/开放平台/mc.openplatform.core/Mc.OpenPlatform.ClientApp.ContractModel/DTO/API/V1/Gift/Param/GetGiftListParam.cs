using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Gift
{
    /// <summary>
    /// [获取礼品列表接口]参数
    /// </summary>
    public class GetGiftListParam : BaseParam
    {
        /// <summary>
        /// 分类ID
        /// </summary>
        public long GiftCategoryID { get; set; } = 0;

        public int PageIndex { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }
}
