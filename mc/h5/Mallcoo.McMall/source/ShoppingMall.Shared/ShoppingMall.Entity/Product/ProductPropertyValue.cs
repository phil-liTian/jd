using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 商品品类属性值
    /// </summary>
    public class ProductPropertyValue : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>	     
        public long ID { get; set; }

        /// <summary>
        /// 属性值ID(ProductTypePropertyValue.ID)
        /// </summary>
        public long ProductTypePropertyValueID { get; set; }

        /// <summary>
        /// 属性值名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 属性值自定义名称
        /// </summary>
        public string CustomerName { get; set; }

        /// <summary>
        /// 自己商品属性ID(ProductProperty.ID)
        /// </summary>
        public long ProductPropertyID { get; set; }

        /// <summary>
        /// 关联属性ID(ProductTypeProperty.ID)冗余
        /// </summary>
        public long ProductTypePropertyID { get; set; }

        /// <summary>
        /// 属性名称(ProductProperty.Name)
        /// </summary>
        public string ProductPropertyName { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        ///// <summary>
        ///// 商品属性ID
        ///// </summary>
        //public int PropertyID { get; set; }

        /// <summary>
        /// 是否销售属性
        /// </summary>
        public bool IsSale { get; set; }

        /// <summary>
        /// 是否颜色属性
        /// </summary>
        public bool IsColor { get; set; }

        /// <summary>
        /// 属性值
        /// </summary>
        public string Value { get; set; }

        /// <summary>
        /// 属性值图片
        /// </summary>
        public string ImgUrl { get; set; }

        #region other

        /// <summary>
        /// 状态
        /// </summary>
        public Mallcoo.Lib.Enum.Status Status { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        #endregion

        public ProductPropertyValue()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Mallcoo.Lib.Enum.Status.Normal;
        }
    }
}
