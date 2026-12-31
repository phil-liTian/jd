package com.jd.mallcoo.custom.mp.contract.dto.njgh;

import java.util.List;

/**
 * 南京光环来宾楼 - 参观预约完整配置 DTO（B端查询返回）
 *
 * @author liuxiaoqing45
 */
public class NJGHReservationConfigDto {

    /** 页面级配置（单文档） */
    private NJGHReservationPageConfigDto pageConfig;

    /** 栏目列表（最多2个） */
    private List<ColumnItem> columns;

    public NJGHReservationPageConfigDto getPageConfig() { return pageConfig; }
    public void setPageConfig(NJGHReservationPageConfigDto pageConfig) { this.pageConfig = pageConfig; }
    public List<ColumnItem> getColumns() { return columns; }
    public void setColumns(List<ColumnItem> columns) { this.columns = columns; }

    /** 栏目项 */
    public static class ColumnItem {
        /** 栏目ID */
        private Long id;
        /** 栏目名称（≤10字） */
        private String columnName;
        /** 栏目配图URL */
        private String imageUrl;
        /** 参观须知（≤5000字） */
        private String visitNotice;
        /** 排序权重 */
        private Integer sortWeight;
        /** 状态：1=启用，0=禁用 */
        private Integer status;
        /** 票种列表 */
        private List<TicketItem> tickets;

        public Long getId() { return id; }
        public void setId(Long id) { this.id = id; }
        public String getColumnName() { return columnName; }
        public void setColumnName(String columnName) { this.columnName = columnName; }
        public String getImageUrl() { return imageUrl; }
        public void setImageUrl(String imageUrl) { this.imageUrl = imageUrl; }
        public String getVisitNotice() { return visitNotice; }
        public void setVisitNotice(String visitNotice) { this.visitNotice = visitNotice; }
        public Integer getSortWeight() { return sortWeight; }
        public void setSortWeight(Integer sortWeight) { this.sortWeight = sortWeight; }
        public Integer getStatus() { return status; }
        public void setStatus(Integer status) { this.status = status; }
        public List<TicketItem> getTickets() { return tickets; }
        public void setTickets(List<TicketItem> tickets) { this.tickets = tickets; }
    }

    /** 票种项 */
    public static class TicketItem {
        /** 票种ID */
        private Long id;
        /** 所属栏目ID */
        private Long columnId;
        /** 票种名称（≤10字） */
        private String ticketName;
        /** 每张票对应人数 */
        private Integer personCount;
        /** 价格类型：0=免费，1=收费 */
        private Integer priceType;
        /** 价格（收费时填写，单位：元） */
        private java.math.BigDecimal price;
        /** 服务内容（多行文本） */
        private String serviceContent;
        /** 票种图标URL */
        private String iconUrl;
        /** 排序权重 */
        private Integer sortWeight;
        /** 状态：1=启用，0=禁用 */
        private Integer status;
        /** 时间段列表（每个票种独立配置） */
        private List<TimeSlotItem> timeSlots;

        public Long getId() { return id; }
        public void setId(Long id) { this.id = id; }
        public Long getColumnId() { return columnId; }
        public void setColumnId(Long columnId) { this.columnId = columnId; }
        public String getTicketName() { return ticketName; }
        public void setTicketName(String ticketName) { this.ticketName = ticketName; }
        public Integer getPersonCount() { return personCount; }
        public void setPersonCount(Integer personCount) { this.personCount = personCount; }
        public Integer getPriceType() { return priceType; }
        public void setPriceType(Integer priceType) { this.priceType = priceType; }
        public java.math.BigDecimal getPrice() { return price; }
        public void setPrice(java.math.BigDecimal price) { this.price = price; }
        public String getServiceContent() { return serviceContent; }
        public void setServiceContent(String serviceContent) { this.serviceContent = serviceContent; }
        public String getIconUrl() { return iconUrl; }
        public void setIconUrl(String iconUrl) { this.iconUrl = iconUrl; }
        public Integer getSortWeight() { return sortWeight; }
        public void setSortWeight(Integer sortWeight) { this.sortWeight = sortWeight; }
        public Integer getStatus() { return status; }
        public void setStatus(Integer status) { this.status = status; }
        public List<TimeSlotItem> getTimeSlots() { return timeSlots; }
        public void setTimeSlots(List<TimeSlotItem> timeSlots) { this.timeSlots = timeSlots; }
    }

    /** 时间段项 */
    public static class TimeSlotItem {
        /** 时间段ID */
        private Long id;
        /** 所属票种ID */
        private Long ticketId;
        /** 时段开始时间（HH:mm） */
        private String startTime;
        /** 时段结束时间（HH:mm） */
        private String endTime;
        /** 是否限制人数：0=不限制，1=限制 */
        private Integer limitType;
        /** 人数上限（limitType=1 时必填） */
        private Integer maxCapacity;
        /** 当日已预约人数 */
        private Integer bookedCount;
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
        public Integer getBookedCount() { return bookedCount; }
        public void setBookedCount(Integer bookedCount) { this.bookedCount = bookedCount; }
        public String getOpenDays() { return openDays; }
        public void setOpenDays(String openDays) { this.openDays = openDays; }
        public Integer getSortWeight() { return sortWeight; }
        public void setSortWeight(Integer sortWeight) { this.sortWeight = sortWeight; }
        public Integer getStatus() { return status; }
        public void setStatus(Integer status) { this.status = status; }
    }
}