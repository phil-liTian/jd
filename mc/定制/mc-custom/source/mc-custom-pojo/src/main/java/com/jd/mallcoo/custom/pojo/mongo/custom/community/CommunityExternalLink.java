package com.jd.mallcoo.custom.pojo.mongo.custom.community;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.ShopInfo;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2022-09-16
 */
@Document(collection = "CommunityExternalLink")
public class CommunityExternalLink extends BaseMallIdEntity {
    /**
     * 类型
     * 1:商户跳转链接
     * 2:公共跳转链接
     */
    @Field(value = "Type")
    private int type;

    /**
     * 缩略图
     */
    @Field("Thumbnail")
    private String thumbnail;

    /**
     * 商户信息
     */
    @Field(value = "ShopInfo")
    private ShopInfo shopInfo;

    /**
     * url
     */
    @Field(value = "Url")
    private String url;
    /**
     * 标题
     */
    @Field(value = "Title")
    private String title;
    /**
     * 选择链接组件的ID
     */
    @Field(value = "SystemId")
    private String systemId;
    /**
     * 权重
     */
    @Field(value = "Rank")
    private  long rank;
    /**
     * 状态
     * 0:删除
     * 1:正常
     */
    @Field(value = "Status")
    private int status;

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public String getThumbnail() {
        return thumbnail;
    }

    public void setThumbnail(String thumbnail) {
        this.thumbnail = thumbnail;
    }

    public ShopInfo getShopInfo() {
        return shopInfo;
    }

    public void setShopInfo(ShopInfo shopInfo) {
        this.shopInfo = shopInfo;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getSystemId() {
        return systemId;
    }

    public void setSystemId(String systemId) {
        this.systemId = systemId;
    }

    public long getRank() {
        return rank;
    }

    public void setRank(long rank) {
        this.rank = rank;
    }
}
