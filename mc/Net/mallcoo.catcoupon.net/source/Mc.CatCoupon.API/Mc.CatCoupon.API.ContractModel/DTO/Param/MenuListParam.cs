using Mc.CatCoupon.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.API.ContractModel.DTO
{
    /// <summary>
    ///菜单列表参数
    /// </summary>
    public class MenuListParam : BaseParam
    {
        /// <summary>
        /// 
        /// </summary>
        public MenuChannel Channel { get; set; }
    }
}
