using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel
{
    /// <summary>
    /// 根据商户ID直接获取商户简易基本信息 返回Response
    /// </summary>
    public class GetShopInfoByIDResponse : ResponseModel<GetShopInfoByIDModel>
    {

    }

    /// <summary>
    /// 根据商户ID直接获取商户简易基本信息 请求参数
    /// </summary>
    public class GetShopInfoByIDRequest : RequestModel
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
    }

    /// <summary>
    /// 根据商户ID直接获取商户简易基本信息 返回Model
    /// </summary>
    public class GetShopInfoByIDModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// ShopCode(Crm)
        /// </summary>
        public string ShopCode { get; set; }
    }
}
