package com.jd.mallcoo.custom.pojo.mongo.custom.hj;

import org.springframework.data.mongodb.core.mapping.Field;

import java.io.Serializable;

public class AggregationItemModel implements Serializable {
    public AggregationItemModel() {
    }

    /**
     * ID 对应具体分类表中的 物品ID
     */
    @Field(value = "ItemID")
    private String itemId;

    /**
     * 标题
     */
    @Field(value = "Title")
    private String title;

    /**
     * 图片
     */
    @Field(value = "Image")
    private String image;

    /**
     * 打开 链接
     */
    @Field(value = "Url")
    private String url;

    @Field(value = "SysID")
    private String sysID;

    public String getSysID() {
        return sysID;
    }

    public void setSysID(String sysID) {
        this.sysID = sysID;
    }

    public String getItemId() {
        return itemId;
    }

    public void setItemId(String itemId) {
        this.itemId = itemId;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getImage() {
        return image;
    }

    public void setImage(String image) {
        this.image = image;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }
}
