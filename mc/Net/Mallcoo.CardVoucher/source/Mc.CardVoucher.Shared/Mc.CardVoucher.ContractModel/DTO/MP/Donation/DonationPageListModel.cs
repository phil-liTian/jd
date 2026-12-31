using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.Donation
{
    /// <summary>
    /// 券转赠记录页面 列表返回结果Model
    /// </summary>
    public class DonationPageListResponse
    {
        /// <summary>
        /// 列表Model集合
        /// </summary>
        public List<DonationPageListModel> DonationPageList { get; set; }

        /// <summary>
        /// 总条数
        /// </summary>
        public long Count { get; set; }
    }

    /// <summary>
    /// 券转赠记录页面 列表Model
    /// </summary>
    public class DonationPageListModel
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 券模板ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 券模板编号
        /// </summary>
        public string CVRNo { get; set; }

        /// <summary>
        /// 券ID
        /// </summary>
        public long CVIID { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string CVIName { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 使用状态（单券状态）
        /// </summary>
        public UseCouponState UseState { get; set; }

        /// <summary>
        /// 转赠标识号（全表唯一）
        /// </summary>
        public string DonationNo { get; set; }

        #region 用户相关信息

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
        /// 受赠领取时间
        /// </summary>
        public DateTime AcceptTime { get; set; }

        /// <summary>
        /// 转赠状态
        /// </summary>
        public DonationState DonationState { get; set; }

        /// <summary>
        /// 券平台类别（1：猫酷券）
        /// </summary>
        public int PlatformType { get; set; }

        #region 层级
        /// <summary>
        /// 券所属层级
        /// </summary>
        public LevelType LevelType { get; set; }
        #endregion

        #region 基础属性
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        #endregion
    }
}
