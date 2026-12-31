package com.jd.mallcoo.custom.pojo.mongo.custom.xtd3community;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 新天地V3 社区认证页 — 配置卡片
 *
 * 用于 C 端社区身份认证首页展示，支持两种类型：
 * - poster：海报卡片，点击跳转系统功能/自定义链接
 * - nearbyOffice：周边办公认证，点击进入认证表单
 */
@Document(collection = "Xtd3CommunityConfig")
public class Xtd3CommunityConfig extends BaseMallIdEntity {

    /** 卡片类型：poster=海报 nearbyOffice=周边办公认证 */
    @Field(value = "Type")
    private String type;

    /** 卡片图片 718×240 */
    @Field(value = "Image")
    private String image;

    /** 系统功能ID（poster 跳转用） */
    @Field(value = "SysfunctionID")
    private String sysfunctionID;

    /** 跳转类型：0=系统功能 2=自定义链接 */
    @Field(value = "CmsType")
    private int cmsType;

    /** 自定义跳转链接（CmsType=2 时用） */
    @Field(value = "Url")
    private String url;

    /** 排序权重，越小越靠前 */
    @Field(value = "SortOrder")
    private long sortOrder;

    public String getType() {
        return type;
    }

    public void setType(String type) {
        this.type = type;
    }

    public String getImage() {
        return image;
    }

    public void setImage(String image) {
        this.image = image;
    }

    public String getSysfunctionID() {
        return sysfunctionID;
    }

    public void setSysfunctionID(String sysfunctionID) {
        this.sysfunctionID = sysfunctionID;
    }

    public int getCmsType() {
        return cmsType;
    }

    public void setCmsType(int cmsType) {
        this.cmsType = cmsType;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public long getSortOrder() {
        return sortOrder;
    }

    public void setSortOrder(long sortOrder) {
        this.sortOrder = sortOrder;
    }
}
