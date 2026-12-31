package com.jd.mallcoo.custom.pojo.mongo.custom.jlcf;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseStringEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-05-06
 */
@Document(value = "JLCFShopInfoExt")
public class ShopInfoExt extends BaseStringEntity {

    /**
     * 商户ID
     */
    @Field(value = "MallID")
    private long mallId;
    /**
     * 商户ID
     */
    @Field(value = "ShopId")
    private long shopId;
    /**
     * 商户code
     */
    @Field(value = "ShopCode")
    private  String shopCode;

    /**
     * 店铺自定义编号
     */
    @Field("ShopCode_MC")
    private  String shopCode_mc;

    /**
     * 记录创建者id
     */
    @Field("CreatorID")
    private long creatorId;

    /**
     * 记录创建者用户名
     */
    @Field("Creator")
    private String creator;

    /**
     * 记录创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 记录更新者id
     */
    @Field("UpdaterID")
    private long updaterId;

    /**
     * 记录更新者用户名
     */
    @Field("Updater")
    private String updater;

    /**
     * 记录更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    public String getShopCode_mc() {
        return shopCode_mc;
    }

    public void setShopCode_mc(String shopCode_mc) {
        this.shopCode_mc = shopCode_mc;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getShopId() {
        return shopId;
    }

    public void setShopId(long shopId) {
        this.shopId = shopId;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public long getCreatorId() {
        return creatorId;
    }

    public void setCreatorId(long creatorId) {
        this.creatorId = creatorId;
    }

    public String getCreator() {
        return creator;
    }

    public void setCreator(String creator) {
        this.creator = creator;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public long getUpdaterId() {
        return updaterId;
    }

    public void setUpdaterId(long updaterId) {
        this.updaterId = updaterId;
    }

    public String getUpdater() {
        return updater;
    }

    public void setUpdater(String updater) {
        this.updater = updater;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }
}
