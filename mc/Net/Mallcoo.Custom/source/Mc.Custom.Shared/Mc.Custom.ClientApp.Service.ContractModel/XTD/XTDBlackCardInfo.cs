using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
    /// <summary>
    /// 黑卡聚合页信息
    /// </summary>
    public class XTDBlackCardPageConfig
    {
        /// <summary>
        /// icon
        /// </summary>
        public List<GraphicTemplateInfo> IconList { get; set; }
        /// <summary>
        /// banner
        /// </summary>

        public List<GraphicTemplateInfo> BannerList { get; set; }

        /// <summary>
        /// 是否展示标记
        /// </summary>
        public bool IsShowMark { get; set; } = false;
        /// <summary>
        /// 是不是黑卡会员
        /// </summary>
        public bool IsBlackCard { get; set; } = false;
        /// <summary>
        /// 客服电话
        /// </summary>
        public string ServicePhone { get; set; }
    }
    /// <summary>
    /// 黑卡聚合页
    /// </summary>
    public class BlackCardInfo 
    {
        /// <summary>
        /// 标签ID
        /// </summary>
        public long? TagID { get; set; }
        /// <summary>
        /// 黑卡卡级ID
        /// </summary>
        public long? CardID { get; set; }
    }
    /// <summary>
    /// 判断是不是黑卡
    /// </summary>
    public class CheckBlackCard 
    {

        /// <summary>
        /// 是不是黑卡会员
        /// </summary>
        public bool IsBlackCard { get; set; } = false;
        /// <summary>
        /// 升级时间
        /// </summary>

        public DateTime? UpgradeTime { get; set; }
        /// <summary>
        /// 是否荣耀黑卡
        /// </summary>
         public bool IsGloryBlackCard { get; set; }

    }
}
