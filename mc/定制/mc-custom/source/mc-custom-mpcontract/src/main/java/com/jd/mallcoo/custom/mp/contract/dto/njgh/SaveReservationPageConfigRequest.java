package com.jd.mallcoo.custom.mp.contract.dto.njgh;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

import javax.validation.Valid;
import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotEmpty;
import javax.validation.constraints.NotNull;
import javax.validation.constraints.Size;
import java.math.BigDecimal;
import java.util.List;

/**
 * 南京光环来宾楼 - 参观预约整页配置批量保存请求
 * <p>
 * 整页编辑模式：一次请求提交页面级字段 + 栏目1/2完整数据（含票种、时间段）。
 * 整体落库：按 id 区分新增/更新，请求中未出现的既有 id 软删。
 *
 * @author liuxiaoqing45
 */
public class SaveReservationPageConfigRequest extends BaseMallIDRequest {

    // ===== 页面级字段 =====

    /** 页面名称（必填，≤10字） */
    @NotBlank(message = "页面名称不能为空")
    @Size(max = 10, message = "页面名称不能超过10个字")
    private String pageName;

    /** 轮播图URL列表（必填，至少1张） */
    @NotEmpty(message = "轮播图不能为空")
    private List<String> bannerUrls;

    /** 参观须知（多行文本，≤5000字） */
    @Size(max = 5000, message = "参观须知不能超过5000字")
    private String visitNotice;

    /** 购票须知（多行文本，≤5000字） */
    @Size(max = 5000, message = "购票须知不能超过5000字")
    private String purchaseNotice;

    /** 页面状态：1=启用，0=禁用 */
    private Integer status;

    /** 栏目列表（最多2个，整体替换） */
    @Valid
    @Size(max = 2, message = "栏目最多2个")
    private List<ColumnItem> columns;

    public String getPageName() { return pageName; }
    public void setPageName(String pageName) { this.pageName = pageName; }
    public List<String> getBannerUrls() { return bannerUrls; }
    public void setBannerUrls(List<String> bannerUrls) { this.bannerUrls = bannerUrls; }
    public String getVisitNotice() { return visitNotice; }
    public void setVisitNotice(String visitNotice) { this.visitNotice = visitNotice; }
    public String getPurchaseNotice() { return purchaseNotice; }
    public void setPurchaseNotice(String purchaseNotice) { this.purchaseNotice = purchaseNotice; }
    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }
    public List<ColumnItem> getColumns() { return columns; }
    public void setColumns(List<ColumnItem> columns) { this.columns = columns; }

    /** 栏目项 */
    public static class ColumnItem {
        /** 栏目ID（新增时传0或不传） */
        private Long id;
        /** 栏目名称（必填，≤10字） */
        @NotBlank(message = "栏目名称不能为空")
        @Size(max = 10, message = "栏目名称不能超过10个字")
        private String columnName;
        /** 栏目配图URL */
        private String imageUrl;
        /** 参观须知（≤5000字） */
        @Size(max = 5000, message = "参观须知不能超过5000字")
        private String visitNotice;
        /** 排序权重 */
        private Integer sortWeight;
        /** 状态：1=启用，0=禁用 */
        private Integer status;
        /** 票种列表 */
        @Valid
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
        /** 票种ID（新增时传0或不传） */
        private Long id;
        /** 票种名称（必填，≤10字） */
        @NotBlank(message = "票种名称不能为空")
        @Size(max = 10, message = "票种名称不能超过10个字")
        private String ticketName;
        /** 每张票对应人数（必填，≥1） */
        @NotNull(message = "人数不能为空")
        private Integer personCount;
        /** 价格类型：0=免费，1=收费（必填） */
        @NotNull(message = "价格类型不能为空")
        private Integer priceType;
        /** 价格（收费时必填，单位：元，≥0.01） */
        private BigDecimal price;
        /** 服务内容（多行文本） */
        private String serviceContent;
        /** 票种图标URL */
        private String iconUrl;
        /** 排序权重 */
        private Integer sortWeight;
        /** 状态：1=启用，0=禁用 */
        private Integer status;
        /** 时间段列表（每个票种独立配置） */
        @Valid
        private List<TimeSlotItem> timeSlots;

        public Long getId() { return id; }
        public void setId(Long id) { this.id = id; }
        public String getTicketName() { return ticketName; }
        public void setTicketName(String ticketName) { this.ticketName = ticketName; }
        public Integer getPersonCount() { return personCount; }
        public void setPersonCount(Integer personCount) { this.personCount = personCount; }
        public Integer getPriceType() { return priceType; }
        public void setPriceType(Integer priceType) { this.priceType = priceType; }
        public BigDecimal getPrice() { return price; }
        public void setPrice(BigDecimal price) { this.price = price; }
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
        /** 时间段ID（新增时传0或不传） */
        private Long id;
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
}