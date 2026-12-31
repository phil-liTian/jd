package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 页面元素
 */
@Data
public class PageItem implements IPageItem {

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
    private Long pageAsseId;

    /**
     * @deprecated 已废弃
     */
    @Deprecated
    @Field("PageAsseName")
    @JsonProperty("PageAsseName")
    private String pageAsseName;

    public PageItem(Integer pageAsse, Long pageAsseID) {
        this.pageAsse=pageAsse;this.pageAsseId=pageAsseID;
    }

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
        return pageAsseId;
    }

    /**
     * 获取组件ID（别名）
     */
    public Long getPageAsseId() {
        return pageAsseId;
    }

    @Override
    public void setPageAsseID(Long pageAsseID) {
        this.pageAsseId = pageAsseID;
    }

    public PageItem() {
    }

    public PageItem(Integer pageAsseCode) {
        if (pageAsseCode != null) {
            this.pageAsse = pageAsseCode;
        }
    }

    /**
     * 获取ID（别名，兼容方法）
     * @return 组件ID
     */
    public Long getId() {
        return pageAsseId;
    }
}
