using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon
{
    /// <summary>
    /// 根据券模板ID获取其对应商户以及业态基本信息 出参
    /// </summary>
    public class GetShopByCVRIDModel
    {
        /// <summary>
        /// 业态ID
        /// </summary>
        public long TypeID { get; set; }

        /// <summary>
        /// 业态名
        /// </summary>
        public string TypeName { get; set; }
        
        /// <summary>
        /// 对应商户列表
        /// </summary>
        public List<GetShopByCVRID_Out> ShopList { get; set; }
    }
}
