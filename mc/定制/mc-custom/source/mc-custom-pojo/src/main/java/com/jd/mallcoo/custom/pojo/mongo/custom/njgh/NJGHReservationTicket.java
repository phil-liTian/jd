package com.jd.mallcoo.custom.pojo.mongo.custom.njgh;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;

/**
 * 南京光环来宾楼 - 参观预约票种配置
 *
 * @author liuxiaoqing45
 */
@Document(collection = "NJGHReservationTicket")
public class NJGHReservationTicket extends BaseIDEntity {

    /**
     * 所属栏目ID
     */
    @Field("ColumnId")
    private Long columnId;

    /**
     * 票种名称（≤10字）
     */
    @Field("TicketName")
    private String ticketName;

    /**
     * 每张票对应人数
     */
    @Field("PersonCount")
    private Integer personCount;

    /**
     * 价格类型：0=免费，1=收费
     */
    @Field("PriceType")
    private Integer priceType;

    /**
     * 价格（收费时填写，单位：元）
     */
    @Field("Price")
    private BigDecimal price;

    /**
     * 服务内容（多行文本）
     */
    @Field("ServiceContent")
    private String serviceContent;

    /**
     * 票种图标URL
     */
    @Field("IconUrl")
    private String iconUrl;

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