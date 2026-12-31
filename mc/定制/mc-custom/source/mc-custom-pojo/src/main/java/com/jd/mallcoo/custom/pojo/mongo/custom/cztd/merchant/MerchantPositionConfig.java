package com.jd.mallcoo.custom.pojo.mongo.custom.cztd.merchant;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 商户落位配置
 */
@Document(collection = "CZTDMerchantPositionConfig")
public class MerchantPositionConfig extends BaseMallIdEntity {

    /**
     * 商户ID
     */
    @Field("ShopID")
    private Long shopID;

    /**
     * 商户名称
     */
    @Field("ShopName")
    private String shopName;

    /**
     * 商户简称
     */
    @Field("ShopShortName")
    private String shopShortName;


    /**
     * 打开 链接
     */
    @Field(value = "Url")
    private String url;

    @Field(value = "SysID")
    private String sysID;

    /**
     * 组件描述
     */
    @Field(value = "SysDesc")
    private String sysDesc;

    /**
     * 落位坐标X
     */
    @Field("LocX")
    private String locX;

    /**
     * 落位坐标Y
     */
    @Field("LocY")
    private String locY;


    /**
     * 状态
     */
    @Field(value = "Status")
    private Integer status;
    
    /**
     * 版本类型
     * 1: A版本
     * 2: B版本
     */
    @Field(value = "VersionType")
    private Integer versionType;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Long getShopID() {
        return shopID;
    }

    public void setShopID(Long shopID) {
        this.shopID = shopID;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public String getShopShortName() {
        return shopShortName;
    }

    public void setShopShortName(String shopShortName) {
        this.shopShortName = shopShortName;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public String getSysID() {
        return sysID;
    }

    public void setSysID(String sysID) {
        this.sysID = sysID;
    }

    public String getSysDesc() {
        return sysDesc;
    }

    public void setSysDesc(String sysDesc) {
        this.sysDesc = sysDesc;
    }

    public String getLocX() {
        return locX;
    }

    public void setLocX(String locX) {
        this.locX = locX;
    }

    public String getLocY() {
        return locY;
    }

    public void setLocY(String locY) {
        this.locY = locY;
    }
    
    public Integer getVersionType() {
        return versionType;
    }

    public void setVersionType(Integer versionType) {
        this.versionType = versionType;
    }
}