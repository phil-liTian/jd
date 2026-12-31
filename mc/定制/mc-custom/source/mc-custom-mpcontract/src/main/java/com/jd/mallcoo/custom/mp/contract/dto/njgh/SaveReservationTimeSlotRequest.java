package com.jd.mallcoo.custom.mp.contract.dto.njgh;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;

/**
 * 南京光环来宾楼 - 保存参观预约时间段请求
 *
 * @author liuxiaoqing45
 */
public class SaveReservationTimeSlotRequest extends BaseMallIDRequest {

    /** 时间段ID（新增时传0或不传） */
    private Long id;

    /** 所属票种ID（必填） */
    @NotNull(message = "所属票种ID不能为空")
    private Long ticketId;

    /** 时段开始时间（HH:mm，必填） */
    @NotBlank(message = "开始时间不能为空")
    private String startTime;

    /** 时段结束时间（HH:mm，必填） */
    @NotBlank(message = "结束时间不能为空")
    private String endTime;

    /** 是否限制人数：0=不限制，1=限制（必填） */
    @NotNull(message = "是否限制人数不能为空")
    private Integer limitType;

    /** 人数上限（limitType=1 时必填，≥1） */
    private Integer maxCapacity;

    /** 开放日期（逗号分隔1-7，1=周一...7=周日，空串/null=全周开放） */
    private String openDays;

    /** 排序权重 */
    private Integer sortWeight;

    /** 状态：1=启用，0=禁用 */
    private Integer status;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public Long getTicketId() { return ticketId; }
    public void setTicketId(Long ticketId) { this.ticketId = ticketId; }
    public String getStartTime() { return startTime; }
    public void setStartTime(String startTime) { this.startTime = startTime; }
    public String getEndTime() { return endTime; }
    public void setEndTime(String endTime) { this.endTime = endTime; }
    public Integer getLimitType() { return limitType; }
    public void setLimitType(Integer limitType) { this.limitType = limitType; }
    public Integer getMaxCapacity() { return maxCapacity; }
    public void setMaxCapacity(Integer maxCapacity) { this.maxCapacity = maxCapacity; }
    public String getOpenDays() { return openDays; }
    public void setOpenDays(String openDays) { this.openDays = openDays; }
    public Integer getSortWeight() { return sortWeight; }
    public void setSortWeight(Integer sortWeight) { this.sortWeight = sortWeight; }
    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }
}