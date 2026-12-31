using Mallcoo.Lib.Enum;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel
{
    /// <summary>
    /// 首页-精选商品分类
    /// </summary>
    public class ChosenProductCategoryBModel
    {
        /// <summary>
        /// 编号
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 中文名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 内容类型（1：商品；2：品牌）
        /// </summary>
        public ContentType ContentType { get; set; }

        /// <summary>
        /// 展现方式（1：矩阵；2：图文；3：大图）
        /// </summary>
        public DisplayType DisplayType { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 是否是最小的分类（最小的分类无法再分，分类下只能关联商品）
        /// </summary>
        public bool IsSmallest { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public long Rank { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 父类ID
        /// </summary>
        public long ParentID { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        #region other
        /// <summary>
        /// 记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }
        #endregion
    }
}
