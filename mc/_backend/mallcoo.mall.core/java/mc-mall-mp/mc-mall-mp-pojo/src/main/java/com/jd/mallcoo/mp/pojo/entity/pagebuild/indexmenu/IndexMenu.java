package com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.BasePageItem;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 首页菜单
 * 对应C#: IndexMenu
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "IndexMenu")
public class IndexMenu extends BasePageItem {

    public IndexMenu() {
        setPageAsse(PageAsse.Menu.getCode());
    }

    /**
     * 首页菜单样式，每行几个菜单
     */
    @Field("IndexMenuStyle")
    @JsonProperty("IndexMenuStyle")
    private Integer indexMenuStyle;

    /**
     * 展示效果【1、平铺，2、向左滑动，兼容老数据 等于0或null表示平铺】
     */
    @Field("RevealEffect")
    @JsonProperty("RevealEffect")
    private Integer revealEffect;

    /**
     * 展示行数【值为几代表展示几行】
     */
    @Field("RevealRows")
    @JsonProperty("RevealRows")
    private Integer revealRows;

    /**
     * 属于哪个特有【0、首页；1、个人中心】
     */
    @Field("IndexMenuType")
    @JsonProperty("IndexMenuType")
    private Integer indexMenuType;

    /**
     * 是否有首页菜单背景图
     */
    @Field("HasBackgroundPhoto")
    @JsonProperty("HasBackgroundPhoto")
    private Boolean hasBackgroundPhoto;

    /**
     * 背景选择【1、纯色；2、透明；3、背景图片】
     */
    @Field("BgChoise")
    @JsonProperty("BgChoise")
    private Integer bgChoise;

    /**
     * 首页菜单背景图（已废弃）
     */
    @Deprecated
    @Field("BackgroundPhoto")
    @JsonProperty("BackgroundPhoto")
    private String backgroundPhoto;

    /**
     * 每行按钮个数，0就是自动
     */
    @Field("ButtonNumPerRow")
    @JsonProperty("ButtonNumPerRow")
    private Integer buttonNumPerRow;

    /**
     * 图标
     */
    @Field("Photo")
    @JsonProperty("Photo")
    private String photo;

    /**
     * 宽
     */
    @Field("PhotoWidth")
    @JsonProperty("PhotoWidth")
    private Integer photoWidth;

    /**
     * 高
     */
    @Field("PhotoHeight")
    @JsonProperty("PhotoHeight")
    private Integer photoHeight;

    /**
     * 标题
     */
    @Field("Name")
    @JsonProperty("Name")
    private String name;

    /**
     * 菜单元素集合
     */
    @Field("MenuItemList")
    @JsonProperty("MenuItemList")
    private List<MenuItem> menuItemList;

    /**
     * 商场名字
     */
    @Field("MallName")
    @JsonProperty("MallName")
    private String mallName;

    /**
     * 发布状态：0未发布，1已发布
     */
    @Field("PublishState")
    @JsonProperty("PublishState")
    private Integer publishState;
}
