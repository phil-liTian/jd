using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Gift
{
    /// <summary>
    /// 礼品分类
    /// </summary>
    public class GiftCategoryModel
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        public long GiftCategoryID { get; set; }

        /// <summary>
        /// 分类名称
        /// </summary>
        public string Name { get; set; }

        ///// <summary>
        ///// 分类图片
        ///// </summary>
        //public string Photo { get; set; }

        /// <summary>
        /// 排序权重
        /// </summary>
        public int Rank { get; set; }
    }
}
