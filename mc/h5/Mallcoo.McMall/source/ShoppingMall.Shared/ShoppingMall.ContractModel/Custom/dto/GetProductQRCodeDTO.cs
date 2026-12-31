using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Custom
{
    /// <summary>
    /// 获取商品私定二维码 标识
    /// </summary>
    public class GetProductQRCodeDTO
    {
        /// <summary>
        /// 私定二维码 生成参数
        /// </summary>
        public string UniqueCode { get; set; }
    }
}
