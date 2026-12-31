package com.jd.mallcoo.custom.contract.request.njgh;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 南京光环来宾楼 - 按票种+日期查询时段及剩余票请求（C端）
 *
 * @author liuxiaoqing45
 */
public class GetTimeSlotStockRequest extends BaseMallIDRequest {

    @JsonProperty("TicketId")
    @ApiModelProperty(value = "票种ID", required = true)
    private Long ticketId;

    @JsonProperty("ReserveDate")
    @ApiModelProperty(value = "预约日期（yyyy-MM-dd）", required = true)
    private String reserveDate;

    public Long getTicketId() { return ticketId; }
    public void setTicketId(Long ticketId) { this.ticketId = ticketId; }

    public String getReserveDate() { return reserveDate; }
    public void setReserveDate(String reserveDate) { this.reserveDate = reserveDate; }
}