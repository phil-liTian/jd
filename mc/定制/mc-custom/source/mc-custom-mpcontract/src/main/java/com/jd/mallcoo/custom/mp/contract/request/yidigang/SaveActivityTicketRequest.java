package com.jd.mallcoo.custom.mp.contract.request.yidigang;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

public class SaveActivityTicketRequest extends BaseMallIDRequest {

    /*ID*/
    @ApiModelProperty(value = "ID")
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }



    /**
     * 售票活动ID
     */
    @ApiModelProperty(value = "售票活动ID")
    private Long ticketEventID;

    /**
     * 售票活动名称
     */
    @ApiModelProperty(value = "售票活动名称")
    private String ticketEventTitle;

    @ApiModelProperty(value = "TicketEventStartTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime ticketEventStartTime;

    @ApiModelProperty(value = "TicketEventEndTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime ticketEventEndTime;

    /**
     * 报名活动ID
     */
    @ApiModelProperty(value = "报名活动ID")
    private Long signEventID;

    @ApiModelProperty(value = "报名活动名称")
    private String signEventTitle;

    @ApiModelProperty(value = "SignEventStartTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime signEventStartTime;

    @ApiModelProperty(value = "SignEventEndTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime signEventEndTime;

    /**
     * 赠送积分
     */
    @ApiModelProperty(value = "赠送积分")
    private Double bonus;

    @ApiModelProperty(value = "商户编码")
    private String shopCode;

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public Long getTicketEventID() {
        return ticketEventID;
    }

    public void setTicketEventID(Long ticketEventID) {
        this.ticketEventID = ticketEventID;
    }

    public String getTicketEventTitle() {
        return ticketEventTitle;
    }

    public void setTicketEventTitle(String ticketEventTitle) {
        this.ticketEventTitle = ticketEventTitle;
    }

    public LocalDateTime getTicketEventStartTime() {
        return ticketEventStartTime;
    }

    public void setTicketEventStartTime(LocalDateTime ticketEventStartTime) {
        this.ticketEventStartTime = ticketEventStartTime;
    }

    public LocalDateTime getTicketEventEndTime() {
        return ticketEventEndTime;
    }

    public void setTicketEventEndTime(LocalDateTime ticketEventEndTime) {
        this.ticketEventEndTime = ticketEventEndTime;
    }

    public Long getSignEventID() {
        return signEventID;
    }

    public void setSignEventID(Long signEventID) {
        this.signEventID = signEventID;
    }

    public String getSignEventTitle() {
        return signEventTitle;
    }

    public void setSignEventTitle(String signEventTitle) {
        this.signEventTitle = signEventTitle;
    }

    public LocalDateTime getSignEventStartTime() {
        return signEventStartTime;
    }

    public void setSignEventStartTime(LocalDateTime signEventStartTime) {
        this.signEventStartTime = signEventStartTime;
    }

    public LocalDateTime getSignEventEndTime() {
        return signEventEndTime;
    }

    public void setSignEventEndTime(LocalDateTime signEventEndTime) {
        this.signEventEndTime = signEventEndTime;
    }

    public Double getBonus() {
        return bonus;
    }

    public void setBonus(Double bonus) {
        this.bonus = bonus;
    }
}
