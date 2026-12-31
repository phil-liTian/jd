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
    /// 获取主题配置
    /// </summary>
    public class GetCustomTitleModel
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        public long ID { get; set; }


        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 主题缩略图地址
        /// </summary>
        public string ThumbImg { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 初始使用人数
        /// </summary>
        public long InitialUsedCount { get; set; }

        /// <summary>
        /// 实际使用人数
        /// </summary>
        public long UsedCount { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public int Sort { get; set; }

        /// <summary>
        /// 标签类型 1| 热门 2|上新
        /// </summary>
        public CustomTitleConfigLabelType LabelType { get; set; }

        /// <summary>
        /// 状态 1 草稿 10 下架 20 上架
        /// </summary>
        public CustomTitleConfigStatus ConfigStatus { get; set; }

        /// <summary>
        /// 标签描述
        /// </summary>
        public string LabelTypeDesc {
            get
            {
                return this.LabelType.GetDescription();
            }
        }

        /// <summary>
        /// 状态描述
        /// </summary>
        public string ConfigStatusDesc
        {
            get
            {
                return this.ConfigStatus.GetDescription();
            }
        }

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
