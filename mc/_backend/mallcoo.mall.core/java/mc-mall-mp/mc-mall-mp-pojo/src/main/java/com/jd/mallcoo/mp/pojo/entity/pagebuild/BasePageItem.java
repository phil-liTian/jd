package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.pojo.entity.BaseCommonEntity;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 页面元素基类，设计用来方便页面提交数据：页面传入List<BasePageItem>，根据PageAsse判断属于哪种元素，在list中的次序就是页面展现的次序
 * 对应C#: BasePageItem
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "BasePageItem")
public class BasePageItem extends BaseCommonEntity implements IPageItem {

    /**
     * 首页组件，目前有：首页导航、滚动屏、首页菜单、通用行组件等
     *
     * <p>枚举类型: PageAsse</p>
     */
    @Field("PageAsse")
    @JsonProperty("PageAsse")
    private Integer pageAsse;

    /**
     * 组件ID（根据类型确定在滚屏表、首页菜单表、行组组件表）
     */
    @Field("PageAsseID")
    @JsonProperty("PageAsseID")
    private Long pageAsseID;

    /**
     * 配置应用于哪个平台
     *
     * <p>枚举类型: PlatForm</p>
     */
    @Field("PlatForm")
    @JsonProperty("PlatForm")
    private Integer platForm;

    /**
     * 页面类型
     *
     * <p>枚举类型: PageType</p>
     */
    @Field("PageType")
    @JsonProperty("PageType")
    private Integer pageType;

    /**
     * 背景图
     */
    @Field("BgPhoto")
    @JsonProperty("BgPhoto")
    private String bgPhoto;

    /**
     * 背景色
     */
    @Field("BgColor")
    @JsonProperty("BgColor")
    private String bgColor;

    /**
     * 文字颜色
     */
    @Field("FontColor")
    @JsonProperty("FontColor")
    private String fontColor;

    /**
     * 上边距
     */
    @Field("MarginTop")
    @JsonProperty("MarginTop")
    private Integer marginTop;

    /**
     * 左边距
     */
    @Field("MarginLeft")
    @JsonProperty("MarginLeft")
    private Integer marginLeft;

    /**
     * 右边距
     */
    @Field("MarginRight")
    @JsonProperty("MarginRight")
    private Integer marginRight;

    @Override
    public Integer getPageAsse() {
        return pageAsse;
    }

    @Override
    public void setPageAsse(Integer pageAsse) {
        this.pageAsse = pageAsse;
    }

    @Override
    public Long getPageAsseID() {
        return pageAsseID;
    }

    @Override
    public void setPageAsseID(Long pageAsseID) {
        this.pageAsseID = pageAsseID;
    }
}
