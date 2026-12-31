using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Config
{
    /// <summary>
    /// 商户配置编辑DTO
    /// </summary>
    public class ShopConfigUpdateModel
    {
        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 是否开启会员等级折扣（默认false：不开启）
        /// </summary>
        public bool IsOpenCLDiscount { get; set; }

        #region 商场基础会员卡级
        /// <summary>
        /// 商场基础会员卡级折扣率集合
        /// </summary>
        public List<decimal> MallCardLevelRateList { get; set; }

        /// <summary>
        /// 商场基础会员卡级ID集合
        /// </summary>
        public List<string> MallCardLevelList { get; set; }

        /// <summary>
        /// 商场基础会员卡级描述集合
        /// </summary>
        public List<string> MallCardLevelDescList { get; set; }
        #endregion

        #region 付费会员卡级
        /// <summary>
        /// 付费会员卡级折扣率集合
        /// </summary>
        public List<decimal> VipCardLevelRateList { get; set; }

        /// <summary>
        /// 付费会员卡级ID集合
        /// </summary>
        public List<string> VipCardLevelList { get; set; }

        /// <summary>
        /// 付费会员卡级描述集合
        /// </summary>
        public List<string> VipCardLevelDescList { get; set; }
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
