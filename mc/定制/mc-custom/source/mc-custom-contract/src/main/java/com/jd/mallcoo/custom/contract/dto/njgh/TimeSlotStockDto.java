package com.jd.mallcoo.custom.contract.dto.njgh;

/**
 * 南京光环来宾楼 - 时段剩余票 DTO（按票种+日期查询返回项）
 *
 * @author liuxiaoqing45
 */
public class TimeSlotStockDto {

    /** 时段ID */
    private Long slotId;

    /** 时段开始时间（HH:mm） */
    private String startTime;

    /** 时段结束时间（HH:mm） */
    private String endTime;

    /** 是否限制人数：0=不限制，1=限制 */
    private Integer limitType;

    /** 人数上限（limitType=1 时有效） */
    private Integer maxCapacity;

    /** 当日已预约数 */
    private Integer bookedCount;

    /** 当日剩余票（limitType=0 时为 null 表示不限） */
    private Integer remainCount;

    public Long getSlotId() { return slotId; }
    public void setSlotId(Long slotId) { this.slotId = slotId; }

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

    public Integer getRemainCount() { return remainCount; }
    public void setRemainCount(Integer remainCount) { this.remainCount = remainCount; }
}