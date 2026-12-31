package com.jd.mallcoo.mp.contract.vo;

import com.jd.mallcoo.mp.contract.base.BaseDTO;
import io.swagger.v3.oas.annotations.media.Schema;

import java.time.LocalDateTime;

/**
 * 识别元数据字段明细响应
 *
 * @author mallcoo
 */
public class MetadataFieldVo extends BaseDTO {

    /** 主键 */
    @Schema(description = "ID")
    private Long id;

    /** 关联主表ID */
    @Schema(description = "关联主表ID")
    private Long metadataId;

    /** 订单号（冗余） */
    @Schema(description = "订单号")
    private String orderNo;

    /** 方案ID快照 */
    @Schema(description = "方案ID快照")
    private Long planId;

    /** 路由ID */
    @Schema(description = "路由ID")
    private Long routeId;

    /** 版本ID */
    @Schema(description = "版本ID")
    private Long modelVersionId;

    /** 字段编码 */
    @Schema(description = "字段编码")
    private Integer fieldCode;

    /** 识别结果值 */
    @Schema(description = "识别结果值")
    private String value;

    /** 清洗后的值（applyDataConvert 转换后，如 is_fake 原始"异常/正常"→"是/否"） */
    @Schema(description = "清洗后的值")
    private String cleanValue;

    /** 字段识别状态 */
    @Schema(description = "字段识别状态")
    private Integer status;

    /** 字段错误码 */
    @Schema(description = "字段错误码")
    private String errorCode;

    /** 识别时间 */
    @Schema(description = "识别时间")
    private LocalDateTime createTime;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }

    public Long getMetadataId() { return metadataId; }
    public void setMetadataId(Long metadataId) { this.metadataId = metadataId; }

    public String getOrderNo() { return orderNo; }
    public void setOrderNo(String orderNo) { this.orderNo = orderNo; }

    public Long getPlanId() { return planId; }
    public void setPlanId(Long planId) { this.planId = planId; }

    public Long getRouteId() { return routeId; }
    public void setRouteId(Long routeId) { this.routeId = routeId; }

    public Long getModelVersionId() { return modelVersionId; }
    public void setModelVersionId(Long modelVersionId) { this.modelVersionId = modelVersionId; }

    public Integer getFieldCode() { return fieldCode; }
    public void setFieldCode(Integer fieldCode) { this.fieldCode = fieldCode; }

    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }

    public String getCleanValue() { return cleanValue; }
    public void setCleanValue(String cleanValue) { this.cleanValue = cleanValue; }

    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }

    public String getErrorCode() { return errorCode; }
    public void setErrorCode(String errorCode) { this.errorCode = errorCode; }

    public LocalDateTime getCreateTime() { return createTime; }
    public void setCreateTime(LocalDateTime createTime) { this.createTime = createTime; }
}