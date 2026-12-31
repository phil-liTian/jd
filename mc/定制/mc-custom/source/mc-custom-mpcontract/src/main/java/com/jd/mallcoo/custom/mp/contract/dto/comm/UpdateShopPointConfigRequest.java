package com.jd.mallcoo.custom.mp.contract.dto.comm;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-02-25
 */
public class UpdateShopPointConfigRequest{
    /**
     * 商场ID
     */
        @JsonProperty("MallID")
        private Long mallid;
    /**
     * 是否支持拍照积分
     */
    @JsonProperty("IsPhotoPoint")
    private boolean hasPhotoPoint;
    /**
     *使用商户
     */
    @JsonProperty("PhotoPointShops")
    private List<Long> photoPointShops;

    /**
     * 规则Id
     */
    @JsonProperty("PhotoPointContentId")
    private Long photoPointContentId;

    /**
     * 是否支持扫码积分
     */
    @JsonProperty("IsScanPoint")
    private boolean hasScanPoint;
    /**
     *使用商户
     */
    @JsonProperty("ScanShops")
    private List<Long> scanShops;

    /**
     * 规则Id
     */
    @JsonProperty("ScanContentId")
    private Long scanContentId;

    /**
     * 是否支持AI票据
     */
    @JsonProperty("IsAIPoint")
    private boolean hasAIPoint;

    /**
     *使用商户
     */
    @JsonProperty("AIShops")
    private List<Long> aiShops;

    /**
     * 规则Id
     */
    @JsonProperty("AIContentId")
    private Long aiContentId;
    /**
     *微信无感积分
     */
    @JsonProperty("IsWxMiniAppPoint")
    private  boolean hasWxMiniAppPoint;
    /**
     *使用商户
     */
    @JsonProperty("WxMiniAppShops")
    private List<Long> wxMiniAppShops;

    /**
     * 规则Id
     */
    @JsonProperty("WxMiniAppContentId")
    private Long wxMiniAppContentId;

    public Long getMallid() {
        return mallid;
    }

    public void setMallid(Long mallid) {
        this.mallid = mallid;
    }

    public boolean isHasPhotoPoint() {
        return hasPhotoPoint;
    }

    public void setHasPhotoPoint(boolean hasPhotoPoint) {
        this.hasPhotoPoint = hasPhotoPoint;
    }

    public List<Long> getPhotoPointShops() {
        return photoPointShops;
    }

    public void setPhotoPointShops(List<Long> photoPointShops) {
        this.photoPointShops = photoPointShops;
    }

    public Long getPhotoPointContentId() {
        return photoPointContentId;
    }

    public void setPhotoPointContentId(Long photoPointContentId) {
        this.photoPointContentId = photoPointContentId;
    }

    public boolean isHasScanPoint() {
        return hasScanPoint;
    }

    public void setHasScanPoint(boolean hasScanPoint) {
        this.hasScanPoint = hasScanPoint;
    }

    public List<Long> getScanShops() {
        return scanShops;
    }

    public void setScanShops(List<Long> scanShops) {
        this.scanShops = scanShops;
    }

    public Long getScanContentId() {
        return scanContentId;
    }

    public void setScanContentId(Long scanContentId) {
        this.scanContentId = scanContentId;
    }

    public boolean isHasAIPoint() {
        return hasAIPoint;
    }

    public void setHasAIPoint(boolean hasAIPoint) {
        this.hasAIPoint = hasAIPoint;
    }

    public List<Long> getAiShops() {
        return aiShops;
    }

    public void setAiShops(List<Long> aiShops) {
        this.aiShops = aiShops;
    }

    public Long getAiContentId() {
        return aiContentId;
    }

    public void setAiContentId(Long aiContentId) {
        this.aiContentId = aiContentId;
    }

    public boolean isHasWxMiniAppPoint() {
        return hasWxMiniAppPoint;
    }

    public void setHasWxMiniAppPoint(boolean hasWxMiniAppPoint) {
        this.hasWxMiniAppPoint = hasWxMiniAppPoint;
    }

    public List<Long> getWxMiniAppShops() {
        return wxMiniAppShops;
    }

    public void setWxMiniAppShops(List<Long> wxMiniAppShops) {
        this.wxMiniAppShops = wxMiniAppShops;
    }

    public Long getWxMiniAppContentId() {
        return wxMiniAppContentId;
    }

    public void setWxMiniAppContentId(Long wxMiniAppContentId) {
        this.wxMiniAppContentId = wxMiniAppContentId;
    }
}
