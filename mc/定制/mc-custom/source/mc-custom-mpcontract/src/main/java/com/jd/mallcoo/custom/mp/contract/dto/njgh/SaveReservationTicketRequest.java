package com.jd.mallcoo.custom.mp.contract.dto.njgh;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

import javax.validation.constraints.DecimalMin;
import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;
import javax.validation.constraints.Size;
import java.math.BigDecimal;

/**
 * 南京光环来宾楼 - 保存参观预约票种请求
 *
 * @author liuxiaoqing45
 */
public class SaveReservationTicketRequest extends BaseMallIDRequest {

    /** 票种ID（新增时传0或不传） */
    private Long id;

    /** 所属栏目ID（必填） */
    @NotNull(message = "所属栏目ID不能为空")
    private Long columnId;

    /** 票种名称（必填，≤10字） */
    @NotBlank(message = "票种名称不能为空")
    @Size(max = 10, message = "票种名称不能超过10个字")
    private String ticketName;

    /** 每张票对应人数（必填，≥1） */
    @NotNull(message = "人数不能为空")
    @DecimalMin(value = "1", message = "人数必须大于0")
    private Integer personCount;

    /** 价格类型：0=免费，1=收费（必填） */
    @NotNull(message = "价格类型不能为空")
    private Integer priceType;

    /** 价格（收费时必填，单位：元，≥0.01） */
    @DecimalMin(value = "0.01", message = "价格必须大于0")
    private BigDecimal price;

    /** 服务内容（富文本） */
    private String serviceContent;

    /** 票种图标URL */
    private String iconUrl;

    /** 排序权重 */
    private Integer sortWeight;

    /** 状态：1=启用，0=禁用 */
    private Integer status;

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
}