using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repository.IEntity;
using ShoppingMall.Enum;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 首页-精选商品分类
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ProductChosenCategory : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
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
        /// 装饰图
        /// </summary>
        public string Photo_Decorate { get; set; }

        /// <summary>
        /// 是否是最小的分类（最小的分类无法再分，分类下只能关联商品）
        /// </summary>
        public bool IsSmallest { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 父类ID
        /// </summary>
        public long ParentID { get; set; }

        /// <summary>
        /// 是否在首页显示（true：在首页展示）
        /// </summary>
        public bool IsDisplayOnIndex { get; set; }

        /// <summary>
        /// 首页展示条数
        /// </summary>
        public int DisplayOnIndexCount { get; set; }

        /// <summary>
        /// 对应关系来源
        /// </summary>
        public Enum.ProductSource ProductSource { get; set; }

        /// <summary>
        /// 关联主键ID【有值表示从公共库同步过来】
        /// </summary>
        public long LinkedID { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        #region other
        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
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
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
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

        /// <summary>
        /// 构造函数
        /// </summary>
        public ProductChosenCategory()
        {
            IsSmallest = true;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Rank = 1;
            Status = Status.Normal;
            DisplayType = DisplayType.Matrix;
            ContentType = ContentType.Item;
        }
    }
}
