using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.Donation
{
    /// <summary>
    /// 券转赠记录列表分页Request
    /// </summary>
    public class DonationPageListView
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 券ID（后台通过 VCode 查询券表得来）
        /// </summary>
        public long CouponID { get; set; }

        /// <summary>
        /// 券渠道（猫酷券、微信券、……）
        /// </summary>
        public int PlatformType { get; set; }

        /// <summary>
        /// 商场券模板ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public CardVoucherType Type { get; set; }

        #region 用户相关信息查询

        #region 赠与人
        /// <summary>
        /// 赠与人UID
        /// </summary>
        public long BestowUserID { get; set; }

        /// <summary>
        /// 赠与人手机号
        /// </summary>
        public string BestowMobile { get; set; }
        #endregion

        #region 受赠人
        /// <summary>
        /// 赠与人UID
        /// </summary>
        public long AcceptUserID { get; set; }

        /// <summary>
        /// 赠与人手机号
        /// </summary>
        public string AcceptMobile { get; set; }
        #endregion

        #endregion

        /// <summary>
        /// 转赠状态
        /// </summary>
        public DonationState DonationState { get; set; }

        /// <summary>
        /// 所属方类别（查询用）
        /// </summary>
        public BlevelType BlevelType { get; set; }

        /// <summary>
        /// 当前页码
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 显示条数
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public DonationPageListView()
        {
            PageSize = 10;
            PageIndex = 1;
        }
    }
}
