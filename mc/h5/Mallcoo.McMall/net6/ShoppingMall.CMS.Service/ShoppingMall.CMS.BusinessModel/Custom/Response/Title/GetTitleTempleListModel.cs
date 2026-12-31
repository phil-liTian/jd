using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    /// <summary>
    /// 获取主题模板列表
    /// </summary>
    public class GetTitleTempleListModel
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 主题配置ID（CustomTitleConfig表ID）
        /// </summary>
        public long TitleConfigID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 模板缩略图地址
        /// </summary>
        public string TempImg { get; set; }

        /// <summary>
        /// 初始使用人数
        /// </summary>
        public long InitialUsedCount { get; set; }

        /// <summary>
        /// 实际使用人数
        /// </summary>
        public long UsedCount { get; set; }

        /// <summary>
        /// 标签类型 1| 热门 2|上新
        /// </summary>
        public CustomTitleConfigLabelType LabelType { get; set; }


        /// <summary>
        /// 数据状态
        /// </summary>
        public CustomTitleConfigStatus TemplateStatus { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public string TemplateStatusDesc {
            get
            {
                return this.TemplateStatus.GetDescription();
            }
        }

        /// <summary>
        /// 标签描述
        /// </summary>
        public string LabelTypeDesc
        {
            get
            {
                return this.LabelType.GetDescription();
            }
        }

        /// <summary>
        /// 默认徽标ID
        /// </summary>

        public long LabelID { get; set; }

        /// <summary>
        /// 默认徽标名称
        /// </summary>

        public string LabelName { get; set; }

        /// <summary>
        /// 默认徽标名称
        /// </summary>

        public string LabelImgUrl { get; set; }

        /// <summary>
        /// 默认酒标ID
        /// </summary>

        public long LabelBackID { get; set; }

        /// <summary>
        /// 默认酒标名称
        /// </summary>

        public string LabelBackName { get; set; }

        /// <summary>
        /// 默认酒标名称
        /// </summary>

        public string LabelBackImgUrl { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public int Sort { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新者姓名
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
    }
}
