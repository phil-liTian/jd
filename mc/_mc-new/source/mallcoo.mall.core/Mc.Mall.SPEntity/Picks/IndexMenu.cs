using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 首页菜单
    /// </summary>
    [BsonIgnoreExtraElements]
    public class IndexMenu : BasePageItem
    {
        /// <summary>
        /// 首页菜单样式，每行几个菜单
        /// </summary>
        public IndexMenuStyle? IndexMenuStyle { get; set; }

        /// <summary>
        /// 展示效果【1、平铺，2、向左滑动，兼容老数据 等于0或null表示平铺】
        /// </summary>
        public int RevealEffect { get; set; }

        /// <summary>
        /// 展示行数【值为几代表展示几行】
        /// </summary>
        public int RevealRows { get; set; }

        /// <summary>
        /// 属于哪个特有【0、首页；1、个人中心】
        /// </summary>
        public int IndexMenuType { get; set; }

        /// <summary>
        /// 是否有首页菜单背景图
        /// </summary>
        public bool HasBackgroundPhoto { get; set; }
        /// <summary>
        /// 背景选择【1、纯色；2、透明；3、背景图片】
        /// </summary>
        public int BgChoise { get; set; } = 1;
        /// <summary>
        /// 首页菜单背景图（已废弃，以通用BgPhoto代替）
        /// </summary>
        [Obsolete]
        public string BackgroundPhoto { get; set; }

        /// <summary>
        /// 每行按钮个数，0就是自动
        /// </summary>
        public int ButtonNumPerRow { get; set; }

        #region 兼容个人中心的总标题
        /// <summary>
        /// 图标
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 宽
        /// </summary>
        public int PhotoWidth { get; set; }
        /// <summary>
        /// 高
        /// </summary>
        public int PhotoHeight { get; set; }

        /// <summary>
        ///标题
        /// </summary>
        public string Name { get; set; }
        #endregion

        /// <summary>
        /// 菜单元素集合
        /// </summary>
        public List<MenuItem> MenuItemList { get; set; }

        /// <summary>
        ///商场名字
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 发布状态：0未发布，1已发布
        /// </summary>
        public int PublishState { get; set; }

        /// <summary>
        /// 构造
        /// </summary>
        public IndexMenu()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            RevealEffect = 1;
            PageAsse = PageAsse.Menu;
        }
    }


    /// <summary>
    /// 菜单元素
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MenuItem : ISysfunctionRes
    {
        /// <summary>
        /// 图标
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 宽
        /// </summary>
        public int PhotoWidth { get; set; }
        /// <summary>
        /// 高
        /// </summary>
        public int PhotoHeight { get; set; }

        /// <summary>
        ///名称（主题）
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 系统功能资源ID
        /// </summary>
        public long SysfunctionResID { get; set; }
        /// <summary>
        /// 系统功能结果描述，如优惠>优惠分类>餐饮优惠，或自定义链接URL（页面上也叫打开内容）
        /// </summary>
        public string ResDesc { get; set; }
        public Enum.MSysfunctionList? TarOption { get; set; }

        /// <summary>
        /// 目标也类型（类别）
        /// </summary>
        [Obsolete]
        public TargetPageType TargetPageType { get; set; }

        /// <summary>
        /// 活动类型
        /// </summary>
        [Obsolete]
        public ActivityType Type { get; set; }

        /// <summary>
        /// 活动类型下属的分类ID
        /// </summary>
        [Obsolete]
        public long CategoryID { get; set; }

        /// <summary>
        /// 活动类型下属的分类名称
        /// </summary>
        [Obsolete]
        public string CategoryName { get; set; }

        /// <summary>
        /// 活动类型下属的分类ID(二级分类)
        /// </summary>
        [Obsolete]
        public long SubCategoryID { get; set; }

        /// <summary>
        /// 活动类型下属的分类名称(二级分类)
        /// </summary>
        [Obsolete]
        public string SubCategoryName { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        [Obsolete]
        public long ActivityID { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        [Obsolete]
        public string ActivityName { get; set; }

        /// <summary>
        /// 链接地址
        /// </summary>
        [Obsolete]
        public string Url { get; set; }

        /// <summary>
        /// 链接列表
        /// </summary>
        public List<CustomUrl> CustomUrls { get; set; }
        /// <summary>
        /// 描述信息
        /// </summary>
        public string Remarks { get; set; } = "";
    }
    public class CustomUrl
    {
        /// <summary>
        /// 链接
        /// </summary>
        public CustomUrlType CustomUrlType { get; set; }

        /// <summary>
        /// 链接地址
        /// </summary>
        public string Path { get; set; }
    }
}
