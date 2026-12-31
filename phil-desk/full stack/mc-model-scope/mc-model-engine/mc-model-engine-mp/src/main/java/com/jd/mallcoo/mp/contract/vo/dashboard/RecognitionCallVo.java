package com.jd.mallcoo.mp.contract.vo.dashboard;

import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 最近调用流水单条（MRecognitionMetadata 近 20 条）
 *
 * @author mallcoo
 */
public class RecognitionCallVo {

    /** 识别元数据主键ID */
    @Schema(description = "识别元数据主键ID")
    private Long id;

    /** 宿主订单号 */
    @Schema(description = "宿主订单号")
    private String orderNo;

    /** 识别商场ID */
    @Schema(description = "识别商场ID")
    private Long mallId;

    /** 商场名称（回填，查不到为 null） */
    @Schema(description = "商场名称")
    private String mallName;

    /** 方案ID快照 */
    @Schema(description = "方案ID快照")
    private Long planId;

    /** 方案名称（回填，查不到为 null） */
    @Schema(description = "方案名称")
    private String planName;

    /** 整笔识别状态（1=成功 2=部分成功 3=失败） */
    @Schema(description = "识别状态码")
    private Integer status;

    /** 识别状态描述 */
    @Schema(description = "识别状态描述")
    private String statusDesc;

    /** 失败错误码（FAILED 时填代表性 errorCode） */
    @Schema(description = "失败错误码")
    private String errorCode;

    /** 订单来源类型：1-photobonus 2-评估 */
    @Schema(description = "订单来源类型")
    private Integer sourceType;

    /** 原始图片地址 */
    @Schema(description = "原始图片地址")
    private String imageUrl;

    /** 创建时间 */
    @Schema(description = "创建时间")
    private java.time.LocalDateTime createTime;

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public Long getPlanId() {
        return planId;
    }

    public void setPlanId(Long planId) {
        this.planId = planId;
    }

    public String getPlanName() {
        return planName;
    }

    public void setPlanName(String planName) {
        this.planName = planName;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getStatusDesc() {
        return statusDesc;
    }

    public void setStatusDesc(String statusDesc) {
        this.statusDesc = statusDesc;
    }

    public String getErrorCode() {
        return errorCode;
    }

    public void setErrorCode(String errorCode) {
        this.errorCode = errorCode;
    }

    public Integer getSourceType() {
        return sourceType;
    }

    public void setSourceType(Integer sourceType) {
        this.sourceType = sourceType;
    }

    public String getImageUrl() {
        return imageUrl;
    }

    public void setImageUrl(String imageUrl) {
        this.imageUrl = imageUrl;
    }

    public java.time.LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(java.time.LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}
