using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.XTD
{
    /// <summary>
    /// xtd绿色聚合页
    /// </summary>
    public class XTDGreenPolymerization : LBaseMPEntity
    {
        /// <summary>
        /// banner
        /// </summary>

        public BannerInfo Banner { get; set; }
        /// <summary>
        /// 选择券
        /// </summary>

        public List<CouponInfo> Coupons { get; set; }
        /// <summary>
        /// 奖励
        /// </summary>

        public string  RewardLink { get; set; }

        /// 双图文模板
        /// </summary>

        public List<GraphicTemplateInfo> DoubleGraphicTemplates { get; set; }
        /// <summary>
        /// 单图文模板
        /// </summary>

        public List<GraphicTemplateInfo> SingleGraphicTemplates { get; set; }
    }
    /// <summary>
    /// 奖励
    /// </summary>
    public class RewardInfo 
    {
        /// <summary>
        /// 奖励链接
        /// </summary>
        public string Link { get; set; }
        /// <summary>
        /// 奖励按钮
        /// </summary>

        public string Button { get; set; }
        /// <summary>
        /// 高亮按钮
        /// </summary>
        public string HighlightButton { get; set; }

    }
    /// <summary>
    /// 
    /// </summary>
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
        public string JumpUrl { get; set; }
        /// <summary>
        /// 系统功能组件-功能名
        /// </summary>
        public string JumpUrlTitle { get; set; }
        /// <summary>
        /// 系统功能组件-res
        /// </summary>
        public string JumpUrlRes { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public class BannerInfo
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
        public string JumpUrl { get; set; }
        /// <summary>
        /// 系统功能组件-功能名
        /// </summary>
        public string JumpUrlTitle { get; set; }
        /// <summary>
        /// 系统功能组件-res
        /// </summary>
        public string JumpUrlRes { get; set; }
    }
    /// <summary>
    /// 券信息
    /// </summary>
    public class CouponInfo 
    {
        /// <summary>
        /// 券模板ID
        /// </summary>
        public long CVRID { get; set; }
        /// <summary>
        /// 券模板编号
        /// </summary>

        public string CVRNO { get; set; }
        /// <summary>
        /// 卡券名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 券类型
        /// </summary>

        public string TypeName { get; set; }

    }
}
