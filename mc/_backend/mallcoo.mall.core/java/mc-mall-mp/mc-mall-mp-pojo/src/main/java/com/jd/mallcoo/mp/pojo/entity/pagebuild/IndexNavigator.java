package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 导航条
 * 对应C#: IndexNavigator
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "IndexNavigator")
public class IndexNavigator extends BasePageItem implements ISysfunctionRes {

    public IndexNavigator() {
        setPageAsse(PageAsse.Navigator.getCode());
    }

    /**
     * 首页导航左侧功能样式
     */
    @Field("NaviLeftStyle")
    @JsonProperty("NaviLeftStyle")
    private Integer naviLeftStyle = 0;

    /**
     * 左侧功能对齐：1|左，2|中
     */
    @Field("NaviLeftAlign")
    @JsonProperty("NaviLeftAlign")
    private Integer naviLeftAlign;

    /**
     * 首页导航左侧功能图片
     */
    @Field("NaviLeftPhoto")
    @JsonProperty("NaviLeftPhoto")
    private String naviLeftPhoto;

    /**
     * 首页导航左侧功能文本内容
     */
    @Field("NaviLeftText")
    @JsonProperty("NaviLeftText")
    private String naviLeftText;

    /**
     * 首页导航右侧功能样式
     */
    @Field("NaviRightStyle")
    @JsonProperty("NaviRightStyle")
    private Integer naviRightStyle = 0;

    /**
     * 选功能按钮之后的具体功能：1|扫一扫，2|个人中心
     */
    @Field("NaviRightCustomerButton")
    @JsonProperty("NaviRightCustomerButton")
    private Integer naviRightCustomerButton;

    /**
     * 首页导航右侧功能--图片（自定义按钮）
     */
    @Field("NaviRightPhoto")
    @JsonProperty("NaviRightPhoto")
    private String naviRightPhoto;

    /**
     * 首页导航右侧功能--图片（自定义按钮）对应的系统功能ID（此字段不再使用，改为继续接口ISysfunctionRes，便于统一处理）
     *
     * @deprecated 已废弃，改用 {@link #sysfunctionResID}
     */
    @Deprecated
    @Field("NaviRightSysfunctionResID")
    @JsonProperty("NaviRightSysfunctionResID")
    private Long naviRightSysfunctionResID;

    /**
     * 系统功能资源ID
     */
    @Field("SysfunctionResID")
    @JsonProperty("SysfunctionResID")
    private Long sysfunctionResID;

    /**
     * 系统功能结果描述
     */
    @Field("ResDesc")
    @JsonProperty("ResDesc")
    private String resDesc;

    /**
     * 链接URL
     */
    @Field("Url")
    @JsonProperty("Url")
    private String url;

    /**
     * 打开方式
     */
    @Field("TarOption")
    @JsonProperty("TarOption")
    private Integer tarOption;

    /**
     * 是否开启导航悬浮
     */
    @Field("IsNaviFloat")
    @JsonProperty("IsNaviFloat")
    private Boolean isNaviFloat;

    /**
     * 是否开启侧边栏
     */
    @Field("HasSideBar")
    @JsonProperty("HasSideBar")
    private Boolean hasSideBar;

    /**
     * 侧边栏样式
     */
    @Field("SideBar")
    @JsonProperty("SideBar")
    private Integer sideBar;

    /**
     * 是否竖向导航
     */
    @Field("IsVertical")
    @JsonProperty("IsVertical")
    private Boolean isVertical;

    /**
     * 是否自定义侧边栏菜单图标
     */
    @Field("IsCustomerSideBarMenuIcon")
    @JsonProperty("IsCustomerSideBarMenuIcon")
    private Boolean isCustomerSideBarMenuIcon;

    /**
     * 侧边栏菜单打开图标
     */
    @Field("SideBarOpenIcon")
    @JsonProperty("SideBarOpenIcon")
    private String sideBarOpenIcon;

    /**
     * 侧边栏菜单关闭图标
     */
    @Field("SideBarCloseIcon")
    @JsonProperty("SideBarCloseIcon")
    private String sideBarCloseIcon;

    /**
     * 侧边栏顶部样式
     */
    @Field("SideBarTopStyle")
    @JsonProperty("SideBarTopStyle")
    private Integer sideBarTopStyle;

    /**
     * 顶部图片
     */
    @Field("SideBarTopPhoto")
    @JsonProperty("SideBarTopPhoto")
    private String sideBarTopPhoto;

    /**
     * 侧边栏按钮样式
     */
    @Field("SideBarButtonStyle")
    @JsonProperty("SideBarButtonStyle")
    private Integer sideBarButtonStyle;

    /**
     * 功能按钮列表
     */
    @Field("SideBarButtonList")
    @JsonProperty("SideBarButtonList")
    private List<FunctionButton> sideBarButtonList;

    /**
     * 内容编辑
     */
    @Field("SideBarContent")
    @JsonProperty("SideBarContent")
    private String sideBarContent;

    /**
     * 选择的商场集合列表
     */
    @Field("MallIDList")
    @JsonProperty("MallIDList")
    private List<Long> mallIDList;

    /**
     * 侧边栏样式4内容
     */
    @Field("SideBarStyle4Content")
    @JsonProperty("SideBarStyle4Content")
    private String sideBarStyle4Content;

    /**
     * 发布状态：0未发布，1已发布
     */
    @Field("PublishState")
    @JsonProperty("PublishState")
    private Integer publishState;

}
