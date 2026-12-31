using Mc.Mall.Enum.PageBuild;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity.PageBuild
{
    [BsonIgnoreExtraElements]
    public class Row : BasePageItem
    {
        /// <summary>
        /// 模板ID。AppTemplete表的ID
        /// </summary>
        public long TemplateID { get; set; }
        /// <summary>
        /// 模板指定class，用于模板样式控制，如temp1
        /// </summary>
        public string TmplClass { get; set; }

        /// <summary>
        /// Row级别的CSS属性集，目前有上边距、左右边距、图片间隔。（在模板中，此为编辑项集）
        /// </summary>
        public List<Attribute> Attributes { get; set; }

        /// <summary>
        /// 模板高度【默认高度,可输入】
        /// </summary>
        public int TempHeight { get; set; }

        /// <summary>
        /// 块集合。Block对应thumb（<div class="thumb">）
        /// </summary>
        public List<Block> Blocks { get; set; }

        /// <summary>
        /// 发布状态：0未发布，1已发布
        /// </summary>
        public int PublishState { get; set; }

        /// <summary>
        /// 模板图文迁移前的ID
        /// </summary>
        public long TempleteActivityID { get; set; }

        /// <summary>
        /// 文字悬浮（目前用于大图文和双图文浮动）
        /// </summary>
        public bool IsTextFloat { get; set; }
        /// <summary>
        /// 左图对齐方式 1、垂直居中对齐 2、底部对齐
        /// </summary>
        public long AlignType { get; set; }

        public Row()
        {
            PageAsse = Enum.PageAsse.Row;
        }
    }



    /// <summary>
    /// 块。Block对应thumb（<div class="thumb">）
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Block
    {
        /// <summary>
        /// 参数集。编辑项集，标题/副标题/备注/图片/链接等。
        /// 列表中同一VariableType仅出现一次
        /// </summary>
        public List<Variable> Variables { get; set; }

        /// <summary>
        /// block类型，静态结构、动态结构、标题结构等
        /// </summary>
        public BlockType BlockType { get; set; }


        /// <summary>
        /// 图文内容，单图文只有一条数据，动态列表有一条或多条数据
        /// </summary>
        public List<Content> Contents { get; set; }

        /// <summary>
        /// 动画效果
        /// </summary>
        public Animation Animation { get; set; }

        
    }

    /// <summary>
    /// 图文内容
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Content : ISysfunctionRes
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        public string Data_Title{get;set;}

        /// <summary>
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 图片（宽）
        /// </summary>
        public int? Width { get; set; }

        /// <summary>
        /// 图片（高）
        /// </summary>
        public int? Height { get; set; }

        /// <summary>
        /// C端展现展现的图片宽
        /// </summary>
        public int DisplayWidth { get; set; }

        /// <summary>
        /// C端展现展现的图片高
        /// </summary>
        public int DisplayHeight { get; set; }

        #region 打开内容
        /// <summary>
        /// 系统功能资源ID
        /// </summary>
        public long SysfunctionResID { get; set; }
        /// <summary>
        /// 系统功能结果描述，如优惠>优惠分类>餐饮优惠，或自定义链接URL（页面上也叫打开内容）
        /// </summary>
        public string ResDesc { get; set; }
        public string Url { get; set; }
        public Enum.MSysfunctionList? TarOption { get; set; }
        #endregion

        /// <summary>
        /// 活动开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? StartTime { get; set; }
        /// <summary>
        /// 活动结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? EndTime { get; set; }
        /// <summary>
        /// 倒计时结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? CountDownTime { get; set; }
    }

    /// <summary>
    /// 内容项参数，控制存在哪些编辑项，编辑项默认值、约束（如可图片尺寸）
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Variable
    {
        /// <summary>
        ///内容项，Title/SubTitle/Remark/Img等等
        /// </summary>
        public VariableType VarType { get; set; }

        /// <summary>
        /// 内容项CSS属性集
        /// </summary>
        public List<Attribute> Attributes { get; set; }

        /// <summary>
        /// 图片约束
        /// </summary>
        public ImgConstraint ImgConstraint { get; set; }
    }

    /// <summary>
    /// CSS属性
    /// 非CSS属性不建议保存在此处
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Attribute
    {
        /// <summary>
        /// 属性名。margin-top/margin-left/margin-right/color/font-size/自定义组合样式（图片分割）等等
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 属性值（在模板中，这个就是默认值）
        /// </summary>
        public string Value { get; set; }
    }

    /// <summary>
    /// 上传图片约束，限宽高、大小、约束说明等
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ImgConstraint
    {
        /// <summary>
        /// whType宽高限制方式：0|不限，1|精确限宽高(如width=100,height==50)，2|精确限宽，3|精确限高，11|限宽高以内，12|限宽以内，13|限高以内；
        /// </summary>
        public ImgWhType WhType { get; set; }
        /// <summary>
        /// 限宽
        /// </summary>
        public int Width { get; set; }
        /// <summary>
        /// 限高
        /// </summary>
        public int Height { get; set; }
        /// <summary>
        /// 建议宽
        /// </summary>
        public int SugWidth { get; set; }
        /// <summary>
        /// 建议高
        /// </summary>
        public int SugHeight { get; set; }
        /// <summary>
        /// C端展现的图片宽
        /// </summary>
        public int DisplayWidth { get; set; }
        /// <summary>
        /// C端展现展现的图片高
        /// </summary>
        public int DisplayHeight { get; set; }
        /// <summary>
        /// 大小(MB)|小于1将显示为KB。比如要800KB，可以输入0.8
        /// </summary>
        public double Size { get; set; }
        /// <summary>
        /// 自定义约束说明，空值将采用自动生成
        /// </summary>
        public string Remark { get; set; }
    }

    /// <summary>
    /// 动画效果
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Animation
    {
        /// <summary>
        /// 水平滑动每次展现的图片个数
        /// </summary>
        public int SlideCount { get; set; }
        /// <summary>
        /// 滑动方向
        /// </summary>
        public SlideDirection Direction { get; set; }
    }
}
