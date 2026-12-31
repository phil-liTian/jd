package com.jd.mallcoo.mp.contract;

import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 识别请求（mp 侧 DTO，与服务模块 InferenceRequest 字段对齐）
 *
 * @author mallcoo
 */
public class InferenceRequest {

    @Schema(description = "商场ID")
    private Long mallId;

    /**
     * 主图字节（Jackson 对 byte[] 字段默认按 base64 解码，mp 侧传 base64 String 自动转换）
     */
    @Schema(description = "主图 base64")
    private byte[] imageByteData;

    /**
     * 主图 URL
     */
    @Schema(description = "主图 URL")
    private String imageUrl;

    /**
     * 对比图字节（相似度识别双图）
     */
    @Schema(description = "对比图 base64")
    private byte[] compareImageByteData;

    /**
     * 对比图 URL（相似度识别双图）
     */
    @Schema(description = "对比图 URL")
    private String compareImageUrl;

    @Schema(description = "宿主订单号")
    private String orderNo;

    @Schema(description = "订单来源类型：1-photobonus 2-评估（SourceTypeEnum）")
    private Integer sourceType;

    @Schema(description = "模型版本ID")
    private Long modelVersionId;

    /**
     * 模型旋转角度
     */
    @Schema(description = "模型旋转角度")
    private Integer rotateAngle;

    /**
     * 人工旋转角度
     */
    @Schema(description = "人工旋转角度")
    private Integer manualRotateAngle;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public byte[] getImageByteData() {
        return imageByteData;
    }

    public void setImageByteData(byte[] imageByteData) {
        this.imageByteData = imageByteData;
    }

    public String getImageUrl() {
        return imageUrl;
    }

    public void setImageUrl(String imageUrl) {
        this.imageUrl = imageUrl;
    }

    public byte[] getCompareImageByteData() {
        return compareImageByteData;
    }

    public void setCompareImageByteData(byte[] compareImageByteData) {
        this.compareImageByteData = compareImageByteData;
    }

    public String getCompareImageUrl() {
        return compareImageUrl;
    }

    public void setCompareImageUrl(String compareImageUrl) {
        this.compareImageUrl = compareImageUrl;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public Integer getSourceType() {
        return sourceType;
    }

    public void setSourceType(Integer sourceType) {
        this.sourceType = sourceType;
    }

    public Long getModelVersionId() {
        return modelVersionId;
    }

    public void setModelVersionId(Long modelVersionId) {
        this.modelVersionId = modelVersionId;
    }

    public Integer getRotateAngle() {
        return rotateAngle;
    }

    public void setRotateAngle(Integer rotateAngle) {
        this.rotateAngle = rotateAngle;
    }

    public Integer getManualRotateAngle() {
        return manualRotateAngle;
    }

    public void setManualRotateAngle(Integer manualRotateAngle) {
        this.manualRotateAngle = manualRotateAngle;
    }
}