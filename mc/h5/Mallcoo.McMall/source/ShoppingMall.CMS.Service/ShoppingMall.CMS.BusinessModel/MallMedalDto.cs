using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 商场勋章 DTO
    /// </summary>
    public class MallMedalDto
    {
        /// <summary>
        /// 勋章ID
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 勋章名称
        /// </summary>
        public string Name { get; set; }
    }
}
