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
    /// 导航条
    /// </summary>
    [BsonIgnoreExtraElements]
    public class IndexNavigator: BasePageItem, ISysfunctionRes
    {
        #region 左侧功能
        /// <summary>
        /// 首页导航左侧功能样式
        /// </summary>
        public PageNaviLeftStyle NaviLeftStyle { get; set; }
        /// <summary>
        /// 左侧功能对齐：1|左，2|中
        /// </summary>
        public int NaviLeftAlign { get; set; }
        /// <summary>
        /// 首页导航左侧功能图片
        /// </summary>
        public string NaviLeftPhoto { get; set; }
        /// <summary>
        /// 首页导航左侧功能文本内容
        /// </summary>
        public string NaviLeftText { get; set; }
        #endregion


        #region 右侧功能
        /// <summary>
        /// 首页导航右侧功能样式
        /// </summary>
        public PageNaviRightStyle NaviRightStyle { get; set; }
        /// <summary>
        /// 选功能按钮之后的具体功能：1|扫一扫，2|个人中心
        /// </summary>
        public int NaviRightCustomerButton { get; set; }
        /// <summary>
        /// 首页导航右侧功能--图片（自定义按钮）
        /// </summary>
        public string NaviRightPhoto { get; set; }
        /// <summary>
        /// 首页导航右侧功能--图片（自定义按钮）对应的系统功能ID（此字段不再使用，改为继续接口ISysfunctionRes，便于统一处理）
        /// </summary>
        [Obsolete]
        public long NaviRightSysfunctionResID { get; set; }
        public long SysfunctionResID { get; set; }
        public string ResDesc { get; set; }
        public string Url { get; set; }
        public Enum.MSysfunctionList? TarOption { get; set; }
        #endregion


        #region 导航悬浮

        /// <summary>
        /// 是否开启导航悬浮
        /// </summary>
        public bool IsNaviFloat { get; set; }

        #endregion


        #region 侧边栏
        /// <summary>
        /// 是否开启侧边栏
        /// </summary>
        public bool HasSideBar { get; set; }
        /// <summary>
        /// 侧边栏样式
        /// </summary>
        public PageSideBar? SideBar { get; set; }

        /// <summary>
        /// 是否竖向导航
        /// </summary>
        public bool? IsVertical { get; set; }

        /// <summary>
        /// 是否自定义侧边栏菜单图标，false为默认
        /// </summary>
        public bool IsCustomerSideBarMenuIcon { get; set; }
        /// <summary>
        /// 侧边栏菜单打开图标
        /// </summary>
        public string SideBarOpenIcon { get; set; }
        /// <summary>
        /// 侧边栏菜单关闭图标
        /// </summary>
        public string SideBarCloseIcon { get; set; }

        /// <summary>
        /// 侧边栏顶部样式
        /// </summary>
        public PageSideBarTopStyle? SideBarTopStyle { get; set; }

        /// <summary>
        /// 顶部图片
        /// </summary>
        public string SideBarTopPhoto { get; set; }

        public PageSideBarButtonStyle SideBarButtonStyle { get; set; }

        /// <summary>
        /// 功能按钮列表
        /// </summary>
        public List<FunctionButton> SideBarButtonList { get; set; }
        /// <summary>
        /// 内容编辑
        /// </summary>
        public string SideBarContent { get; set; }

        /// <summary>
        /// 选择的商场集合列表
        /// </summary>
        public List<long> MallIDList { get; set; }

        /// <summary>
        /// 内容编辑
        /// </summary>
        public string SideBarStyle4Content { get; set; }


        #endregion

        /// <summary>
        /// 发布状态：0未发布，1已发布
        /// </summary>
        public int PublishState { get; set; }

        public IndexNavigator()
        {
            PageAsse = PageAsse.Navigator;
        }
    }
}
