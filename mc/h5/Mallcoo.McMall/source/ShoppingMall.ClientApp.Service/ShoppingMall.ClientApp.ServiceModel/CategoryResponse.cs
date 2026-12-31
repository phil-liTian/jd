using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    public class CategoryList
    {
        public List<ProductTypeSModel> GetProductTypeList { get; set; }

        public List<CustomerCategorySModel> GetCustomerCategoryList { get; set; }
    }

    #region 商场 商品类型 ProductTypeSModel
    /// <summary>
    /// 商场 商品类型
    /// </summary>
    public class ProductTypeSModel
    {
        /// <summary>
        /// 商品类目主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 是否有下级节点
        /// </summary>
        public bool IsParent { get; set; }

        /// <summary>
        /// 商品类目名称
        /// </summary>
        public string Name { get; set; }

        public long PositionTypeBasicID { get; set; }

        /// <summary>
        /// 上级商品类目编号 第一级 ParentID=0
        /// </summary>
        public long ParentPositionTypeBasicID { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Mallcoo.Lib.Enum.Status Status { get; set; }
    }
    #endregion

    /// <summary>
    /// 用户端商品分类
    /// </summary>
    public class CustomerCategorySModel
    {
        /// <summary>
        /// 客户端商品类目主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 是否有下级节点
        /// </summary>
        public bool IsParent { get; set; }

        /// <summary>
        /// 商品类目名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 上级商品类目编号 第一级 ParentID=0
        /// </summary>
        public long ParentID { get; set; }

        /// <summary>
        /// 推荐位 图片
        /// </summary>
        public string Picture { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 是否支持跳转其他链接（true：支持）
        /// </summary>
        public bool IsSupportJumpOtherUrl { get; set; }

        /// <summary>
        /// 推荐位 打开内容ID
        /// </summary>
        public long SysfunctionResID { get; set; }

        /// <summary>
        /// 推荐位 打开内容Url
        /// </summary>
        public string SysfunctionResUrl { get; set; }

        /// <summary>
        /// 商品分类列表
        /// </summary>
        public List<long> ProductTypeIDList { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Mallcoo.Lib.Enum.Status Status { get; set; }
    }
}
