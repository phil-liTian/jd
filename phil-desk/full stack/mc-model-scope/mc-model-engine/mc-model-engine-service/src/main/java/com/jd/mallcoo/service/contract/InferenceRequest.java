package com.jd.mallcoo.service.contract;

import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Positive;
import jakarta.validation.constraints.Size;

/**
 * 识别请求
 *
 * @author mallcoo
 */
public class InferenceRequest {

    /**
     * 商场ID
     */
    @NotNull(message = "商场ID不能为空")
    @Schema(description = "商场ID", required = true)
    private Long mallId;

    /**
     * 指定方案ID
     */
    @Schema(description = "指定方案ID")
    private Long planId;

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

    /**
     * 宿主订单号
     */
    @NotBlank(message = "订单号不能为空")
    @Size(max = 64, message = "订单号长度不能超过64")
    @Schema(description = "宿主订单号", required = true)
    private String orderNo;

    /**
     * 订单来源类型:1-photobonus,2-评估（SourceTypeEnum）
     */
    @NotNull(message = "订单来源类型不能为空")
    @Schema(description = "订单来源类型（SourceTypeEnum）", required = true)
    @InList(value = {1, 2}, message = "订单来源类型错误")
    private Integer sourceType;


    /**
     * 模型版本ID
     */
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

    public Long getPlanId() {
        return planId;
    }

    public void setPlanId(Long planId) {
        this.planId = planId;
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
