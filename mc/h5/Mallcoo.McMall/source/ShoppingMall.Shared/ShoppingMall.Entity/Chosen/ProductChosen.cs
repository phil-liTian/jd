using MongoDB.Bson.Serialization.Attributes;
using Mallcoo.Lib.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.Enum;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 首页-精选商品
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ProductChosen : Repository.IEntity.IAutoIncr<long>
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
        [Obsolete("废弃，不再使用此列")]
        public string ModelTitle { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 市场价
        /// </summary>
        public decimal MarketPrice { get; set; }

        /// <summary>
        /// 默认价格
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 默认积分
        /// </summary>
        public decimal Point { get; set; }

        /// <summary>
        /// 内容类型（1：商品；2：品牌）
        /// </summary>
        public ContentType ContentType { get; set; }

        /// <summary>
        /// 精选 - 商品 -类型(1：商品:2：广告位展示)
        /// </summary>
        public ItemType Type { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 是否在首页显示
        /// </summary>
        public bool IsDisplayOnIndex { get; set; }

        /// <summary>
        /// 对应关系来源
        /// </summary>
        public Enum.ProductSource ProductSource { get; set; }

        /// <summary>
        /// 关联主键ID【有值表示从公共库创建】
        /// </summary>
        public long LinkedID { get; set; }

        /// <summary>
        /// 是否跟随商品信息
        /// </summary>
        [Obsolete("废弃，全部跟着商品走")]
        public bool IsFollowProduct { get; set; }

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
        /// 推荐位 打开内容ID
        /// </summary>
        public long SysfunctionResID { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public ProductChosen()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Rank = 1;
            Status = Status.Normal;
        }
    }
}
