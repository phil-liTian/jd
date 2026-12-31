package com.jd.mallcoo.custom.pojo.mongo.custom.njgh;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 南京光环来宾楼 - 参观预约时间段配置
 *
 * @author liuxiaoqing45
 */
@Document(collection = "NJGHReservationTimeSlot")
public class NJGHReservationTimeSlot extends BaseIDEntity {

    /**
     * 所属票种ID
     */
    @Field("TicketId")
    private Long ticketId;

    /**
     * 时段开始时间（格式：HH:mm）
     */
    @Field("StartTime")
    private String startTime;

    /**
     * 时段结束时间（格式：HH:mm）
     */
    @Field("EndTime")
    private String endTime;

    /**
     * 是否限制人数：0=不限制，1=限制
     */
    @Field("LimitType")
    private Integer limitType;

    /**
     * 人数上限（limitType=1 时必填）
     */
    @Field("MaxCapacity")
    private Integer maxCapacity;

    /**
     * 当日已预约人数（运行时计数，按日期+时段维度统计）
     */
    @Field("BookedCount")
    private Integer bookedCount;

    /**
     * 排序权重（越小越靠前）
     */
    @Field("SortWeight")
    private Integer sortWeight;

    /**
     * 状态：1=启用，0=禁用
     */
    @Field("Status")
    private Integer status;

    /**
     * 每单最大预约张数（null 或 0 表示不限制）
     */
    @Field("MaxPerOrder")
    private Integer maxPerOrder;

    /**
     * 开放日期（逗号串 "1,2,3,4,5"，1=周一…7=周日；空串/null 表示全周开放）
     */
    @Field("OpenDays")
    private String openDays;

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

    public Integer getBookedCount() { return bookedCount; }
    public void setBookedCount(Integer bookedCount) { this.bookedCount = bookedCount; }

    public Integer getSortWeight() { return sortWeight; }
    public void setSortWeight(Integer sortWeight) { this.sortWeight = sortWeight; }

    public Integer getMaxPerOrder() { return maxPerOrder; }
    public void setMaxPerOrder(Integer maxPerOrder) { this.maxPerOrder = maxPerOrder; }

    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }

    public String getOpenDays() { return openDays; }
    public void setOpenDays(String openDays) { this.openDays = openDays; }
}