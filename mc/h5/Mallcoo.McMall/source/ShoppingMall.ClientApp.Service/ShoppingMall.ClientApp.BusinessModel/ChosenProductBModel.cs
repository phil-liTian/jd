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
    /// 首页-精选商品
    /// </summary>
    public class ChosenProductBModel 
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
        /// 分类ID(Refer to Collection CategoryChosen)
        /// </summary>
        public long CategoryID { get; set; }

        /// <summary>
        /// 商场ID（Refer to Collection Item）
        /// </summary>
        public long ItemID { get; set; }

        /// <summary>
        /// 商品：商品编码
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 品牌：英文名
        /// </summary>
        public string EName { get; set; }

        /// <summary>
        /// 中文名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 类型标题
        /// </summary>
        public string ModelTitle { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 商城价 (如果是品牌，则Price为null)
        /// </summary>
        public decimal? Price { get; set; }

        /// <summary>
        /// 内容类型（1：商品；2：品牌）
        /// </summary>
        public ContentType ContentType { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 是否在首页显示
        /// </summary>
        public bool IsDisplayOnIndex { get; set; }

        ///// <summary>
        ///// 备注
        ///// </summary>
        //public string Desc { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        #region other
        /// <summary>
        /// 排序
        /// </summary>
        public long Rank { get; set; }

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
