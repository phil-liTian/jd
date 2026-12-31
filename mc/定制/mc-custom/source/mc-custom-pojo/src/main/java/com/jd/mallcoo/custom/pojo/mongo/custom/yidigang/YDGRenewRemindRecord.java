package com.jd.mallcoo.custom.pojo.mongo.custom.yidigang;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

@Document(collection = "YDGRenewRemindRecord")
public class YDGRenewRemindRecord extends BaseMallIdEntity {
    @Field("orderId")
    private Long orderId;
    @Field("RemindTime")
    private LocalDateTime remindTime;
    @Field("RemindCode")
    private Integer remindCode;
    @Field("RemindMsg")
    private String remindMsg;
    @Field("UserId")
    private Long userId;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Long getOrderId() {
        return orderId;
    }

    public void setOrderId(Long orderId) {
        this.orderId = orderId;
    }

    public LocalDateTime getRemindTime() {
        return remindTime;
    }

    public void setRemindTime(LocalDateTime remindTime) {
        this.remindTime = remindTime;
    }

    public Integer getRemindCode() {
        return remindCode;
    }

    public void setRemindCode(Integer remindCode) {
        this.remindCode = remindCode;
    }

    public String getRemindMsg() {
        return remindMsg;
    }

    public void setRemindMsg(String remindMsg) {
        this.remindMsg = remindMsg;
    }
}
