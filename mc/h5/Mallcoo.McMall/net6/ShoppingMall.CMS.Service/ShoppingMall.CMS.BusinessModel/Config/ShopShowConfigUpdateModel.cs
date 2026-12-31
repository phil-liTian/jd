using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Config
{
    /// <summary>
    /// 商户展示列表配置编辑DTO
    /// </summary>
    public class ShopShowConfigUpdateModel
    {
        /// <summary>
        /// 商户展示列表配置数据主键
        /// </summary>
        public long SSLID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户合同编号
        /// </summary>
        public string ContractNo { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// C端商户列表中是否启用该商户（True：启用，False：禁用）
        /// </summary>
        public bool IsShowOnShopList { get; set; }

        /// <summary>
        /// C端商户列表中显示该商户的排序号
        /// </summary>
        public int ShowOnShopListSortNum { get; set; }

        /// <summary>
        /// 是否消费积分
        /// </summary>
        public bool IsConsume { get; set; }

        /// <summary>
        /// 商场审核退款
        /// </summary>
        public bool CanApproveReturn { get; set; }

        /// <summary>
        /// 是否为商场自营商户
        /// </summary>
        public bool IsMallShop { get; set; }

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
