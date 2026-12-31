using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 瀑布流控件
    /// </summary>
    [BsonIgnoreExtraElements]
    public class FlowPageItem : BasePageItem
    {

        /// <summary>
        /// 发布状态：0未发布，1已发布
        /// </summary>
        public int PublishState { get; set; }
        /// <summary>
        /// 标题图片地址
        /// </summary>
        public string TitlePhoto { get; set; }
        /// <summary>
        /// 按钮图片地址
        /// </summary>
        public string BtnPhoto { get; set; }
        /// <summary>
        /// 分类父级ID
        /// </summary>
        public long CategoryID { get; set; }
        /// <summary>
        /// 分类子集ID
        /// </summary>
        public long SubCategoryID { get; set; }

        /// <summary>
        /// 展示数量
        /// </summary>
        public long ExhibitNum { get; set; }

        /// <summary>
        ///CSS属性集，目前有图片圆角与描边。（在模板中，此为编辑项集）
        /// </summary>
        public List<PageBuild.Attribute> Attributes { get; set; }

        /// <summary>
        /// 商品展示样式【默认展示两个,兼容之前的数据，如果等于0或者等于DBNull都算是一行展示两个，其他的按数字表示】
        /// </summary>
        public int ProductDisplayStyle { get; set; }
        /// <summary>
        /// 数据来源【1、团购；2、电商】
        /// </summary>
        public int ProductDataSource { get; set; }
        /// <summary>
        /// 商品展示类型【默认等于2展示二级分类的所有精选分类；等于1时展示一级分类;等于3时展示精选商品聚合分类】
        /// </summary>
        public int ProductShowType { get; set; }

        /// <summary>
        /// 精选商品聚合分类ID
        /// </summary>
        public string ShoppingChoiseClassify { get; set; }

        /// <summary>
        /// 是否打开支付即积分
        /// </summary>
        public bool? IsOpenDefray { get; set; }
        /// <summary>
        /// 支持的应用集合
        /// </summary>
        public List<int> SupportApplyList { get; set; }
        /// <summary>
        /// 支付宝MallID
        /// </summary>
        public string AlipayMallID { get; set; }

        public FlowPageItem()
        {
            // 默认商品一行两个
            ProductDisplayStyle = 2;
            ProductDataSource = 2;
            // 默认展示二级分类的精选分类
            ProductShowType = 2;
            Attributes = new List<PageBuild.Attribute>();
            SupportApplyList = new List<int>();
        }
        public FlowPageItem(PageAsse pageAsse)
        {
            // 默认商品一行两个
            ProductDisplayStyle = 2;
            ProductDataSource = 2;
            // 默认展示二级分类的精选分类
            ProductShowType = 2;
            Attributes = new List<PageBuild.Attribute>();
            PageAsse = pageAsse;
            SupportApplyList = new List<int>();
        }
    }
}
