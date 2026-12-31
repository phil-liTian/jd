package com.jd.mallcoo.mp.contract.vo;

import com.jd.mallcoo.mp.contract.base.BaseDTO;
import com.jd.mallcoo.pojo.mongo.model.CapabilitySnapshot;
import io.swagger.v3.oas.annotations.media.Schema;

import java.util.List;

/**
 * 识别元数据列表响应
 *
 * @author mallcoo
 */
public class MetadataVo extends BaseDTO {

    /** 主键 */
    @Schema(description = "ID")
    private Long id;

    /** 订单号 */
    @Schema(description = "订单号")
    private String orderNo;

    /** 商场ID */
    @Schema(description = "商场ID")
    private Long mallId;

    /** 来源类型：1-photobonus 2-评估 */
    @Schema(description = "来源类型：1-photobonus 2-评估")
    private Integer sourceType;

    /** 原始图片地址 */
    @Schema(description = "原始图片地址")
    private String imageUrl;

    /** 方案ID快照 */
    @Schema(description = "方案ID快照")
    private Long planId;

    /** 方案版本快照 */
    @Schema(description = "方案版本快照")
    private String planVersion;

    /** 能力域快照列表 */
    @Schema(description = "能力域快照列表")
    private List<CapabilitySnapshot> capabilitySnapshots;

    /** 识别状态：1-成功 2-失败 3-部分失败 */
    @Schema(description = "识别状态：1-成功 2-失败 3-部分失败")
    private Integer status;

    /** 错误码（成功时为null） */
    @Schema(description = "错误码")
    private String errorCode;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }

    public String getOrderNo() { return orderNo; }
    public void setOrderNo(String orderNo) { this.orderNo = orderNo; }

    public Long getMallId() { return mallId; }
    public void setMallId(Long mallId) { this.mallId = mallId; }

    public Integer getSourceType() { return sourceType; }
    public void setSourceType(Integer sourceType) { this.sourceType = sourceType; }

    public String getImageUrl() { return imageUrl; }
    public void setImageUrl(String imageUrl) { this.imageUrl = imageUrl; }

    public Long getPlanId() { return planId; }
    public void setPlanId(Long planId) { this.planId = planId; }

    public String getPlanVersion() { return planVersion; }
    public void setPlanVersion(String planVersion) { this.planVersion = planVersion; }

    public List<CapabilitySnapshot> getCapabilitySnapshots() { return capabilitySnapshots; }
    public void setCapabilitySnapshots(List<CapabilitySnapshot> capabilitySnapshots) { this.capabilitySnapshots = capabilitySnapshots; }

    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }

    public String getErrorCode() { return errorCode; }
    public void setErrorCode(String errorCode) { this.errorCode = errorCode; }
}