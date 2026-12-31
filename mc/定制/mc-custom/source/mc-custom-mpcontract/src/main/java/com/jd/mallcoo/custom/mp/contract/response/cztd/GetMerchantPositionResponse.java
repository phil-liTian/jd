package com.jd.mallcoo.custom.mp.contract.response.cztd;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:20
 */
public class GetMerchantPositionResponse extends BaseDto {
    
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

    private Integer status;
    
    /**
     * 版本类型
     * 1: A版本
     * 2: B版本
     */
    @ApiModelProperty("版本类型")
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