package com.jd.mallcoo.custom.contract.request.njgh;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 南京光环来宾楼 - 提交预约请求（C端，统一接口：免费直提 + 收费创建订单）
 *
 * @author liuxiaoqing45
 */
public class SubmitReservationRequest extends BaseUserIdRequest {

    @JsonProperty("TicketId")
    @ApiModelProperty(value = "票种ID", required = true)
    private Long ticketId;

    @JsonProperty("ReservationDate")
    @ApiModelProperty(value = "预约日期（格式：yyyy-MM-dd）", required = true)
    private String reservationDate;

    @JsonProperty("TimeSlotId")
    @ApiModelProperty(value = "时间段ID", required = true)
    private Long timeSlotId;

    @JsonProperty("TicketCount")
    @ApiModelProperty(value = "预约张数", required = true)
    private Integer ticketCount;

    @JsonProperty("ReturnUrl")
    @ApiModelProperty(value = "支付成功跳转地址（收费场景必需）")
    private String returnUrl;

    public Long getTicketId() {
        return ticketId;
    }

    public void setTicketId(Long ticketId) {
        this.ticketId = ticketId;
    }

    public String getReservationDate() {
        return reservationDate;
    }

    public void setReservationDate(String reservationDate) {
        this.reservationDate = reservationDate;
    }

    public Long getTimeSlotId() {
        return timeSlotId;
    }

    public void setTimeSlotId(Long timeSlotId) {
        this.timeSlotId = timeSlotId;
    }

    public Integer getTicketCount() {
        return ticketCount;
    }

    public void setTicketCount(Integer ticketCount) {
        this.ticketCount = ticketCount;
    }

    public String getReturnUrl() {
        return returnUrl;
    }

    public void setReturnUrl(String returnUrl) {
        this.returnUrl = returnUrl;
    }
}