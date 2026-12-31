using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.RMIS.Response.Product
{
    /// <summary>
    /// 查询商品库存信息 接口回参DTO
    /// </summary>
    public class GetProductStoreResponse : RMIS_BasePageResponseModel
    {
        public List<GetProductStore> ReturnObject { get; set; }
    }

    public class GetProductStore
    {
        /// <summary>
        /// 商品编码
        /// </summary>
        public string strGcode { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string strGname { get; set; }

        /// <summary>
        /// 机构代码
        /// </summary>
        public string strStoreId { get; set; }

        /// <summary>
        /// 机构名称
        /// </summary>
        public string strStoreName { get; set; }

        /// <summary>
        /// 库存数量
        /// </summary>
        public decimal dNumber { get; set; }

        /// <summary>
        /// 实时数量
        /// </summary>
        public decimal dQtty { get; set; }
    }
}
