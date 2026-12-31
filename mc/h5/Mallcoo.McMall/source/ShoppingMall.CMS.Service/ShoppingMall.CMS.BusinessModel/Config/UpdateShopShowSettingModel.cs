using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Config
{
    /// <summary>
    /// 编辑商户展示配置DTO
    /// </summary>
    public class UpdateShopShowSettingModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }


        /// <summary>
        /// 是否在C端首页展示商户模块（true/null：展示，false：不展示）
        /// </summary>
        public bool IsShowShopList { get; set; }

        /// <summary>
        /// C端展示商户模块的标题
        /// </summary>
        public string ShowShopTitle { get; set; }

        /// <summary>
        /// 是否可配置合单分账配置
        /// </summary>
        public bool CanConfigRebate { get; set; }

        /// <summary>
        /// 是否开启分账
        /// </summary>
        public bool IsOpenRebate { get; set; }

        /// <summary>
        /// 商场主账号
        /// </summary>
        public long? MallMainAccount { get; set; }

        /// <summary>
        /// 平台账号
        /// </summary>
        public long? PlatformAccount { get; set; }

        /// <summary>
        /// 京东速配收款账号
        /// </summary>
        public long? JDSendPostFeeAccount { get; set; }

        #region 商场抽佣相关配置
        /// <summary>
        /// 支持商场抽佣（true：支持，false：不支持）
        /// </summary>
        public bool SupportMallBrokerage { get; set; }

        /// <summary>
        /// 商场抽佣收款账户
        /// </summary>
        public string MallBrokerageAccount { get; set; }

        /// <summary>
        /// 商场统一抽佣比例
        /// </summary>
        public double MallBrokerageScale { get; set; }

        #endregion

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
