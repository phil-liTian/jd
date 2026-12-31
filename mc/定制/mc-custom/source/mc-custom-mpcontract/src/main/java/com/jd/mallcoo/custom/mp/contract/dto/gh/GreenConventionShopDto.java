package com.jd.mallcoo.custom.mp.contract.dto.gh;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2024-11-18
 */
public class GreenConventionShopDto {
    /**
     * 商户id
     */
    @JsonProperty("ShopId")
    private long shopId;
    /**
     * 商户code
     */
    @JsonProperty("ShopCode")
    private String shopCode;
    /**
     * 商户名称
     */
    @JsonProperty("ShopName")
    private String shopName;
    /**
     * ”0”(停⽤), “1”(启⽤)
     */
    @JsonProperty("Status")
    private int  status;

    /**
     * 记录创建时间
     */
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createTime;

    /**
     * 记录更新时间
     */
    @JsonProperty("UpdateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime updateTime;
    /**
     * 状态名称
     */
    @JsonProperty("StatusName")
    private  String statusName;

    public String getStatusName() {
        return statusName;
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

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
        switch (status) {
            case 0:
                this.statusName="停用";
                break;
            case 1:
                this.statusName="启用";
                break;
        }
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }
}
