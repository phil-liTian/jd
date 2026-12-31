package com.jd.mallcoo.custom.pojo.mongo.custom.cydyc;

import com.jd.mallcoo.auto.annotation.AutoRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.BusinessLongEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

@Document(value = "DYCActivitySignNotify")
@AutoRepository
public class DYCActivitySignNotify extends BusinessLongEntity {
    /**
     * 用户id
     */
    @Field("UserId")
    private Long userId;
    /**
     * 入场时间
     */
    @Field("EnterSessionTime")
    private LocalDateTime enterSessionTime;
    @Field("Content")
    private String content;
    @Field("Color")
    private String color;
    @Field("FontStyle")
    private String fontStyle;
    @Field("BgColor")
    private String bgColor;
    @Field("OrderId")
    private Long orderId;
    @Field("PromotionId")
    private Long promotionId;

    @Field("SessionID")
    private Long sessionID;
    @Field("Success")
    private Boolean success;
    @Field("Msg")
    private String msg;

    public String getFontStyle() {
        return fontStyle;
    }

    public void setFontStyle(String fontStyle) {
        this.fontStyle = fontStyle;
    }

    public String getBgColor() {
        return bgColor;
    }

    public void setBgColor(String bgColor) {
        this.bgColor = bgColor;
    }

    public Boolean getSuccess() {
        return success;
    }

    public void setSuccess(Boolean success) {
        this.success = success;
    }

    public String getMsg() {
        return msg;
    }

    public void setMsg(String msg) {
        this.msg = msg;
    }

    public Long getSessionID() {
        return sessionID;
    }

    public void setSessionID(Long sessionID) {
        this.sessionID = sessionID;
    }

    public Long getOrderId() {
        return orderId;
    }

    public void setOrderId(Long orderId) {
        this.orderId = orderId;
    }

    public Long getPromotionId() {
        return promotionId;
    }

    public void setPromotionId(Long promotionId) {
        this.promotionId = promotionId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public LocalDateTime getEnterSessionTime() {
        return enterSessionTime;
    }

    public void setEnterSessionTime(LocalDateTime enterSessionTime) {
        this.enterSessionTime = enterSessionTime;
    }

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
    }

    public String getColor() {
        return color;
    }

    public void setColor(String color) {
        this.color = color;
    }
}
