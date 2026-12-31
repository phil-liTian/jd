using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class MallConfigVm
    {
        /// <summary>
        /// 商场基础配置
        /// </summary>
        public MallConfig mallConfig { get; set; }
        /// <summary>
        /// 商场积分金额换算比率调整记录
        /// </summary>
        public AdjustBonusRateTask adjustBonusRateRecord { get; set; }

        /// <summary>
        /// 是否开启企业微信
        /// </summary>
        public bool OpenQyWx { get; set; }
    }
}
