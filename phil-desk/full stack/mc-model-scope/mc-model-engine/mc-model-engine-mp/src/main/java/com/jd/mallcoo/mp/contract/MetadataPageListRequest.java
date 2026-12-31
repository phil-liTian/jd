package com.jd.mallcoo.mp.contract;

import com.jd.mallcoo.mp.contract.base.BasePageRequest;
import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 识别元数据分页查询请求
 *
 * @author mallcoo
 */
public class MetadataPageListRequest extends BasePageRequest {

    /** 订单号（精确匹配） */
    @Schema(description = "订单号")
    private String orderNo;

    /** 商场ID */
    @Schema(description = "商场ID")
    private Long mallId;

    /** 识别状态：1-成功 2-失败 3-部分失败 */
    @Schema(description = "识别状态：1-成功 2-失败 3-部分失败")
    private Integer status;

    /** 方案ID */
    @Schema(description = "方案ID")
    private Long planId;

    /** 来源类型：1-AI小票 2-评估中心 */
    @Schema(description = "来源类型：1-AI小票 2-评估中心")
    private Integer sourceType;

    /** 路由ID（有值时触发两步查询） */
    @Schema(description = "路由ID")
    private Long routeId;

    /** 创建时间起始（yyyy-MM-dd HH:mm:ss） */
    @Schema(description = "创建时间起始")
    private String startTime;

    /** 创建时间截止（yyyy-MM-dd HH:mm:ss） */
    @Schema(description = "创建时间截止")
    private String endTime;

    public String getOrderNo() { return orderNo; }
    public void setOrderNo(String orderNo) { this.orderNo = orderNo; }

    public Long getMallId() { return mallId; }
    public void setMallId(Long mallId) { this.mallId = mallId; }

    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }

    public Long getPlanId() { return planId; }
    public void setPlanId(Long planId) { this.planId = planId; }

    public Integer getSourceType() { return sourceType; }
    public void setSourceType(Integer sourceType) { this.sourceType = sourceType; }

    public Long getRouteId() { return routeId; }
    public void setRouteId(Long routeId) { this.routeId = routeId; }

    public String getStartTime() { return startTime; }
    public void setStartTime(String startTime) { this.startTime = startTime; }

    public String getEndTime() { return endTime; }
    public void setEndTime(String endTime) { this.endTime = endTime; }
}