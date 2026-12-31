package com.jd.mallcoo.custom.pojo.mongo.custom.yidigang;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

@Document(collection = "YDGActivityTicketConfig")
public class YDGActivityTicketConfig extends BaseMallIdEntity {

    /**
     * 售票活动ID
     */
    @Field(value = "TicketEventID")
    private Long ticketEventID;

    /**
     * 售票活动名称
     */
    @Field(value = "TicketEventTitle")
    private String ticketEventTitle;

    @Field(value = "TicketEventStartTime")
    private LocalDateTime ticketEventStartTime;

    @Field(value = "TicketEventEndTime")
    private LocalDateTime ticketEventEndTime;


    /**
     * 报名活动ID
     */
    @Field(value = "SignEventID")
    private Long signEventID;

    @Field(value = "SignEventTitle")
    private String signEventTitle;

    @Field(value = "SignEventStartTime")
    private LocalDateTime signEventStartTime;

    @Field(value = "SignEventEndTime")
    private LocalDateTime signEventEndTime;

    /**
     * 赠送积分
     */
    @Field(value = "Bonus")
    private Double bonus;

    /**
     * 赠送积分的虚拟商户
     */
    @Field(value = "ShopCode")
    private String shopCode;

    @Field(value = "ShopID")
    private Long shopID;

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

    public Long getShopID() {
        return shopID;
    }

    public void setShopID(Long shopID) {
        this.shopID = shopID;
    }
}
