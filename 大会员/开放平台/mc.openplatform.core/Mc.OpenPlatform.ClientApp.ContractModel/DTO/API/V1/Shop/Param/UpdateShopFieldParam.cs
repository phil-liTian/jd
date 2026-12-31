using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Shop.Param
{
    public class UpdateShopFieldParam : BaseParam
    {
        ///// <summary>
        ///// 商场ID
        ///// </summary>
        //public long MallID { get; set; }

        /// <summary>
        /// 商家ID
        /// </summary>
        public long? McShopID { get; set; }

        /// <summary>
        /// 该商户在商场CRM系统中的唯一编号（与ShopID、DevShopID任其选一必填）
        /// </summary>
        public string CrmShopID { get; set; }

        /// <summary>
        /// 该商户在本开发者中的唯一编号，若使用此编号，则需提前将商户对应编号导入猫酷系统（与ShopID、CrmShopID任其选一必填）
        /// </summary>
        public string DevShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 商户编号
        /// </summary>
        public string ShopCode { get; set; }

        /// <summary>
        /// 面积
        /// </summary>
        public double Area { get; set; }


    }
}
