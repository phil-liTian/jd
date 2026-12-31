using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XC
{
    public class CardDetail
    {
        /// <summary>
        /// 卡等级
        /// </summary>
        public CardLevel CardLevel { get; set; }
        /// <summary>
        /// 卡title
        /// </summary>
        public string CardTitle { get; set; }
        /// <summary>
        /// 卡图片
        /// </summary>
        public string CardImg { get; set; }
        /// <summary>
        /// 升级条件
        /// </summary>
        public string UpgradeTitle { get; set; }
        /// <summary>
        /// 等级特权
        /// </summary>
        public List<Hierarchical> Hierarchicals { get; set; } = new List<Hierarchical>();
    }
    public class Hierarchical
    {
        /// <summary>
        /// 特权名称
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 特权图标
        /// </summary>
        public string HierarchicalIco { get; set; }
        /// <summary>
        /// 点击跳转的外部链接
        /// </summary>
        public string OutLink { get; set; }
        /// <summary>
        /// 内容
        /// </summary>
        public string Content { get; set; }
    }
   /// <summary>
   /// 新城吾悦自定义会员权益配置
   /// </summary>
    public class XCWY_CustomRightsConfig
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long Mallid { get; set; }
        /// <summary>
        /// 一级分类id
        /// </summary>
        public long CategoryID { get; set; }
        /// <summary>
        /// 卡等级对应二级分类id
        /// </summary>
        public Dictionary<CardLevel, LevelDIC> CardToSubCategoryID { get; set; }
    }
    public class LevelDIC
    {
        /// <summary>
        /// 分类id
        /// </summary>
        public long Categoryid { get; set; }
        /// <summary>
        /// 升级条件title
        /// </summary>
        public string Uptitle { get; set; }
        /// <summary>
        /// 是否展示
        /// </summary>
        public bool? IsShow { get; set; }
        public bool getIsShow()
        {
            if (IsShow.HasValue)
            {
                return IsShow.Value;
            }
            else
            {
                return true;
            }
        }
    }
}
