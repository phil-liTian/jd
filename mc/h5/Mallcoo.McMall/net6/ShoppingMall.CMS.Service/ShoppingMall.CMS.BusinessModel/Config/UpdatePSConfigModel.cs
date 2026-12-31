using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Config
{
    public class UpdatePSConfigModel
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///集团ID
        /// </summary>
        public long GroupID { get; set; }
        
        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 分账商户ID
        /// </summary>
        public List<long> ShopIDList { get; set; }

        /// <summary>
        /// 商品渠道ID（ProductChannel.ID）
        /// </summary>
        public long ProductChannelID { get; set; }

        /// <summary>
        /// 平台分账比例
        /// </summary>
        public double BrokerageScale { get; set; }


        /// <summary>
        /// 1 电商平台收款  2 单商户收款
        /// </summary>
        public PayAccountType AccountType { get; set; }

        /// <summary>
        /// 平台收款账号
        /// </summary>
        public long MchID { get; set; }

        /// <summary>
        /// 收款账户名
        /// </summary>
        public string MchName { get; set; }


        /// <summary>
        /// 预算控制开关（true：开启，false：关闭）
        /// </summary>
        public bool OpenBudgetControl { get; set; }

        #region Other
        /// <summary>
        /// 修改者
        /// </summary>
        public string Updater { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public long UpdaterID { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime UpdaterTime { get; set; }
        #endregion
    }
}
