using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.Service.V1.MemberPlus
{
    /// <summary>
    /// 获取指定商场的付费会员相关配置信息DTO 出参
    /// </summary>
    public class GetConfigByMallIDModel
    {
        /// <summary>
        /// 商场是否可使用付费会员应用（true：可使用，false：不能使用）
        /// </summary>
        public bool IsGranted { get; set; }

        /// <summary>
        /// 商场配置的付费会员名称
        /// </summary>
        public string Name { get; set; }

        #region 协议

        /// <summary>
        /// 展示协议（true：展示，false：不展示）
        /// </summary>
        public bool ShowAgreement { get; set; }

        /// <summary>
        /// 购买协议显示名称
        /// </summary>
        public string AgreementName { get; set; }

        #endregion

        #region 付费会员支持卡等级 新增出参

        /// <summary>
        /// 付费会员简称
        /// </summary>
        public string ShortName { get; set; }

        /// <summary>
        /// 付费会员标签图片URL
        /// </summary>
        public string LableUrl { get; set; }

        /// <summary>
        /// 付费会员卡级信息List
        /// </summary>
        public List<CardLevel> CardLevelList { get; set; }

        #endregion
    }

    /// <summary>
    /// 付费会员卡级信息
    /// </summary>
    public class CardLevel
    {
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 卡级名称
        /// </summary>
        public string CardLevelName { get; set; }
    }
}
