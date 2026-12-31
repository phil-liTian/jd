using Mc.ClientUser.Service.ContractModel;
using Mc.MemberPro.ContractModel.Service.V1.MemberPlus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.CMS.WebSite.Models
{
    /// <summary>
    /// 会员卡级列表模型
    /// </summary>
    public class CardLevelModel
    {
        /// <summary>
        /// 商场基础会员列表
        /// </summary>
        public List<MemberCardConfigModel> MallCardLevelList { get; set; }

        /// <summary>
        /// 付费会员基础配置
        /// </summary>
        public GetConfigByMallIDModel MemberCardConfig { get; set; }
    }
}