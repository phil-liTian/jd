using Mc.OpenPlatform.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Shop.Model
{
    public class ShopModelByMall
    {
        /// <summary>
        /// 猫酷商家ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// Logo图片
        /// </summary>
        public string Logo { get; set; }

        /// <summary>
        /// 商家类型
        /// </summary>
        public ShopType ShopType { get; set; }

        /// <summary>
        /// 业态ID 一级
        /// </summary>
        public int CommercialTypeID { get; set; }

        /// <summary>
        /// 业态名称 二级
        /// </summary>
        public string SubCommercialTypeName { get; set; }
        /// <summary>
        /// 商户模式
        /// </summary>
        public Mc.Mall.Enum.ShopMode ShopMode { get; set; }
    }
}
