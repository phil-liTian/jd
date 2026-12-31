using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    /// <summary>
    /// 获取模板信息接口
    /// </summary>
    public class GetTitleTempleModel
    {
        /// <summary>
        /// 主键Id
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
        /// 标签类型 1| 热门 2|上新
        /// </summary>
        public CustomTitleConfigLabelType LabelType { get; set; }


        /// <summary>
        /// 默认徽标ID
        /// </summary>

        public long LabelID { get; set; }

        /// <summary>
        /// 默认酒标ID
        /// </summary>

        public long LabelBackID { get; set; }

        /// <summary>
        /// 默认寄语
        /// </summary>
        public string DefaultWish { get; set; }

        /// <summary>
        /// 详情介绍
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public int Sort { get; set; }
    }
}
