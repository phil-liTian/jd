using ShoppingMall.Entity.Other;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Response
{
    /// <summary>
    /// 商户实体
    /// </summary>
    public class ShopDto
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 商户logo
        /// </summary>
        public string ShopLogo { get; set; }


        /// <summary>
        /// 商户所在楼层
        /// </summary>
        public List<Floor> Floors { get; set; }


        /// <summary>
        /// 业态ID 一级
        /// </summary>        
        public int CommercialTypeId { get; set; }

        /// <summary>
        /// 业态名称 一级
        /// </summary>        
        public string CommercialTypeName { get; set; }

        /// <summary>
        /// 业态ID 二级
        /// </summary>        
        public int SubCommercialTypeId { get; set; }

        /// <summary>
        /// 商户二级业态
        /// </summary>
        public string SubCommercialTypeName { get; set; }

        /// <summary>
        /// 拼音
        /// </summary>
        public string PinYin { get; set; }

        /// <summary>
        /// 拼音首字母
        /// </summary>
        public string Initial { get; set; }
    }
}
