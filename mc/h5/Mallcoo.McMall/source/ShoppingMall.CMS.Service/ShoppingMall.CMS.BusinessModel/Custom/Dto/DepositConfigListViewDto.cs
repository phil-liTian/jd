using Mallcoo.Lib.Enum;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Dto
{
    /// <summary>
    /// 寄存配置列表展示Dto
    /// </summary>
    public class DepositConfigListViewDto
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 最长时效 /年
        /// </summary>
        public int EffectTime { get; set; }

        /// <summary>
        /// 超时处理方式描述
        /// </summary>
        public string OverTimeDesc  { get; set; }

        /// <summary>
        /// 寄存方式描述
        /// </summary>
        public string DepositDesc { get; set; }

        /// <summary>
        /// 0、1 顺丰  2 京东快递
        /// </summary>
        public ExpressWayEnum ExpressWay { get; set; }

        /// <summary>
        /// 更新者姓名
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

    }
}
