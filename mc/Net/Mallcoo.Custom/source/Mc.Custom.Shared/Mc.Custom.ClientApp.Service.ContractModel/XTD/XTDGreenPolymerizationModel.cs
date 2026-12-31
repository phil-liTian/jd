using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
    public class XTDGreenPolymerizationModel
    {
        /// <summary>
        /// banner图片
        /// </summary>

        public string BannerPicture { get; set; }
        /// <summary>
        /// Banner标题
        /// </summary>
        public string BannerTitle { get; set; }
        /// <summary>
        /// Banner链接
        /// </summary>

        public string BannerLink { get; set; }
        /// <summary>
        /// 奖励链接
        /// </summary>
        public string RewardLink { get; set; }
        /// <summary>
        /// 双图文模板
        /// </summary>

        public List<GraphicTemplateInfo> DoubleGraphicTemplates { get; set; }
        /// <summary>
        /// 单图文模板
        /// </summary>

        public List<GraphicTemplateInfo> SingleGraphicTemplates { get; set; }
        /// <summary>
        /// 券核销次数
        /// </summary>

        public long CouponUseCount { get; set; }
    }

    public class GraphicTemplateInfo 
    {
        /// <summary>
        /// 图片
        /// </summary>
        public string Picture { get; set; }
        /// <summary>
        /// 标题
        /// </summary>

        public string Title { get; set; }
        /// <summary>
        /// 跳转链接
        /// </summary>

        public string Link { get; set; }
    }

}
