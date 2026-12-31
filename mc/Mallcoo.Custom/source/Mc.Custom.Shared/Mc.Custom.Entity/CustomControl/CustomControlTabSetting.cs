using Mc.Custom.Enum.CustomControl;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.CustomControl
{
    /// <summary>
    /// 定制Tab插件设置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CustomControlTabSetting : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        public long MallID { get; set; }
        public List<CustomControlTabModel> Items { get; set; }
    }

    public class CustomControlTabModel
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }


        /// <summary>
        /// 默认图片
        /// </summary>
        public string DefaultIcon { get; set; }
        /// <summary>
        /// 选中图片
        /// </summary>
        public string HighlightIcon { get; set; }

        /// <summary>
        /// 数据来源 5 ，电商
        /// </summary>
        public TabControlDataSourceEnum DataSource { get; set; }
        /// <summary>
        /// 子选项
        /// </summary>
        public string SubDataSource { get; set; }
        /// <summary>
        /// 子选项
        /// </summary>
        public int SubDataID { get; set; }

        /// <summary>
        /// 展示方式 1|一行一个,2|一行两个,3|一行三个
        /// </summary>
        public int ShowType { get; set; }

        /// <summary>
        /// 显示数量
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public SortEnum Sort { get; set; }
    }



    public class ShoppingListResponse
    {
        public int m { get; set; }
        public string e { get; set; }
        public ShoppingListModel d { get; set; }
    }

    public class ShoppingListModel
    {
        public List<ProductCategoryModel> ProductCategoryList { get; set; }

    }

    public class ProductCategoryModel
    {
        public int ID { get; set; }
        public int MallID { get; set; }
        public object ChosenCategoryItemList { get; set; }
        public string Name { get; set; }
        public int ContentType { get; set; }
        public int DisplayType { get; set; }
        public int DisplayOnIndexCount { get; set; }
        public object Photo { get; set; }
        public object Desc { get; set; }
        public int ParentID { get; set; }
        public string Photo_Decorate { get; set; }
    }




}
