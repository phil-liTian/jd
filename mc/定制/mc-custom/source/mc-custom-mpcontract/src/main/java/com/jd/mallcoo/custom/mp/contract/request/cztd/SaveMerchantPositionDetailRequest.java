package com.jd.mallcoo.custom.mp.contract.request.cztd;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class SaveMerchantPositionDetailRequest extends BaseMallIDRequest {

    /*ID*/
    @ApiModelProperty(value = "ID")
    private Long id;

    @ApiModelProperty(value = "商户ID")
    private Long shopID;

    @ApiModelProperty("商户名称")
    private String shopName;

    @ApiModelProperty("商户简称")
    private String shopShortName;


    /**
     * 打开 链接
     */
    @ApiModelProperty(value = "Url")
    private String url;

    @ApiModelProperty(value = "SysID")
    private String sysID;

    /**
     * 组件描述
     */
    @ApiModelProperty(value = "SysDesc")
    private String sysDesc;

    /**
     * 落位坐标X
     */
    @ApiModelProperty("LocX")
    private String locX;

    /**
     * 落位坐标Y
     */
    @ApiModelProperty("LocY")
    private String locY;

    /**
     * 版本类型
     * 1: A版本
     * 2: B版本
     */
    @ApiModelProperty("版本类型")
    private Integer versionType;


    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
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
