using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Mall
{
    /// <summary>
    /// 根据券模板ID获取其对应商户以及业态基本信息 出参
    /// </summary>
    public class GetShopByCVRIDModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名
        /// </summary>
        public string MallName { get; set; }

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

    /// <summary>
    /// 根据券模板ID获取其对应商户以及业态基本信息 实体
    /// </summary>
    public class GetShopByCVRID_Out
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 商户Logo
        /// </summary>
        public string Logo { get; set; }
    }
}
