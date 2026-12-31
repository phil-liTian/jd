package com.jd.mallcoo.custom.pojo.mongo.common;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-02-24
 */
@Document(collection = "ShopPointConfig")
public class ShopPointConfig extends BaseMallIdEntity {

    /**
     * 是否支持拍照积分
     */
    @Field("IsPhotoPoint")
    private boolean hasPhotoPoint;
    /**
     *使用商户
     */
    @Field("PhotoPointShops")
    private List<Long> photoPointShops;

    /**
     * 规则Id
     */
    @Field("PhotoPointContentId")
    private Long photoPointContentId;

    /**
     * 是否支持扫码积分
     */
    @Field("IsScanPoint")
    private boolean hasScanPoint;
    /**
     *使用商户
     */
    @Field("ScanShops")
    private List<Long> scanShops;

    /**
     * 规则Id
     */
    @Field("ScanContentId")
    private Long scanContentId;

    /**
     * 是否支持AI票据
     */
    @Field("IsAIPoint")
    private boolean hasAIPoint;

    /**
     *使用商户
     */
    @Field("AIShops")
    private List<Long> aiShops;

    /**
     * 规则Id
     */
    @Field("AIContentId")
    private Long aiContentId;
    /**
     *微信无感积分
     */
    @Field("IsWxMiniAppPoint")
    private  boolean hasWxMiniAppPoint;
    /**
     *使用商户
     */
    @Field("WxMiniAppShops")
    private List<Long> wxMiniAppShops;

    /**
     * 规则Id
     */
    @Field("WxMiniAppContentId")
    private Long wxMiniAppContentId;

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
